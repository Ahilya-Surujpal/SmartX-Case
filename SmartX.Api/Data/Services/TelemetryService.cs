
using System.Text.Json;
using SmartX.Api.Data;
using SmartX.Api.Models;

namespace SmartX.Api.Services;

// Handles telemetry retrieval, FIFO ingestion, generic packets,
// and power calculations.
public class TelemetryService
{
    private readonly Queue<TelemetryReading> _incomingQueue = new();
    private readonly object _queueLock = new();

    // Adds an incoming reading to the FIFO queue.
    public TelemetryReading EnqueueReading(TelemetryReading reading)
    {
        reading.Timestamp = DateTime.UtcNow;

        lock (_queueLock)
        {
            _incomingQueue.Enqueue(reading);
        }

        return reading;
    }

    // Processes the oldest queued reading and saves it to history.
    public TelemetryReading? ProcessNextReading()
    {
        lock (_queueLock)
        {
            if (_incomingQueue.Count == 0)
            {
                return null;
            }

            var reading = _incomingQueue.Dequeue();
            TelemetryData.Readings.Add(reading);

            return reading;
        }
    }

    // Returns the current number of readings awaiting processing.
    public int GetIncomingQueueCount()
    {
        lock (_queueLock)
        {
            return _incomingQueue.Count;
        }
    }

    // Returns queued readings in FIFO order without removing them.
    public List<TelemetryReading> GetIncomingQueue()
    {
        lock (_queueLock)
        {
            return _incomingQueue.ToList();
        }
    }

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

    // Kept for compatibility with the existing Part 1 ingestion route.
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
