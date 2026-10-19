
import { useCallback, useEffect, useState } from 'react'

const API_URL = 'http://localhost:5126/api'

function TelemetryQueue() {
  const [queue, setQueue] = useState([])
  const [queueCount, setQueueCount] = useState(0)
  const [readings, setReadings] = useState([])
  const [loading, setLoading] = useState(true)
  const [processing, setProcessing] = useState(false)
  const [error, setError] = useState('')
  const [message, setMessage] = useState('')

  const loadTelemetry = useCallback(async () => {
    try {
      const [queueResponse, readingsResponse] = await Promise.all([
        fetch(`${API_URL}/telemetry/queue`),
        fetch(`${API_URL}/telemetry`),
      ])

      if (!queueResponse.ok || !readingsResponse.ok) {
        throw new Error('The telemetry API returned an error.')
      }

      const [queueData, readingsData] = await Promise.all([
        queueResponse.json(),
        readingsResponse.json(),
      ])

      setQueue(queueData)
      setQueueCount(queueData.length)
      setReadings(readingsData)
      setError('')
    } catch {
      setError(
        'Could not load telemetry. Check that the Smart-X API is running.'
      )
    } finally {
      setLoading(false)
    }
  }, [])

  useEffect(() => {
    loadTelemetry()
  }, [loadTelemetry])

  const processNextReading = async () => {
    setProcessing(true)
    setMessage('')
    setError('')

    try {
      const response = await fetch(
        `${API_URL}/telemetry/queue/process-next`,
        { method: 'POST' }
      )

      if (response.status === 204) {
        setMessage('The telemetry queue is empty.')
        await loadTelemetry()
        return
      }

      const data = await response.json()

      if (!response.ok) {
        throw new Error(data.message || 'Could not process telemetry.')
      }

      const reading = data.processedReading

      setMessage(
        `Processed ${reading.sensorName || `sensor #${reading.sensorId}`} successfully.`
      )

      await loadTelemetry()
    } catch (err) {
      setError(err.message || 'Could not process the next reading.')
    } finally {
      setProcessing(false)
    }
  }

  const formatValue = (value) => {
    if (value === null || value === undefined) return 'N/A'

    if (typeof value === 'object') {
      if ('value' in value) return String(value.value)
      return JSON.stringify(value)
    }

    return String(value)
  }

  const formatTimestamp = (timestamp) => {
    if (!timestamp) return 'Timestamp unavailable'

    const date = new Date(timestamp)

    return Number.isNaN(date.getTime())
      ? 'Timestamp unavailable'
      : date.toLocaleString()
  }

  if (loading) {
    return (
      <section className="telemetry-queue-panel">
        <p>Loading telemetry queue...</p>
      </section>
    )
  }

  return (
    <section className="telemetry-queue-panel">
      <div className="telemetry-queue-heading">
        <div>
          <p className="telemetry-eyebrow">SENSOR INGESTION</p>
          <h2>Telemetry Queue</h2>
          <p>
            Incoming readings are processed in first-in, first-out order.
          </p>
        </div>

        <button
          type="button"
          className="telemetry-secondary-button"
          onClick={loadTelemetry}
          disabled={processing}
        >
          ↻ Refresh
        </button>
      </div>

      <div className="telemetry-queue-stats">
        <article>
          <span>Waiting to process</span>
          <strong>{queueCount}</strong>
        </article>

        <article>
          <span>Recorded readings</span>
          <strong>{readings.length}</strong>
        </article>
      </div>

      {error && (
        <div className="telemetry-message telemetry-error" role="alert">
          {error}
        </div>
      )}

      {message && (
        <div className="telemetry-message telemetry-success" role="status">
          {message}
        </div>
      )}

      <div className="telemetry-queue-actions">
        <div>
          <h3>Incoming readings</h3>
          <p>The oldest queued reading is processed first.</p>
        </div>

        <button
          type="button"
          className="telemetry-primary-button"
          onClick={processNextReading}
          disabled={processing || queueCount === 0}
        >
          {processing ? 'Processing...' : '▶ Process next reading'}
        </button>
      </div>

      {queue.length === 0 ? (
        <div className="telemetry-empty">
          <strong>The queue is empty</strong>
          <p>
            New readings submitted through the telemetry queue endpoint will
            appear here.
          </p>
        </div>
      ) : (
        <div className="telemetry-table-wrapper">
          <table className="telemetry-table">
            <thead>
              <tr>
                <th>Queue position</th>
                <th>Sensor</th>
                <th>Value</th>
                <th>Type</th>
                <th>Received</th>
              </tr>
            </thead>

            <tbody>
              {queue.map((reading, index) => (
                <tr key={`${reading.sensorId}-${reading.timestamp}-${index}`}>
                  <td>
                    <span className={index === 0 ? 'telemetry-first' : ''}>
                      {index + 1}
                      {index === 0 ? ' · NEXT' : ''}
                    </span>
                  </td>
                  <td>
                    <strong>
                      {reading.sensorName || `Sensor #${reading.sensorId}`}
                    </strong>
                    <small>ID: {reading.sensorId}</small>
                  </td>
                  <td>
                    {formatValue(reading.value)} {reading.unit || ''}
                  </td>
                  <td>{reading.dataType || 'Unknown'}</td>
                  <td>{formatTimestamp(reading.timestamp)}</td>
                </tr>
              ))}
            </tbody>
          </table>
        </div>
      )}

      <div className="telemetry-history-heading">
        <h3>Recently recorded telemetry</h3>
        <span>{readings.length} readings</span>
      </div>

      {readings.length === 0 ? (
        <div className="telemetry-empty">
          No telemetry readings have been recorded yet.
        </div>
      ) : (
        <div className="telemetry-recorded-list">
          {readings.slice(0, 5).map((reading, index) => (
            <article
              className="telemetry-recorded-item"
              key={`${reading.sensorId}-${reading.timestamp}-${index}`}
            >
              <div>
                <strong>
                  {reading.sensorName || `Sensor #${reading.sensorId}`}
                </strong>
                <small>{formatTimestamp(reading.timestamp)}</small>
              </div>

              <strong>
                {formatValue(reading.value)} {reading.unit || ''}
              </strong>
            </article>
          ))}
        </div>
      )}
    </section>
  )
}

export default TelemetryQueue
