using SmartX.Api.Models;

namespace SmartX.Api.Data;
// Provides the sample telemetry readings used by the Smart-X dashboard.
public static class TelemetryData
{
    public static TelemetryCollection<TelemetryReading> Readings { get; } =
        new TelemetryCollection<TelemetryReading>();

    static TelemetryData()
    {
        Readings.AddRange(
        [
            new TelemetryReading
            {
                SensorId = 1,
                SensorName = "Hydroponic-Temp-A01",
                Value = 24.5f,
                DataType = "float",
                Unit = "°C",
                Timestamp = DateTime.UtcNow.AddMinutes(-1)
            },

            new TelemetryReading
            {
                SensorId = 2,
                SensorName = "Hydroponic-Moisture-A01",
                Value = 68.2f,
                DataType = "float",
                Unit = "%",
                Timestamp = DateTime.UtcNow.AddMinutes(-2)
            },

            new TelemetryReading
            {
                SensorId = 3,
                SensorName = "Facility-Power-B02",
                Value = 4850,
                DataType = "int",
                Unit = "W",
                Timestamp = DateTime.UtcNow.AddMinutes(-3)
            },

            new TelemetryReading
            {
                SensorId = 4,
                SensorName = "Greenhouse-Humidity-C01",
                Value = 72.5f,
                DataType = "float",
                Unit = "%",
                Timestamp = DateTime.UtcNow.AddMinutes(-1)
            },

            new TelemetryReading
            {
                SensorId = 5,
                SensorName = "Irrigation-Valve-A04",
                Value = false,
                DataType = "bool",
                Unit = "state",
                Timestamp = DateTime.UtcNow.AddMinutes(-10)
            }
        ]);
    }
}