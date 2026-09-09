function TelemetryFeedback({ telemetry }) {
  const feedback = []

  telemetry.forEach((reading) => {
    const value = Number(reading.value)

    if (
      reading.sensorName === 'Facility-Power-B02' &&
      reading.unit === 'W' &&
      value > 4500
    ) {
      feedback.push({
        type: 'warning',
        title: 'High Power Consumption',
        message: `${reading.sensorName} is currently using ${value} W. Review facility power usage.`
      })
    }

    if (
      reading.sensorName === 'Greenhouse-Humidity-C01' &&
      reading.unit === '%' &&
      value > 70
    ) {
      feedback.push({
        type: 'warning',
        title: 'High Humidity Detected',
        message: `${reading.sensorName} is reporting ${value}% humidity. Check greenhouse ventilation.`
      })
    }

    if (
      reading.sensorName === 'Hydroponic-Moisture-A01' &&
      reading.unit === '%' &&
      value < 50
    ) {
      feedback.push({
        type: 'warning',
        title: 'Low Moisture Level',
        message: `${reading.sensorName} is reporting ${value}% moisture. Consider checking the irrigation system.`
      })
    }

    if (
      reading.sensorName === 'Irrigation-Valve-A04' &&
      reading.dataType === 'bool' &&
      reading.value === false
    ) {
      feedback.push({
        type: 'alert',
        title: 'Irrigation Valve Inactive',
        message: `${reading.sensorName} is currently inactive. Check the irrigation system if watering is required.`
      })
    }
  })

  return (
    <section className="feedback-section">
      <div className="section-heading">
        <p className="eyebrow">CONTEXT-AWARE FEEDBACK</p>

        <h2>System Insights</h2>

        <p>
          Smart-X analyses current telemetry values and provides
          context-specific feedback when attention may be required.
        </p>
      </div>

      {feedback.length === 0 ? (
        <div className="feedback-clear">
          <strong>All monitored conditions look normal.</strong>

          <span>
            No immediate telemetry issues were detected.
          </span>
        </div>
      ) : (
        <div className="feedback-list">
          {feedback.map((item, index) => (
            <article
              className={`feedback-card ${item.type}`}
              key={`${item.title}-${index}`}
            >
              <div className="feedback-icon">
                !
              </div>

              <div className="feedback-content">
                <h3>{item.title}</h3>

                <p>{item.message}</p>
              </div>
            </article>
          ))}
        </div>
      )}
    </section>
  )
}

export default TelemetryFeedback