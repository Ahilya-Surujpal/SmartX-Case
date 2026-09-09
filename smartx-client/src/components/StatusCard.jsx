function StatusCard({ status }) {
  const isOnline = status === 'Online'

  return (
    <div className={`status-card ${isOnline ? 'online' : 'offline'}`}>
      <div className="status-indicator"></div>

      <div>
        <h3>System Status</h3>
        <p>{isOnline ? 'Smart-X is Online' : 'Smart-X is Offline'}</p>
      </div>
    </div>
  )
}

export default StatusCard