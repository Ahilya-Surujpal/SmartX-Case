using SmartX.Api.Data;
using SmartX.Api.Models;

namespace SmartX.Api.Services;
// Handles sensor retrieval and registration operations.
public class SensorService
{
    public List<Sensor> GetAllSensors()
    {
        return SensorData.Sensors;
    }

    public Sensor? GetSensorById(int id)
    {
        return SensorData.Sensors.FirstOrDefault(sensor => sensor.Id == id);
    }

    public Sensor RegisterSensor(Sensor sensor)
    {
        sensor.Id = SensorData.Sensors.Count > 0
            ? SensorData.Sensors.Max(s => s.Id) + 1
            : 1;

        sensor.LastSeen = DateTime.UtcNow;

        SensorData.Sensors.Add(sensor);

        return sensor;
    }
}