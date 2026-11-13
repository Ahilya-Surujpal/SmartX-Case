
import { useState } from 'react'
import Dashboard from './pages/Dashboard'
import CommandStream from './pages/CommandStream'
import NetworkTopology from './pages/NetworkTopology'
import './App.css'

function App() {
  const [currentPage, setCurrentPage] = useState('landing')

  if (currentPage !== 'landing') {
    return (
      <>
        <button
          className="back-button"
          onClick={() => setCurrentPage('landing')}
        >
          ← Back to Smart-X
        </button>

        {currentPage === 'dashboard' && <Dashboard />}

        {currentPage === 'command-stream' && <CommandStream />}

        {currentPage === 'network-topology' && <NetworkTopology />}
      </>
    )
  }

  return (
    <main className="landing-page">
      <section className="landing-hero">
        <p className="eyebrow">SMART-X IOT ECOSYSTEM</p>
        <h1>Smart-X</h1>
        <h2>Intelligent IoT Monitoring &amp; Management</h2>
        <p className="landing-description">
          Monitor connected devices, analyse telemetry data and manage
          distributed IoT environments through a centralised platform.
        </p>
      </section>

      <section className="pillar-section">
        <div className="section-heading">
          <p className="eyebrow">SYSTEM ARCHITECTURE</p>
          <h2>Smart-X Platform</h2>
          <p>Select an available system capability below.</p>
        </div>

        <div className="pillar-grid">
          <article className="pillar-card active">
            <div className="pillar-number">01</div>
            <span className="pillar-status active-status">ACTIVE</span>

            <h3>Sensor Data &amp; Telemetry</h3>

            <p>
              Register sensors, monitor telemetry readings and view the
              current status of the Smart-X sensor network.
            </p>

            <button
              className="pillar-button"
              onClick={() => setCurrentPage('dashboard')}
            >
              Open Dashboard <span>→</span>
            </button>
          </article>

          <article className="pillar-card active">
            <div className="pillar-number">02</div>
            <span className="pillar-status active-status">ACTIVE</span>

            <h3>Real-Time Command Stream &amp; History</h3>

            <p>
              Submit device commands, monitor critical actions, filter
              pending commands and review execution history.
            </p>

            <button
              className="pillar-button"
              onClick={() => setCurrentPage('command-stream')}
            >
              Open Command Centre <span>→</span>
            </button>
          </article>

          <article className="pillar-card active">
            <div className="pillar-number">03</div>
            <span className="pillar-status active-status">ACTIVE</span>

            <h3>Network Topology &amp; Mesh Routing</h3>

            <p>
              Visualise connected IoT devices, monitor network connectivity,
              analyse historical telemetry and calculate energy-efficient
              mesh routing paths.
            </p>

            <button
              className="pillar-button"
              onClick={() => setCurrentPage('network-topology')}
            >
              Open Network Centre <span>→</span>
            </button>
          </article>
        </div>
      </section>

      <footer className="landing-footer">
        <span>SMART-X</span>
        <span>Part 1 • Telemetry | Part 2 • Command Stream | Part 3 • Mesh Routing</span>
      </footer>
    </main>
  )
}

export default App
