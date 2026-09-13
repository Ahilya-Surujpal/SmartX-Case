using System.Text.Json;
using SmartX.Api.Data;
using SmartX.Api.Models;

namespace SmartX.Api.Services;
// Handles telemetry retrieval, ingestion, generic packets and power calculations.
public class TelemetryService
{
    public List<TelemetryReading> GetAllReadings()
    {
        return TelemetryData.Readings
            .OrderByDescending(reading => reading.Timestamp)
            .ToList();
    }

    public List<TelemetryReading> GetReadingsBySensorId(int sensorId)
    {
        return TelemetryData.Readings
            .Where(reading => reading.SensorId == sensorId)
            .OrderByDescending(reading => reading.Timestamp)
            .ToList();
    }

    public TelemetryReading AddReading(TelemetryReading reading)
    {
        reading.Timestamp = DateTime.UtcNow;

        TelemetryData.Readings.Add(reading);

        return reading;
    }

    public object CreateTelemetryPacket(TelemetryReading reading)
    {
        return reading.DataType.ToLowerInvariant() switch
        {
            "float" => new TelemetryPacket<float>
            {
                SensorId = reading.SensorId,
                SensorName = reading.SensorName,
                Value = ConvertTelemetryValue<float>(reading.Value),
                Timestamp = reading.Timestamp,
                Unit = reading.Unit
            },

            "int" => new TelemetryPacket<int>
            {
                SensorId = reading.SensorId,
                SensorName = reading.SensorName,
                Value = ConvertTelemetryValue<int>(reading.Value),
                Timestamp = reading.Timestamp,
                Unit = reading.Unit
            },

            "bool" => new TelemetryPacket<bool>
            {
                SensorId = reading.SensorId,
                SensorName = reading.SensorName,
                Value = ConvertTelemetryValue<bool>(reading.Value),
                Timestamp = reading.Timestamp,
                Unit = reading.Unit
            },

            _ => throw new ArgumentException(
                $"Unsupported telemetry data type: {reading.DataType}")
        };
    }

    public PowerReading CalculateTotalPower()
    {
        var powerReadings = TelemetryData.Readings
            .Where(reading => reading.DataType == "int" &&
                              reading.Unit == "W")
            .Select(reading => new PowerReading(
                ConvertTelemetryValueToDouble(reading.Value)))
            .ToList();

        var totalPower = new PowerReading(0);

        foreach (var reading in powerReadings)
        {
            totalPower += reading;
        }

        return totalPower;
    }

    private static T ConvertTelemetryValue<T>(object? value)
    {
        if (value is JsonElement jsonElement)
        {
            return jsonElement.Deserialize<T>()!;
        }

        return (T)Convert.ChangeType(value, typeof(T));
    }

    private static double ConvertTelemetryValueToDouble(object? value)
    {
        if (value is JsonElement jsonElement)
        {
            if (jsonElement.ValueKind == JsonValueKind.Number)
            {
                return jsonElement.GetDouble();
            }

            return 0;
        }

        return Convert.ToDouble(value);
    }
}