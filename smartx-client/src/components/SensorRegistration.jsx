import { useState } from 'react'

function SensorRegistration({ onSensorRegistered }) {
  const [formData, setFormData] = useState({
    name: '',
    macAddress: '',
    location: '',
    type: '',
    description: ''
  })

  const [message, setMessage] = useState('')
  const [error, setError] = useState('')
  const [submitting, setSubmitting] = useState(false)

  const handleChange = (event) => {
    const { name, value } = event.target

    setFormData((currentData) => ({
      ...currentData,
      [name]: value
    }))
  }

  const handleSubmit = async (event) => {
    event.preventDefault()

    setMessage('')
    setError('')
    setSubmitting(true)

    try {
      const response = await fetch('http://localhost:5126/api/sensors', {
        method: 'POST',
        headers: {
          'Content-Type': 'application/json'
        },
        body: JSON.stringify({
          ...formData,
          status: 'Online'
        })
      })

      const data = await response.json()

      if (!response.ok) {
        const validationMessage =
          data.errors?.join(' ') ||
          data.message ||
          'Unable to register the sensor.'

        throw new Error(validationMessage)
      }

      setMessage(
        `Sensor registered successfully. "${data.name}" has been added to the Smart-X monitoring network.`
      )

      setFormData({
        name: '',
        macAddress: '',
        location: '',
        type: '',
        description: ''
      })

      if (onSensorRegistered) {
        onSensorRegistered(data)
      }
    } catch (err) {
      setError(err.message)
    } finally {
      setSubmitting(false)
    }
  }

  return (
    <section className="registration-section">
      <div className="section-heading">
        <p className="eyebrow">DEVICE REGISTRATION</p>

        <h2>Register Sensor</h2>

        <p>
          Add a sensor to the Smart-X monitoring network.
        </p>
      </div>

      <form
        className="registration-form"
        onSubmit={handleSubmit}
      >
        <div className="form-grid">
          <div className="form-group">
            <label htmlFor="name">
              Sensor Name
            </label>

            <input
              id="name"
              name="name"
              type="text"
              value={formData.name}
              onChange={handleChange}
              placeholder="e.g. Hydroponic-Light-D02"
              required
            />
          </div>

          <div className="form-group">
            <label htmlFor="macAddress">
              MAC Address / Device ID
            </label>

            <input
              id="macAddress"
              name="macAddress"
              type="text"
              value={formData.macAddress}
              onChange={handleChange}
              placeholder="e.g. AA:BB:CC:44:55:01"
              maxLength="17"
              required
            />
          </div>

          <div className="form-group">
            <label htmlFor="location">
              Deployment Location
            </label>

            <input
              id="location"
              name="location"
              type="text"
              value={formData.location}
              onChange={handleChange}
              placeholder="e.g. Hydroponic Farm - Zone A"
              required
            />
          </div>

          <div className="form-group">
            <label htmlFor="type">
              Sensor Category
            </label>

            <select
              id="type"
              name="type"
              value={formData.type}
              onChange={handleChange}
              required
            >
              <option value="">
                Select sensor category
              </option>

              <option value="Temperature">
                Temperature
              </option>

              <option value="Soil Moisture">
                Soil Moisture
              </option>

              <option value="Power">
                Power
              </option>

              <option value="Humidity">
                Humidity
              </option>

              <option value="Valve State">
                Valve State
              </option>
            </select>
          </div>
        </div>

        <div className="form-group">
          <label htmlFor="description">
            Description
          </label>

          <textarea
            id="description"
            name="description"
            value={formData.description}
            onChange={handleChange}
            placeholder="Describe what this sensor monitors..."
            rows="3"
          />
        </div>

        {message && (
          <div className="form-message success-message">
            {message}
          </div>
        )}

        {error && (
          <div className="form-message error-message">
            {error}
          </div>
        )}

        <button
          type="submit"
          className="registration-button"
          disabled={submitting}
        >
          {submitting
            ? 'Registering Sensor...'
            : 'Register Sensor'}
        </button>
      </form>
    </section>
  )
}

export default SensorRegistration