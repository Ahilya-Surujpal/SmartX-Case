import { useEffect, useState } from 'react'
import StatusCard from '../components/StatusCard'
import SensorRegistration from '../components/SensorRegistration'
import SensorAttachments from '../components/SensorAttachments'
import TelemetryFeedback from '../components/TelemetryFeedback'
import '../App.css'

function Dashboard() {
  const [apiStatus, setApiStatus] = useState('Connecting...')
  const [sensors, setSensors] = useState([])
  const [telemetry, setTelemetry] = useState([])
  const [loading, setLoading] = useState(true)
  const [error, setError] = useState('')

  const loadDashboardData = async () => {
    try {
      setLoading(true)
      setError('')

      const [statusResponse, sensorsResponse, telemetryResponse] =
        await Promise.all([
          fetch('http://localhost:5126/api/status'),
          fetch('http://localhost:5126/api/sensors'),
          fetch('http://localhost:5126/api/telemetry')
        ])

      if (
        !statusResponse.ok ||
        !sensorsResponse.ok ||
        !telemetryResponse.ok
      ) {
        throw new Error('Unable to retrieve Smart-X data.')
      }

      const statusData = await statusResponse.json()
      const sensorData = await sensorsResponse.json()
      const telemetryData = await telemetryResponse.json()

      setApiStatus(statusData.status)
      setSensors(sensorData)
      setTelemetry(telemetryData)
    } catch (err) {
      setApiStatus('Offline')
      setError('Unable to connect to the Smart-X API.')
    } finally {
      setLoading(false)
    }
  }

  useEffect(() => {
    loadDashboardData()
  }, [])

  const handleSensorRegistered = () => {
    loadDashboardData()
  }

  if (loading) {
    return (
      <main className="dashboard">
        <div className="loading-state">
          <h2>Connecting to Smart-X</h2>
          <p>Retrieving sensor and telemetry data...</p>
        </div>
      </main>
    )
  }

  return (
    <main className="dashboard">
      <section className="dashboard-header">
        <div>
          <p className="eyebrow">SMART-X CONTROL CENTRE</p>

          <h1>Telemetry Dashboard</h1>

          <p>
            Monitor connected sensors and view the latest telemetry data.
          </p>
        </div>

        <StatusCard status={apiStatus} />
      </section>

      {error && (
        <div className="error-state">
          <strong>Connection Issue</strong>
          <p>{error}</p>
        </div>
      )}

      <section className="dashboard-summary">
        <div className="summary-card">
          <span>Total Sensors</span>
          <strong>{sensors.length}</strong>
        </div>

        <div className="summary-card">
          <span>Telemetry Readings</span>
          <strong>{telemetry.length}</strong>
        </div>

        <div className="summary-card">
          <span>Online Sensors</span>
          <strong>
            {sensors.filter((sensor) => sensor.status === 'Online').length}
          </strong>
        </div>

        <div className="summary-card">
          <span>Attention Required</span>
          <strong>
            {
              sensors.filter(
                (sensor) =>
                  sensor.status === 'Warning' ||
                  sensor.status === 'Offline'
              ).length
            }
          </strong>
        </div>
      </section>

      <SensorRegistration
        onSensorRegistered={handleSensorRegistered}
      />

  <SensorAttachments sensors={sensors} />
<TelemetryFeedback telemetry={telemetry} />

      <section className="sensor-section">
        <div className="section-heading">
          <div>
            <p className="eyebrow">SENSOR NETWORK</p>
            <h2>Registered Sensors</h2>
          </div>
        </div>

        <div className="sensor-grid">
          {sensors.map((sensor) => (
            <article className="sensor-card" key={sensor.id}>
              <div className="sensor-card-top">
                <span
                  className={`sensor-status ${sensor.status.toLowerCase()}`}
                >
                  {sensor.status}
                </span>

                <span className="sensor-type">
                  {sensor.type}
                </span>
              </div>

              <h3>{sensor.name}</h3>

              <p>{sensor.description}</p>

              <div className="sensor-details">
                <span>MAC Address</span>

                <strong>{sensor.macAddress}</strong>
              </div>

              <div className="sensor-details">
                <span>Location</span>

                <strong>{sensor.location}</strong>
              </div>

              <div className="sensor-details">
                <span>Last Seen</span>

                <strong>
                  {new Date(sensor.lastSeen).toLocaleString()}
                </strong>
              </div>
            </article>
          ))}
        </div>
      </section>

      <section className="telemetry-section">
        <div className="section-heading">
          <div>
            <p className="eyebrow">LIVE DATA</p>
            <h2>Latest Telemetry</h2>
          </div>
        </div>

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
              {telemetry.map((reading, index) => (
                <tr
                  key={`${reading.sensorId}-${reading.timestamp}-${index}`}
                >
                  <td>{reading.sensorName}</td>

                  <td>{String(reading.value)}</td>

                  <td>{reading.dataType}</td>

                  <td>{reading.unit}</td>

                  <td>
                    {new Date(reading.timestamp).toLocaleString()}
                  </td>
                </tr>
              ))}
            </tbody>
          </table>
        </div>
      </section>
    </main>
  )
}

export default Dashboard