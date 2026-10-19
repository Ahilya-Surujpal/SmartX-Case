
import { useCallback, useEffect, useMemo, useState } from 'react'
import './CommandStream.css'
import TelemetryQueue from '../components/TelemetryQueue'

const API_URL = 'http://localhost:5126/api'

function CommandStream() {
  const [commands, setCommands] = useState([])
  const [history, setHistory] = useState([])
  const [sensors, setSensors] = useState([])
  const [actions, setActions] = useState([])
  const [activeErrors, setActiveErrors] = useState([])
  const [selectedSensor, setSelectedSensor] = useState('')
  const [commandType, setCommandType] = useState('WaterPump')
  const [commandValue, setCommandValue] = useState('ON')
  const [filter, setFilter] = useState('All')
  const [search, setSearch] = useState('')
  const [loading, setLoading] = useState(true)
  const [sending, setSending] = useState(false)
  const [processingCommand, setProcessingCommand] = useState(false)
  const [undoing, setUndoing] = useState(false)
  const [insightsLoading, setInsightsLoading] = useState(false)
  const [message, setMessage] = useState('')
  const [error, setError] = useState('')
  const [insightsError, setInsightsError] = useState('')

  const loadData = useCallback(async () => {
    try {
      const [
        pendingResponse,
        historyResponse,
        sensorsResponse,
        actionsResponse,
        errorsResponse,
      ] = await Promise.all([
        fetch(`${API_URL}/commands/pending`),
        fetch(`${API_URL}/commands/history`),
        fetch(`${API_URL}/sensors`),
        fetch(`${API_URL}/predictive-actions`),
        fetch(`${API_URL}/commands/errors`),
      ])

      if (
        !pendingResponse.ok ||
        !historyResponse.ok ||
        !sensorsResponse.ok
      ) {
        throw new Error('One or more Smart-X API requests failed.')
      }

      const [pendingData, historyData, sensorsData] = await Promise.all([
        pendingResponse.json(),
        historyResponse.json(),
        sensorsResponse.json(),
      ])

      setCommands(Array.isArray(pendingData) ? pendingData : [])
      setHistory(Array.isArray(historyData) ? historyData : [])
      setSensors(Array.isArray(sensorsData) ? sensorsData : [])

      if (errorsResponse.ok) {
        const errorsData = await errorsResponse.json()
        setActiveErrors(Array.isArray(errorsData) ? errorsData : [])
      } else {
        setActiveErrors([])
      }

      setSelectedSensor((current) => {
        if (
          current &&
          sensorsData.some((sensor) => String(sensor.id) === current)
        ) {
          return current
        }

        return sensorsData.length ? String(sensorsData[0].id) : ''
      })

      setError('')

      if (actionsResponse.ok) {
        const actionsData = await actionsResponse.json()
        setActions(
          Array.isArray(actionsData.actions) ? actionsData.actions : []
        )
        setInsightsError('')
      } else {
        setInsightsError('Automated Insights could not be loaded.')
      }
    } catch {
      setError(
        'Could not connect to Smart-X. Make sure the .NET API is running.'
      )
    } finally {
      setLoading(false)
    }
  }, [])

  useEffect(() => {
    loadData()
  }, [loadData])

  const refreshInsights = async () => {
    setInsightsLoading(true)
    setInsightsError('')

    try {
      const response = await fetch(`${API_URL}/predictive-actions`)

      if (!response.ok) {
        throw new Error('The insights API returned an error.')
      }

      const data = await response.json()
      setActions(Array.isArray(data.actions) ? data.actions : [])
    } catch {
      setInsightsError('Could not load Automated Insights. Check the API.')
    } finally {
      setInsightsLoading(false)
    }
  }

  const filteredCommands = useMemo(() => {
    const searchTerm = search.trim().toLowerCase()

    return commands.filter((command) => {
      const matchesSearch = [
        command.deviceName,
        command.macAddress,
        command.commandType,
        command.value,
        command.status,
      ].some((value) =>
        String(value ?? '').toLowerCase().includes(searchTerm)
      )

      const commandName = command.commandType?.toLowerCase() ?? ''
      const isCritical =
        commandName === 'emergencystop' ||
        commandName === 'activatepump'

      const matchesFilter =
        filter === 'All' ||
        (filter === 'Critical' && isCritical) ||
        (filter === 'Normal' && !isCritical)

      return matchesSearch && matchesFilter
    })
  }, [commands, filter, search])

  const submitCommand = async (event) => {
    event.preventDefault()
    setMessage('')
    setError('')

    if (!selectedSensor) {
      setError('Please select a device first.')
      return
    }

    setSending(true)

    try {
      const response = await fetch(`${API_URL}/commands`, {
        method: 'POST',
        headers: { 'Content-Type': 'application/json' },
        body: JSON.stringify({
          sensorId: Number(selectedSensor),
          commandType,
          value: commandValue,
        }),
      })

      const data = await response.json().catch(() => ({}))

      if (!response.ok) {
        throw new Error(data.message || 'The command could not be submitted.')
      }

      setMessage(`Command #${data.id} submitted successfully.`)
      await loadData()
    } catch (err) {
      setError(err.message || 'Could not submit the command.')
    } finally {
      setSending(false)
    }
  }

  const processNext = async () => {
    setMessage('')
    setError('')
    setProcessingCommand(true)

    try {
      const response = await fetch(`${API_URL}/commands/process-next`, {
        method: 'POST',
      })

      if (response.status === 204) {
        setMessage('There are no pending commands to process.')
        await loadData()
        return
      }

      const data = await response.json()

      if (!response.ok) {
        throw new Error(data.message || 'Command processing failed.')
      }

      setMessage(
        `Command #${data.id} (${data.commandType}) was executed.`
      )

      await loadData()
    } catch (err) {
      setError(err.message || 'Could not process the next command.')
    } finally {
      setProcessingCommand(false)
    }
  }

  const undoLastCommand = async () => {
    setMessage('')
    setError('')
    setUndoing(true)

    try {
      const response = await fetch(`${API_URL}/commands/undo`, {
        method: 'POST',
      })

      const data = await response.json().catch(() => ({}))

      if (!response.ok) {
        throw new Error(data.message || 'There is no command to undo.')
      }

      setMessage(`Command #${data.id} was marked as undone.`)
      await loadData()
    } catch (err) {
      setError(err.message || 'Could not undo the last command.')
    } finally {
      setUndoing(false)
    }
  }

  const pendingCount = commands.length

  const executedCount = history.filter(
    (command) => command.status === 'Executed'
  ).length

  const criticalCount = activeErrors.length + commands.filter(
    (command) => {
      const type = command.commandType?.toLowerCase() ?? ''
      return type === 'emergencystop' || type === 'activatepump'
    }
  ).length

  const highPriorityActions = actions.filter(
    (action) => action.severity?.toLowerCase() === 'high'
  ).length

  const connectedCount = sensors.filter(
    (sensor) => sensor.status?.toLowerCase() === 'online'
  ).length

  if (loading) {
    return (
      <main className="command-page">
        <div className="command-loading">
          Loading Smart-X command centre...
        </div>
      </main>
    )
  }

  return (
    <main className="command-page">
      <section className="command-hero">
        <div>
          <p className="eyebrow">SMART-X / PART 2</p>
          <h1>Command Centre</h1>
          <p className="command-description">
            Manage device commands, monitor telemetry ingestion, review
            execution history and identify potential device issues.
          </p>
        </div>

        <button
          type="button"
          className="refresh-button"
          onClick={loadData}
        >
          ↻ Refresh data
        </button>
      </section>

      {error && (
        <div className="command-alert error-alert" role="alert">
          {error}
        </div>
      )}

      {message && (
        <div className="command-alert success-alert" role="status">
          {message}
        </div>
      )}

      <section className="command-stats">
        <article className="command-stat">
          <span>Pending commands</span>
          <strong>{pendingCount}</strong>
          <small>Waiting in the queue</small>
        </article>

        <article className="command-stat">
          <span>Executed commands</span>
          <strong>{executedCount}</strong>
          <small>Currently marked Executed</small>
        </article>

        <article className="command-stat">
          <span>Critical pending</span>
          <strong>{criticalCount}</strong>
          <small>Active alerts and priority commands</small>
        </article>

        <article className="command-stat">
          <span>Online devices</span>
          <strong>{connectedCount}</strong>
          <small>{sensors.length} registered devices total</small>
        </article>
      </section>

      <section className="command-panel">
        <div className="panel-heading">
          <div>
            <p className="eyebrow">SYSTEM MONITORING</p>
            <h2>Active alerts</h2>
            <p className="history-subtitle">
              Critical conditions detected from incoming sensor telemetry.
            </p>
          </div>
          <span className="queue-count">{activeErrors.length}</span>
        </div>

        {activeErrors.length === 0 ? (
          <div className="empty-state history-empty">
            <strong>No active alerts</strong>
            <p>Critical power, moisture or temperature conditions will appear here.</p>
          </div>
        ) : (
          <div className="command-list">
            {activeErrors.map((alert, index) => (
              <div className="command-item" key={`${alert}-${index}`}>
                <div className="command-item-main">
                  <span className="command-dot critical-dot" />
                  <div>
                    <strong>Critical alert</strong>
                    <span>{alert}</span>
                  </div>
                </div>
                <span className="command-status critical-status">ACTIVE</span>
              </div>
            ))}
          </div>
        )}
      </section>

      <section className="command-panel insights-panel">
        <div className="panel-heading">
          <div>
            <p className="eyebrow">PREDICTIVE ENGINE</p>
            <h2>Automated Insights</h2>
            <p className="history-subtitle">
              Recommendations based on recorded telemetry and command
              patterns.
            </p>
          </div>

          <button
            type="button"
            className="secondary-command-button"
            onClick={refreshInsights}
            disabled={insightsLoading}
          >
            {insightsLoading ? 'Analysing...' : '↻ Refresh insights'}
          </button>
        </div>

        <div className="insights-summary">
          <div>
            <span>Total suggestions</span>
            <strong>{actions.length}</strong>
          </div>

          <div>
            <span>High priority</span>
            <strong>{highPriorityActions}</strong>
          </div>
        </div>

        {insightsError && (
          <div className="command-alert error-alert" role="alert">
            {insightsError}
          </div>
        )}

        {actions.length === 0 ? (
          <div className="empty-state history-empty">
            <span>✧</span>
            <strong>No recommendations currently detected</strong>
            <p>
              No recommendations are currently being returned by the
              predictive engine. Record additional telemetry and refresh.
            </p>
          </div>
        ) : (
          <div className="insights-list">
            {actions.map((action, index) => (
              <article
                className="insight-item"
                key={`${action.sensorId}-${action.category}-${action.title}-${index}`}
              >
                <div className="insight-item-main">
                  <span
                    className={`insight-severity ${
                      action.severity?.toLowerCase() === 'high'
                        ? 'insight-severity-high'
                        : ''
                    }`}
                  >
                    {action.severity || 'Information'}
                  </span>

                  <div>
                    <strong>{action.title}</strong>
                    <span>{action.sensorName}</span>

                    <small>
                      {action.category} · Observed value:{' '}
                      {action.observedValue} {action.unit}
                    </small>

                    <p>{action.recommendation}</p>
                  </div>
                </div>

                <time>
                  {action.readingTimestamp
                    ? new Date(action.readingTimestamp).toLocaleString()
                    : 'Timestamp unavailable'}
                </time>
              </article>
            ))}
          </div>
        )}
      </section>

      <TelemetryQueue />

      <section className="command-layout">
        <article className="command-panel">
          <div className="panel-heading">
            <div>
              <p className="eyebrow">DEVICE CONTROL</p>
              <h2>Submit a command</h2>
            </div>

            <span className="panel-icon">⌁</span>
          </div>

          <form className="command-form" onSubmit={submitCommand}>
            <label htmlFor="command-sensor">Target device</label>

            <select
              id="command-sensor"
              value={selectedSensor}
              onChange={(event) => setSelectedSensor(event.target.value)}
              required
            >
              {sensors.length === 0 && (
                <option value="">No devices found</option>
              )}

              {sensors.map((sensor) => (
                <option key={sensor.id} value={sensor.id}>
                  {sensor.name} · {sensor.status}
                </option>
              ))}
            </select>

            <label htmlFor="command-type">Command category</label>

            <select
              id="command-type"
              value={commandType}
              onChange={(event) => setCommandType(event.target.value)}
            >
              <option value="WaterPump">Water Pump</option>
              <option value="SmartRelay">Smart Relay</option>
              <option value="Irrigation">Irrigation</option>
              <option value="EmergencyStop">
                Emergency Stop (Critical)
              </option>
            </select>

            <label htmlFor="command-value">Command value</label>

            <select
              id="command-value"
              value={commandValue}
              onChange={(event) => setCommandValue(event.target.value)}
            >
              <option value="ON">ON</option>
              <option value="OFF">OFF</option>
            </select>

            <button
              className="primary-command-button"
              type="submit"
              disabled={sending || sensors.length === 0}
            >
              {sending ? 'Submitting...' : '＋ Submit command'}
            </button>
          </form>

          <div className="command-note">
            Commands are simulated by the Smart-X API. This interface does
            not control physical devices.
          </div>
        </article>

        <article className="command-panel queue-panel">
          <div className="panel-heading">
            <div>
              <p className="eyebrow">LIVE QUEUE</p>
              <h2>Pending commands</h2>
            </div>

            <span className="queue-count">{pendingCount}</span>
          </div>

          <div className="queue-controls">
            <input
              type="search"
              value={search}
              onChange={(event) => setSearch(event.target.value)}
              placeholder="Search device or command..."
              aria-label="Search pending commands"
            />

            <select
              value={filter}
              onChange={(event) => setFilter(event.target.value)}
              aria-label="Filter command category"
            >
              <option value="All">All categories</option>
              <option value="Critical">Critical only</option>
              <option value="Normal">Normal only</option>
            </select>
          </div>

                    <div className="command-list">
            {filteredCommands.length === 0 ? (
              <div className="empty-state">
                <span>✓</span>
                <strong>No matching pending commands</strong>
                <p>Submit a command or change your search filter.</p>
              </div>
            ) : (
              filteredCommands.map((command) => (
                <div className="command-item" key={command.id}>
                  <div className="command-item-main">
                    <span
                      className={`command-dot ${
                        ['emergencystop', 'activatepump'].includes(
                          command.commandType?.toLowerCase()
                        )
                          ? 'critical-dot'
                          : ''
                      }`}
                    />
                    <div>
                      <strong>{command.commandType}</strong>
                      <span>{command.deviceName}</span>
                      <small>{command.macAddress}</small>
                    </div>
                  </div>

                  <div className="command-item-meta">
                    <strong>{command.value}</strong>
                    <span
                      className={`command-status ${
                        ['emergencystop', 'activatepump'].includes(
                          command.commandType?.toLowerCase()
                        )
                          ? 'critical-status'
                          : ''
                      }`}
                    >
                      {['emergencystop', 'activatepump'].includes(
                        command.commandType?.toLowerCase()
                      )
                        ? 'CRITICAL'
                        : command.status}
                    </span>
                  </div>
                </div>
              ))
            )}
          </div>
          <button
            type="button"
            className="primary-command-button process-button"
            onClick={processNext}
            disabled={pendingCount === 0 || processingCommand}
          >
            {processingCommand ? 'Processing...' : '▶ Process next command'}
          </button>
        </article>
      </section>

      <section className="command-panel history-panel">
        <div className="panel-heading">
          <div>
            <p className="eyebrow">AUDIT TRAIL</p>
            <h2>Command history</h2>
            <p className="history-subtitle">
              Review commands processed during this API session.
            </p>
          </div>

          <button
            type="button"
            className="secondary-command-button"
            onClick={undoLastCommand}
            disabled={history.length === 0 || undoing}
          >
            {undoing ? 'Undoing...' : '↶ Undo last command'}
          </button>
        </div>

        {history.length === 0 ? (
          <div className="empty-state history-empty">
            <span>◷</span>
            <strong>No command history yet</strong>
            <p>Processed commands will appear here.</p>
          </div>
        ) : (
          <div className="history-table-wrap">
            <table className="history-table">
              <thead>
                <tr>
                  <th>Command</th>
                  <th>Device</th>
                  <th>Value</th>
                  <th>Status</th>
                  <th>Created</th>
                  <th>Executed</th>
                </tr>
              </thead>

              <tbody>
                {history.map((command, index) => (
                  <tr key={`${command.id}-${index}`}>
                    <td>{command.commandType}</td>
                    <td>{command.deviceName}</td>
                    <td>{command.value}</td>

                    <td>
                      <span className="history-status">
                        {command.status}
                      </span>
                    </td>

                    <td>
                      {command.createdAt
                        ? new Date(command.createdAt).toLocaleString()
                        : 'Unavailable'}
                    </td>

                    <td>
                      {command.executedAt
                        ? new Date(command.executedAt).toLocaleString()
                        : 'Not executed'}
                    </td>
                  </tr>
                ))}
              </tbody>
            </table>
          </div>
        )}
      </section>
    </main>
  )
}

export default CommandStream
