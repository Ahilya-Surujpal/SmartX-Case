
import { useCallback, useEffect, useMemo, useState } from 'react'
import './CommandStream.css'

const API_URL = 'http://localhost:5126/api'

function CommandStream() {
  const [commands, setCommands] = useState([])
  const [history, setHistory] = useState([])
  const [sensors, setSensors] = useState([])
  const [selectedSensor, setSelectedSensor] = useState('')
  const [commandType, setCommandType] = useState('WaterPump')
  const [commandValue, setCommandValue] = useState('ON')
  const [filter, setFilter] = useState('All')
  const [search, setSearch] = useState('')
  const [loading, setLoading] = useState(true)
  const [sending, setSending] = useState(false)
  const [message, setMessage] = useState('')
  const [error, setError] = useState('')

  const loadData = useCallback(async () => {
    try {
      const [pendingResponse, historyResponse, sensorsResponse] =
        await Promise.all([
          fetch(`${API_URL}/commands/pending`),
          fetch(`${API_URL}/commands/history`),
          fetch(`${API_URL}/sensors`),
        ])

      if (!pendingResponse.ok || !historyResponse.ok || !sensorsResponse.ok) {
        throw new Error('One or more Smart-X API requests failed.')
      }

      const [pendingData, historyData, sensorsData] = await Promise.all([
        pendingResponse.json(),
        historyResponse.json(),
        sensorsResponse.json(),
      ])

      setCommands(pendingData)
      setHistory(historyData)
      setSensors(sensorsData)

      setSelectedSensor((current) => {
        if (current && sensorsData.some(
          (sensor) => String(sensor.id) === current
        )) {
          return current
        }

        return sensorsData.length ? String(sensorsData[0].id) : ''
      })

      setError('')
    } catch (err) {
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

  const filteredCommands = useMemo(() => {
    return commands.filter((command) => {
      const matchesSearch = [
        command.deviceName,
        command.macAddress,
        command.commandType,
        command.value,
        command.status,
      ].some((value) =>
        String(value ?? '').toLowerCase().includes(search.toLowerCase())
      )

      const matchesFilter =
        filter === 'All' ||
        (filter === 'Critical' &&
          command.commandType?.toLowerCase() === 'emergencystop') ||
        (filter === 'Normal' &&
          command.commandType?.toLowerCase() !== 'emergencystop')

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

      setMessage(`Command #${data.id} (${data.commandType}) was executed.`)
      await loadData()
    } catch (err) {
      setError(err.message || 'Could not process the next command.')
    }
  }

  const undoLastCommand = async () => {
    setMessage('')
    setError('')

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
    }
  }

  const pendingCount = commands.length
  const executedCount = history.filter(
    (command) => command.status === 'Executed'
  ).length
  const criticalCount = commands.filter(
    (command) => command.commandType?.toLowerCase() === 'emergencystop'
  ).length

  if (loading) {
    return (
      <main className="command-page">
        <div className="command-loading">Loading Smart-X command centre...</div>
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
            Manage device commands, monitor the processing queue and review
            execution history from one central workspace.
          </p>
        </div>

        <button className="refresh-button" onClick={loadData}>
          ↻ Refresh data
        </button>
      </section>

      {error && <div className="command-alert error-alert">{error}</div>}
      {message && <div className="command-alert success-alert">{message}</div>}

      <section className="command-stats">
        <article className="command-stat">
          <span>Pending commands</span>
          <strong>{pendingCount}</strong>
          <small>Waiting in the queue</small>
        </article>

        <article className="command-stat">
          <span>Executed commands</span>
          <strong>{executedCount}</strong>
          <small>Recorded in the history stack</small>
        </article>

        <article className="command-stat">
          <span>Critical pending</span>
          <strong>{criticalCount}</strong>
          <small>EmergencyStop commands</small>
        </article>

        <article className="command-stat">
          <span>Connected devices</span>
          <strong>{sensors.length}</strong>
          <small>Registered Smart-X devices</small>
        </article>
      </section>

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
              {sensors.length === 0 && <option value="">No devices found</option>}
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
              <option value="EmergencyStop">Emergency Stop (Critical)</option>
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

            <button className="primary-command-button" type="submit" disabled={sending || !sensors.length}>
              {sending ? 'Submitting...' : '＋ Submit command'}
            </button>
          </form>

          <div className="command-note">
            Commands are simulated by the Smart-X API. No physical device is
            controlled by this interface.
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
                        command.commandType?.toLowerCase() === 'emergencystop'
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
                        command.commandType?.toLowerCase() === 'emergencystop'
                          ? 'critical-status'
                          : ''
                      }`}
                    >
                      {command.commandType?.toLowerCase() === 'emergencystop'
                        ? 'CRITICAL'
                        : command.status}
                    </span>
                  </div>
                </div>
              ))
            )}
          </div>

          <button
            className="primary-command-button process-button"
            onClick={processNext}
            disabled={pendingCount === 0}
          >
            ▶ Process next command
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

          <button className="secondary-command-button" onClick={undoLastCommand} disabled={history.length === 0}>
            ↶ Undo last command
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
                    <td>{new Date(command.createdAt).toLocaleString()}</td>
                    <td>
                      {command.executedAt
                        ? new Date(command.executedAt).toLocaleString()
                        : '—'}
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
