
import { useEffect, useState, useCallback } from 'react'
import '../App.css'

const API_BASE = 'http://localhost:5126/api'

const NODE_POSITIONS = {
  'GATEWAY-01': { x: 400, y: 65 },
  'SENSOR-1': { x: 180, y: 185 },
  'SENSOR-2': { x: 400, y: 185 },
  'SENSOR-3': { x: 620, y: 185 },
  'SENSOR-4': { x: 285, y: 355 },
  'SENSOR-5': { x: 515, y: 355 }
}

function NetworkTopology() {
  const [nodes, setNodes] = useState([])
  const [connections, setConnections] = useState([])
  const [traversal, setTraversal] = useState(null)
  const [disconnected, setDisconnected] = useState([])
  const [mst, setMst] = useState(null)
  const [history, setHistory] = useState([])
  const [historyCount, setHistoryCount] = useState(0)

  const [selectedNode, setSelectedNode] = useState('')
  const [selectedTopologyNode, setSelectedTopologyNode] = useState(null)
  const [startTime, setStartTime] = useState('')
  const [endTime, setEndTime] = useState('')

  const [loading, setLoading] = useState(true)
  const [historyLoading, setHistoryLoading] = useState(false)
  const [error, setError] = useState('')
  const [historyError, setHistoryError] = useState('')
  const [lastUpdated, setLastUpdated] = useState(null)

  const loadNetworkData = useCallback(async () => {
    try {
      setLoading(true)
      setError('')

      const responses = await Promise.all([
        fetch(`${API_BASE}/network/nodes`),
        fetch(`${API_BASE}/network/connections`),
        fetch(`${API_BASE}/network/traversal/GATEWAY-01`),
        fetch(`${API_BASE}/network/disconnected/GATEWAY-01`),
        fetch(`${API_BASE}/network/mst/GATEWAY-01`),
        fetch(`${API_BASE}/telemetry/history/count`)
      ])

      if (responses.some(response => !response.ok)) {
        throw new Error('Unable to retrieve network information.')
      }

      const [
        nodesData,
        connectionsData,
        traversalData,
        disconnectedData,
        mstData,
        countData
      ] = await Promise.all(
        responses.map(response => response.json())
      )

      const loadedNodes = nodesData.nodes || []

      setNodes(loadedNodes)
      setConnections(connectionsData.connections || [])
      setTraversal(traversalData)
      setDisconnected(disconnectedData.disconnectedNodes || [])
      setMst(mstData)
      setHistoryCount(countData.totalIndexedReadings || 0)
      setLastUpdated(new Date())

      if (loadedNodes.length > 0) {
        setSelectedNode(current =>
          current || String(
            loadedNodes.find(node => node.sensorId !== null)?.sensorId || ''
          )
        )

        setSelectedTopologyNode(current =>
          current || loadedNodes.find(node => node.nodeType === 'Gateway') || null
        )
      }
    } catch (err) {
      setError(err.message || 'Unable to connect to the Smart-X API.')
    } finally {
      setLoading(false)
    }
  }, [])

  useEffect(() => {
    loadNetworkData()
  }, [loadNetworkData])

  const loadHistoricalTelemetry = async event => {
    event.preventDefault()

    if (!selectedNode || !startTime || !endTime) {
      setHistoryError('Select a sensor and both date/time values.')
      return
    }

    const start = new Date(startTime)
    const end = new Date(endTime)

    if (
      Number.isNaN(start.getTime()) ||
      Number.isNaN(end.getTime()) ||
      start > end
    ) {
      setHistoryError('Please enter a valid chronological time range.')
      return
    }

    try {
      setHistoryLoading(true)
      setHistoryError('')
      setHistory([])

      const params = new URLSearchParams({
        startTime: start.toISOString(),
        endTime: end.toISOString(),
        sensorId: selectedNode
      })

      const response = await fetch(
        `${API_BASE}/telemetry/history?${params.toString()}`
      )

      if (!response.ok) {
        throw new Error('Unable to retrieve historical telemetry.')
      }

      const data = await response.json()
      setHistory(data.readings || [])
    } catch (err) {
      setHistoryError(
        err.message || 'Historical telemetry could not be loaded.'
      )
    } finally {
      setHistoryLoading(false)
    }
  }

  const getNodeStatusClass = status => {
    switch (status?.toLowerCase()) {
      case 'online':
        return 'online'
      case 'warning':
        return 'warning'
      case 'offline':
        return 'offline'
      default:
        return ''
    }
  }

  const getNodePosition = (node, index) => {
    return NODE_POSITIONS[node.nodeId] || {
      x: 400 + 150 * Math.cos(
        index * 2 * Math.PI / Math.max(nodes.length, 1)
      ),
      y: 220 + 140 * Math.sin(
        index * 2 * Math.PI / Math.max(nodes.length, 1)
      )
    }
  }

  const mstConnectionIds = new Set(
    (mst?.routes || []).map(route => route.connectionId)
  )

  const onlineCount = nodes.filter(
    node => node.status?.toLowerCase() === 'online'
  ).length

  const warningCount = nodes.filter(
    node => node.status?.toLowerCase() === 'warning'
  ).length

  const offlineCount = nodes.filter(
    node => node.status?.toLowerCase() === 'offline'
  ).length

  const sensorNodes = nodes.filter(node => node.sensorId !== null)

  const selectedNodeConnections = selectedTopologyNode
    ? connections.filter(connection =>
        connection.fromNodeId === selectedTopologyNode.nodeId ||
        connection.toNodeId === selectedTopologyNode.nodeId
      )
    : []

  if (loading && nodes.length === 0) {
    return (
      <main className="dashboard">
        <div className="loading-state">
          <h2>Loading Network Topology</h2>
          <p>
            Retrieving connected devices and mesh routing information...
          </p>
        </div>
      </main>
    )
  }

  return (
    <main className="dashboard network-dashboard">

      {/* Dashboard heading */}
      <section className="dashboard-header network-dashboard-header">
        <div>
          <p className="eyebrow">SMART-X NETWORK CONTROL</p>
          <h1>Network Topology &amp; Mesh Routing</h1>
          <p>
            Monitor wireless connections, analyse network availability
            and calculate energy-efficient telemetry routes.
          </p>
        </div>

        <button
          className="pillar-button network-refresh-button"
          onClick={loadNetworkData}
          disabled={loading}
        >
          {loading ? 'Refreshing...' : '↻ Refresh Network'}
        </button>
      </section>

      {error && (
        <div className="error-state">
          <strong>Network Connection Issue</strong>
          <p>{error}</p>
        </div>
      )}

      {/* Network summary */}
      <section className="dashboard-summary">
        <div className="summary-card">
          <span>Total Network Nodes</span>
          <strong>{nodes.length}</strong>
        </div>

        <div className="summary-card">
          <span>Online Devices</span>
          <strong>{onlineCount}</strong>
        </div>

        <div className="summary-card">
          <span>Warning Devices</span>
          <strong>{warningCount}</strong>
        </div>

        <div className="summary-card">
          <span>Offline Devices</span>
          <strong>{offlineCount}</strong>
        </div>

        <div className="summary-card">
          <span>Active Connections</span>
          <strong>
            {connections.filter(connection => connection.isActive).length}
          </strong>
        </div>

        <div className="summary-card">
          <span>Historical Readings</span>
          <strong>{historyCount}</strong>
        </div>
      </section>

      {/* Network topology visualisation */}
      <section className="sensor-section network-topology-section">
        <div className="section-heading">
          <div>
            <p className="eyebrow">WIRELESS NETWORK VISUALISATION</p>
            <h2>Live Mesh Topology</h2>
            <p>
              Select a network node to inspect its connections and
              device information.
            </p>
          </div>
        </div>

        <div className="network-topology-panel">

          <div className="network-legend">
            <span><i className="legend-dot online-dot" /> Online</span>
            <span><i className="legend-dot warning-dot" /> Warning</span>
            <span><i className="legend-dot offline-dot" /> Offline</span>
            <span><i className="legend-line mst-line" /> Minimum spanning tree</span>
            <span><i className="legend-line alternative-line" /> Alternative links</span>
          </div>

          <div className="network-svg-container">
            <svg
              viewBox="0 0 800 460"
              role="img"
              aria-label="Smart-X wireless mesh network showing gateway, sensors and connections"
              className="network-svg"
            >
              {connections.map(connection => {
                const fromNode = nodes.find(
                  node => node.nodeId === connection.fromNodeId
                )

                const toNode = nodes.find(
                  node => node.nodeId === connection.toNodeId
                )

                if (!fromNode || !toNode) return null

                const from = getNodePosition(
                  fromNode,
                  nodes.indexOf(fromNode)
                )

                const to = getNodePosition(
                  toNode,
                  nodes.indexOf(toNode)
                )

                const isMst = mstConnectionIds.has(
                  connection.connectionId
                )

                const operational =
                  fromNode.status?.toLowerCase() !== 'offline' &&
                  toNode.status?.toLowerCase() !== 'offline'

                const selectedConnection =
                  selectedTopologyNode &&
                  (
                    connection.fromNodeId === selectedTopologyNode.nodeId ||
                    connection.toNodeId === selectedTopologyNode.nodeId
                  )

                return (
                  <g
                    key={connection.connectionId}
                    className={selectedConnection ? 'connection-selected' : ''}
                  >
                    <line
                      x1={from.x}
                      y1={from.y}
                      x2={to.x}
                      y2={to.y}
                      className={
                        !connection.isActive || !operational
                          ? 'network-link offline-link'
                          : isMst
                            ? 'network-link mst-network-link'
                            : 'network-link alternative-network-link'
                      }
                    />

                    <text
                      x={(from.x + to.x) / 2}
                      y={(from.y + to.y) / 2 - 7}
                      textAnchor="middle"
                      className="network-link-label"
                    >
                      {connection.energyCost.toFixed(2)}
                    </text>
                  </g>
                )
              })}

              {nodes.map((node, index) => {
                const position = getNodePosition(node, index)
                const isGateway = node.nodeType === 'Gateway'
                const isSelected =
                  selectedTopologyNode?.nodeId === node.nodeId

                return (
                  <g
                    key={node.nodeId}
                    className={`network-node-group ${
                      isSelected ? 'network-node-selected' : ''
                    }`}
                    onClick={() => setSelectedTopologyNode(node)}
                    onKeyDown={event => {
                      if (event.key === 'Enter' || event.key === ' ') {
                        event.preventDefault()
                        setSelectedTopologyNode(node)
                      }
                    }}
                    tabIndex="0"
                    role="button"
                    aria-label={`Select ${node.name}, status ${node.status}`}
                  >
                    <circle
                      cx={position.x}
                      cy={position.y}
                      r={isGateway ? 31 : 25}
                      className={`network-node-circle ${getNodeStatusClass(node.status)}`}
                    />

                    <circle
                      cx={position.x + 19}
                      cy={position.y - 19}
                      r="7"
                      className={`network-node-indicator ${getNodeStatusClass(node.status)}`}
                    />

                    <text
                      x={position.x}
                      y={position.y + 5}
                      textAnchor="middle"
                      className="network-node-icon"
                    >
                      {isGateway ? '⌂' : '◉'}
                    </text>

                    <text
                      x={position.x}
                      y={position.y + 47}
                      textAnchor="middle"
                      className="network-node-name"
                    >
                      {node.name.length > 23
                        ? `${node.name.substring(0, 21)}...`
                        : node.name}
                    </text>

                    <text
                      x={position.x}
                      y={position.y + 62}
                      textAnchor="middle"
                      className="network-node-id"
                    >
                      {node.nodeId}
                    </text>
                  </g>
                )
              })}
            </svg>
          </div>

          <p className="network-topology-caption">
            Connection labels show simulated energy cost. Blue solid
            connections represent the calculated minimum spanning tree.
            Grey dashed connections represent alternative wireless links.
            Red connections involve offline devices or inactive links.
          </p>
        </div>

        {/* Selected node information */}
        {selectedTopologyNode && (
          <div className="selected-node-panel">
            <div className="selected-node-heading">
              <div>
                <p className="eyebrow">SELECTED NETWORK DEVICE</p>
                <h3>{selectedTopologyNode.name}</h3>
              </div>

              <span className={`sensor-status ${getNodeStatusClass(selectedTopologyNode.status)}`}>
                {selectedTopologyNode.status}
              </span>
            </div>

            <div className="selected-node-details">
              <div>
                <span>Node ID</span>
                <strong>{selectedTopologyNode.nodeId}</strong>
              </div>

              <div>
                <span>MAC Address</span>
                <strong>{selectedTopologyNode.macAddress}</strong>
              </div>

              <div>
                <span>Location</span>
                <strong>{selectedTopologyNode.location}</strong>
              </div>

              <div>
                <span>Connected Links</span>
                <strong>{selectedNodeConnections.length}</strong>
              </div>
            </div>
          </div>
        )}
      </section>

      {/* Network device cards */}
      <section className="sensor-section">
        <div className="section-heading">
          <div>
            <p className="eyebrow">DEVICE CONNECTIVITY</p>
            <h2>Network Devices</h2>
          </div>
        </div>

        <div className="sensor-grid">
          {nodes.map(node => (
            <article className="sensor-card" key={node.nodeId}>
              <div className="sensor-card-top">
                <span className={`sensor-status ${getNodeStatusClass(node.status)}`}>
                  {node.status}
                </span>

                <span className="sensor-type">{node.nodeType}</span>
              </div>

              <h3>{node.name}</h3>
              <p>{node.location}</p>

              <div className="sensor-details">
                <span>Node ID</span>
                <strong>{node.nodeId}</strong>
              </div>

              <div className="sensor-details">
                <span>MAC Address</span>
                <strong>{node.macAddress}</strong>
              </div>

              {node.sensorId !== null && (
                <div className="sensor-details">
                  <span>Sensor ID</span>
                  <strong>{node.sensorId}</strong>
                </div>
              )}

              <div className="sensor-details">
                <span>Last Seen</span>
                <strong>{new Date(node.lastSeen).toLocaleString()}</strong>
              </div>
            </article>
          ))}
        </div>
      </section>

      {/* BFS analysis */}
      <section className="sensor-section">
        <div className="section-heading">
          <div>
            <p className="eyebrow">NETWORK ANALYSIS</p>
            <h2>BFS Network Traversal</h2>
            <p>
              Breadth-First Search identifies devices reachable from
              the central gateway through active wireless links.
            </p>
          </div>
        </div>

        {traversal && (
          <div className="dashboard-summary">
            <div className="summary-card">
              <span>Traversal Method</span>
              <strong className="summary-text-value">BFS</strong>
            </div>

            <div className="summary-card">
              <span>Reachable Nodes</span>
              <strong>{traversal.totalReachableNodes}</strong>
            </div>

            <div className="summary-card">
              <span>Disconnected Nodes</span>
              <strong>{disconnected.length}</strong>
            </div>
          </div>
        )}

        <div className="sensor-grid">
          {traversal?.reachableNodes?.map(node => (
            <article className="sensor-card" key={node.nodeId}>
              <div className="sensor-card-top">
                <span className={`sensor-status ${getNodeStatusClass(node.status)}`}>
                  {node.status}
                </span>
              </div>

              <h3>{node.name}</h3>
              <p>{node.nodeId}</p>

              <div className="sensor-details">
                <span>MAC Address</span>
                <strong>{node.macAddress}</strong>
              </div>

              <div className="sensor-details">
                <span>Connectivity</span>
                <strong>Reachable</strong>
              </div>
            </article>
          ))}

          {disconnected.map(node => (
            <article className="sensor-card" key={node.nodeId}>
              <div className="sensor-card-top">
                <span className="sensor-status offline">Disconnected</span>
              </div>

              <h3>{node.name}</h3>
              <p>{node.nodeId}</p>

              <div className="sensor-details">
                <span>MAC Address</span>
                <strong>{node.macAddress}</strong>
              </div>

              <div className="sensor-details">
                <span>Connectivity</span>
                <strong>Unreachable</strong>
              </div>
            </article>
          ))}
        </div>
      </section>

      {/* Minimum spanning tree */}
      <section className="sensor-section">
        <div className="section-heading">
          <div>
            <p className="eyebrow">ENERGY OPTIMISATION</p>
            <h2>Minimum Spanning Tree</h2>
            <p>
              Prim's algorithm selects minimum-cost connections to
              connect all operational nodes in the gateway's component.
            </p>
          </div>
        </div>

        {mst && (
          <>
            <div className="dashboard-summary">
              <div className="summary-card">
                <span>Algorithm</span>
                <strong className="summary-text-value">Prim's</strong>
              </div>

              <div className="summary-card">
                <span>Selected Routes</span>
                <strong>{mst.totalRoutes}</strong>
              </div>

              <div className="summary-card">
                <span>Total Energy Cost</span>
                <strong>{mst.totalEnergyCost.toFixed(2)}</strong>
              </div>
            </div>

            <div className="telemetry-table-container">
              <table className="telemetry-table">
                <thead>
                  <tr>
                    <th>Connection ID</th>
                    <th>From Node</th>
                    <th>To Node</th>
                    <th>Energy Cost</th>
                    <th>Signal Strength</th>
                  </tr>
                </thead>

                <tbody>
                  {mst.routes.map(route => (
                    <tr key={route.connectionId}>
                      <td>{route.connectionId}</td>
                      <td>{route.fromNodeId}</td>
                      <td>{route.toNodeId}</td>
                      <td>{route.energyCost.toFixed(2)}</td>
                      <td>{route.signalStrength}%</td>
                    </tr>
                  ))}
                </tbody>
              </table>
            </div>
          </>
        )}
      </section>

      {/* Historical telemetry */}
      <section className="telemetry-section">
        <div className="section-heading">
          <div>
            <p className="eyebrow">HISTORICAL DATA ANALYSIS</p>
            <h2>Sensor Telemetry History</h2>
            <p>
              Retrieve historical readings using the AVL timestamp
              index for an individual registered sensor.
            </p>
          </div>
        </div>

        <form
          className="history-search-form"
          onSubmit={loadHistoricalTelemetry}
        >
          <label className="history-form-field">
            <span>Select Sensor</span>

            <select
              value={selectedNode}
              onChange={event => setSelectedNode(event.target.value)}
              required
            >
              <option value="">Choose a sensor</option>

              {sensorNodes.map(node => (
                <option key={node.sensorId} value={node.sensorId}>
                  {node.name}
                </option>
              ))}
            </select>
          </label>

          <label className="history-form-field">
            <span>Start Date &amp; Time</span>

            <input
              type="datetime-local"
              value={startTime}
              onChange={event => setStartTime(event.target.value)}
              required
            />
          </label>

          <label className="history-form-field">
            <span>End Date &amp; Time</span>

            <input
              type="datetime-local"
              value={endTime}
              onChange={event => setEndTime(event.target.value)}
              required
            />
          </label>

          <button
            type="submit"
            className="pillar-button history-search-button"
            disabled={historyLoading}
          >
            {historyLoading ? 'Searching...' : 'Search History'}
          </button>
        </form>

        {historyError && (
          <div className="error-state">
            <strong>Historical Query Issue</strong>
            <p>{historyError}</p>
          </div>
        )}

        <div className="telemetry-table-container">
          <table className="telemetry-table">
            <thead>
              <tr>
                <th>Sensor</th>
                <th>Value</th>
                <th>Data Type</th>
                <th>Unit</th>
                <th>Timestamp</th>
              </tr>
            </thead>

            <tbody>
              {history.map((reading, index) => (
                <tr key={`${reading.sensorId}-${reading.timestamp}-${index}`}>
                  <td>{reading.sensorName || `Sensor ${reading.sensorId}`}</td>
                  <td>{String(reading.value)}</td>
                  <td>{reading.dataType}</td>
                  <td>{reading.unit}</td>
                  <td>{new Date(reading.timestamp).toLocaleString()}</td>
                </tr>
              ))}

              {!historyLoading && history.length === 0 && (
                <tr>
                  <td colSpan="5" className="history-empty-state">
                    No historical readings loaded. Select a sensor and
                    search a date/time range.
                  </td>
                </tr>
              )}

              {historyLoading && (
                <tr>
                  <td colSpan="5" className="history-empty-state">
                    Searching historical telemetry...
                  </td>
                </tr>
              )}
            </tbody>
          </table>
        </div>
      </section>

      <footer className="network-dashboard-footer">
        {lastUpdated
          ? `Last network update: ${lastUpdated.toLocaleTimeString()}`
          : 'Network data not yet refreshed'}
      </footer>
    </main>
  )
}

export default NetworkTopology
