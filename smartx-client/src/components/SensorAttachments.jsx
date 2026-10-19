import { useState } from 'react'

function SensorAttachments({ sensors }) {
  const [selectedSensorId, setSelectedSensorId] = useState('')
  const [selectedFile, setSelectedFile] = useState(null)
  const [attachments, setAttachments] = useState([])
  const [message, setMessage] = useState('')
  const [error, setError] = useState('')
  const [uploading, setUploading] = useState(false)

  const handleSensorChange = async (event) => {
    const sensorId = event.target.value

    setSelectedSensorId(sensorId)
    setMessage('')
    setError('')

    if (!sensorId) {
      setAttachments([])
      return
    }

    try {
      const response = await fetch(
        `http://localhost:5126/api/sensors/${sensorId}/attachments`
      )

      if (!response.ok) {
        throw new Error('Unable to retrieve sensor attachments.')
      }

      const data = await response.json()

      setAttachments(data)
    } catch (err) {
      setAttachments([])
      setError(err.message)
    }
  }

  const handleFileChange = (event) => {
    const file = event.target.files[0]

    setSelectedFile(file || null)
    setMessage('')
    setError('')
  }

  const handleUpload = async (event) => {
    event.preventDefault()

    setMessage('')
    setError('')

    if (!selectedSensorId) {
      setError('Please select a sensor first.')
      return
    }

    if (!selectedFile) {
      setError('Please choose a file first.')
      return
    }

    setUploading(true)

    try {
      const formData = new FormData()

      formData.append('file', selectedFile)

      const response = await fetch(
        `http://localhost:5126/api/attachments?sensorId=${selectedSensorId}`,
        {
          method: 'POST',
          body: formData
        }
      )

      const responseText = await response.text()

      let data = null

      if (responseText) {
        try {
          data = JSON.parse(responseText)
        } catch {
          data = null
        }
      }

      if (!response.ok) {
        throw new Error(
          data?.message || 'Unable to upload the attachment.'
        )
      }

      setMessage(
        `Attachment "${data?.fileName || selectedFile.name}" uploaded successfully.`
      )

      setSelectedFile(null)

      const attachmentsResponse = await fetch(
        `http://localhost:5126/api/sensors/${selectedSensorId}/attachments`
      )

      if (attachmentsResponse.ok) {
        const attachmentData = await attachmentsResponse.json()

        setAttachments(attachmentData)
      }

      event.target.reset()
    } catch (err) {
      setError(err.message)
    } finally {
      setUploading(false)
    }
  }

  return (
    <section className="attachment-section">
      <div className="section-heading">
        <p className="eyebrow">SENSOR FILES</p>

        <h2>Sensor Attachments</h2>

        <p>
          Attach configuration files, deployment photos or hardware
          logs to a specific sensor profile.
        </p>
      </div>

      <form
        className="attachment-form"
        onSubmit={handleUpload}
      >
        <div className="form-group">
          <label htmlFor="attachmentSensor">
            Select Sensor
          </label>

          <select
            id="attachmentSensor"
            value={selectedSensorId}
            onChange={handleSensorChange}
          >
            <option value="">
              Select a sensor
            </option>

            {sensors.map((sensor) => (
              <option
                key={sensor.id}
                value={sensor.id}
              >
                {sensor.name}
              </option>
            ))}
          </select>
        </div>

        <div className="form-group">
          <label htmlFor="sensorFile">
            Attachment
          </label>

          <input
            id="sensorFile"
            type="file"
            onChange={handleFileChange}
          />
        </div>

        {selectedFile && (
          <div className="selected-file">
            <span>Selected file</span>

            <strong>{selectedFile.name}</strong>
          </div>
        )}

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
          disabled={uploading}
        >
          {uploading
            ? 'Uploading File...'
            : 'Upload Attachment'}
        </button>
      </form>

      {selectedSensorId && (
        <div className="attachment-list">
          <div className="attachment-list-heading">
            <p className="eyebrow">ATTACHED FILES</p>

            <h3>Files for Selected Sensor</h3>
          </div>

          {attachments.length === 0 ? (
            <p className="empty-attachments">
              No attachments have been uploaded for this sensor yet.
            </p>
          ) : (
            <div className="attachment-items">
              {attachments.map((attachment) => (
                <div
                  className="attachment-item"
                  key={attachment.id}
                >
                  <div>
                    <strong>{attachment.fileName}</strong>

                    <span>
                      {attachment.contentType} •{' '}
                      {attachment.fileSize} bytes
                    </span>
                  </div>

                  <a
                    href={`http://localhost:5126/api/attachments/${attachment.filePath}`}
                    target="_blank"
                    rel="noreferrer"
                  >
                    View File
                  </a>
                </div>
              ))}
            </div>
          )}
        </div>
      )}
    </section>
  )
}

export default SensorAttachments