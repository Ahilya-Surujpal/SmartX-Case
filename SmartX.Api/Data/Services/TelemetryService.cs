
using System.Globalization;
using System.Text.Json;
using SmartX.Api.Data;
using SmartX.Api.Data.Part2;
using SmartX.Api.Data.Part3;
using SmartX.Api.Models;

namespace SmartX.Api.Services;

public class TelemetryService
{
    private readonly Queue<TelemetryReading> _incomingQueue = new();
    private readonly object _queueLock = new();

    private readonly SensorService _sensorService;
    private readonly CommandProcessingService _commandService;
    private readonly TelemetryAvlTreeService _historyTree;

    public TelemetryService(
        SensorService sensorService,
        CommandProcessingService commandService,
        TelemetryAvlTreeService historyTree)
    {
        _sensorService = sensorService
            ?? throw new ArgumentNullException(nameof(sensorService));

        _commandService = commandService
            ?? throw new ArgumentNullException(nameof(commandService));

        _historyTree = historyTree
            ?? throw new ArgumentNullException(nameof(historyTree));
    }

    public TelemetryReading EnqueueReading(TelemetryReading reading)
    {
        ArgumentNullException.ThrowIfNull(reading);
        reading.Timestamp = DateTime.UtcNow;

        try
        {
            var sensor = _sensorService.GetSensorById(reading.SensorId);

            // Critical readings bypass the ordinary FIFO queue.
            if (TryGetCriticalAlert(
                reading,
                sensor,
                out var alert,
                out var commandType,
                out var commandValue))
            {
                SaveReading(reading, detectCritical: false);

                ProcessCriticalAlert(
                    reading,
                    sensor!,
                    alert,
                    commandType,
                    commandValue);

                return reading;
            }

            lock (_queueLock)
            {
                _incomingQueue.Enqueue(reading);
            }

            return reading;
        }
        catch (Exception ex)
        {
            throw new InvalidOperationException(
                "Unable to enqueue the telemetry reading.",
                ex);
        }
    }

    public TelemetryReading? ProcessNextReading()
    {
        TelemetryReading reading;

        lock (_queueLock)
        {
            if (_incomingQueue.Count == 0)
                return null;

            reading = _incomingQueue.Dequeue();
        }

        SaveReading(reading);
        return reading;
    }

    public int GetIncomingQueueCount()
    {
        lock (_queueLock)
        {
            return _incomingQueue.Count;
        }
    }

    public List<TelemetryReading> GetIncomingQueue()
    {
        lock (_queueLock)
        {
            return _incomingQueue.ToList();
        }
    }

    public List<TelemetryReading> GetAllReadings()
    {
        lock (_queueLock)
        {
            return TelemetryData.Readings
                .OrderByDescending(r => r.Timestamp)
                .ToList();
        }
    }

    public List<TelemetryReading> GetReadingsBySensorId(int sensorId)
    {
        lock (_queueLock)
        {
            return TelemetryData.Readings
                .Where(r => r.SensorId == sensorId)
                .OrderByDescending(r => r.Timestamp)
                .ToList();
        }
    }

    // Retrieves historical telemetry using the AVL timestamp index.
    public List<TelemetryReading> GetHistoricalReadings(
        DateTime startTime,
        DateTime endTime,
        int? sensorId = null)
    {
        return _historyTree.GetReadingsInRange(
            startTime,
            endTime,
            sensorId);
    }

    public int GetHistoricalReadingCount()
    {
        return _historyTree.GetReadingCount();
    }

    public TelemetryReading AddReading(TelemetryReading reading)
    {
        ArgumentNullException.ThrowIfNull(reading);
        reading.Timestamp = DateTime.UtcNow;

        SaveReading(reading);
        return reading;
    }

    // Saves readings to the existing collection and AVL history index.
    private void SaveReading(
        TelemetryReading reading,
        bool detectCritical = true)
    {
        try
        {
            var sensor = _sensorService.GetSensorById(reading.SensorId);

            if (sensor is not null &&
                !string.IsNullOrWhiteSpace(sensor.MacAddress))
            {
                _commandService.RegisterDevice(sensor);

                var registeredDevice =
                    _commandService.GetRegisteredDeviceByMacAddress(
                        sensor.MacAddress);

                if (registeredDevice is not null &&
                    string.IsNullOrWhiteSpace(reading.SensorName))
                {
                    reading.SensorName = registeredDevice.Name;
                }
            }

            lock (_queueLock)
            {
                TelemetryData.Readings.Add(reading);
            }

            // Part 3: automatically index every saved reading.
            _historyTree.AddReading(reading);

            // Preserve Part 2 telemetry processing.
            _commandService.StoreTelemetry(reading);

            if (detectCritical)
            {
                DetectCriticalConditions(reading, sensor);
            }
        }
        catch (Exception ex)
        {
            throw new InvalidOperationException(
                "Unable to save and index the telemetry reading.",
                ex);
        }
    }

    private void DetectCriticalConditions(
        TelemetryReading reading,
        Sensor? sensor)
    {
        if (!TryGetCriticalAlert(
            reading,
            sensor,
            out var alert,
            out var commandType,
            out var commandValue))
        {
            return;
        }

        ProcessCriticalAlert(
            reading,
            sensor!,
            alert,
            commandType,
            commandValue);
    }

    private static bool TryGetCriticalAlert(
        TelemetryReading reading,
        Sensor? sensor,
        out string alert,
        out string commandType,
        out string commandValue)
    {
        alert = string.Empty;
        commandType = string.Empty;
        commandValue = string.Empty;

        if (sensor is null ||
            !TryGetNumericValue(reading.Value, out var value))
        {
            return false;
        }

        var sensorType = sensor.Type ?? string.Empty;
        var sensorName = sensor.Name ?? "Unknown sensor";

        if (sensorType.Contains(
            "Power",
            StringComparison.OrdinalIgnoreCase) &&
            value > 5000)
        {
            alert =
                $"Critical power spike detected: {sensorName} " +
                $"reported {value:0.##} W.";

            commandType = "EmergencyStop";
            commandValue = "On";
            return true;
        }

        if ((sensorType.Contains(
                "Moisture",
                StringComparison.OrdinalIgnoreCase) ||
             sensorType.Contains(
                "Soil",
                StringComparison.OrdinalIgnoreCase)) &&
            value < 30)
        {
            alert =
                $"Critical moisture drop detected: {sensorName} " +
                $"reported {value:0.##}%.";

            commandType = "ActivatePump";
            commandValue = "On";
            return true;
        }

        if (sensorType.Contains(
            "Temperature",
            StringComparison.OrdinalIgnoreCase) &&
            value > 35)
        {
            alert =
                $"High temperature detected: {sensorName} " +
                $"reported {value:0.##} degrees.";

            commandType = "EmergencyStop";
            commandValue = "On";
            return true;
        }

        return false;
    }

    private void ProcessCriticalAlert(
        TelemetryReading reading,
        Sensor sensor,
        string alert,
        string commandType,
        string commandValue)
    {
        _commandService.AddActiveError(alert);

        if (string.IsNullOrWhiteSpace(sensor.MacAddress))
            return;

        _commandService.RegisterDevice(sensor);

        var criticalCommand = new DeviceCommand
        {
            SensorId = sensor.Id,
            DeviceName = sensor.Name,
            MacAddress = sensor.MacAddress,
            CommandType = commandType,
            Value = commandValue,
            Message = alert
        };

        _commandService.SubmitCommand(
            criticalCommand,
            isCritical: true);

        _commandService.ProcessNextCommand();
    }

    public object CreateTelemetryPacket(TelemetryReading reading)
    {
        ArgumentNullException.ThrowIfNull(reading);

        var dataType = reading.DataType?.Trim().ToLowerInvariant();

        return dataType switch
        {
            "float" or "single" => CreateTypedPacket(
                reading,
                ConvertTelemetryValue<float>(reading.Value)),

            "double" => CreateTypedPacket(
                reading,
                ConvertTelemetryValue<double>(reading.Value)),

            "int" or "integer" or "int32" => CreateTypedPacket(
                reading,
                ConvertTelemetryValue<int>(reading.Value)),

            "bool" or "boolean" => CreateTypedPacket(
                reading,
                ConvertTelemetryValue<bool>(reading.Value)),

            "string" => CreateTypedPacket(
                reading,
                ConvertTelemetryValue<string>(reading.Value)),

            _ => throw new ArgumentException(
                $"Unsupported telemetry data type: {reading.DataType}")
        };
    }

    private static object CreateTypedPacket<T>(
        TelemetryReading reading,
        T value)
    {
        return new
        {
            reading.SensorId,
            reading.SensorName,
            Value = value,
            reading.DataType,
            reading.Unit,
            reading.Timestamp
        };
    }

    public PowerReading CalculateTotalPower()
    {
        List<TelemetryReading> readings;

        lock (_queueLock)
        {
            readings = TelemetryData.Readings.ToList();
        }

        double totalWatts = 0;

        foreach (var reading in readings)
        {
            var sensor = _sensorService.GetSensorById(reading.SensorId);

            if (sensor is null ||
                !sensor.Type.Contains(
                    "Power",
                    StringComparison.OrdinalIgnoreCase))
            {
                continue;
            }

            if (TryGetNumericValue(reading.Value, out var watts))
            {
                totalWatts += watts;
            }
        }

        return new PowerReading(totalWatts);
    }

    private static T ConvertTelemetryValue<T>(object? value)
    {
        try
        {
            if (value is JsonElement jsonElement)
            {
                var result = jsonElement.Deserialize<T>();

                if (result is null)
                {
                    throw new ArgumentException(
                        "Telemetry value cannot be null.");
                }

                return result;
            }

            if (value is T typedValue)
                return typedValue;

            if (value is null)
            {
                throw new ArgumentException(
                    "Telemetry value cannot be null.");
            }

            return (T)Convert.ChangeType(
                value,
                typeof(T),
                CultureInfo.InvariantCulture);
        }
        catch (Exception ex) when (
            ex is FormatException ||
            ex is InvalidCastException ||
            ex is OverflowException ||
            ex is JsonException)
        {
            throw new ArgumentException(
                $"Cannot convert telemetry value to {typeof(T).Name}.",
                ex);
        }
    }

    private static bool TryGetNumericValue(
        object? value,
        out double numericValue)
    {
        numericValue = 0;

        if (value is null)
            return false;

        if (value is JsonElement jsonElement)
        {
            if (jsonElement.ValueKind == JsonValueKind.Number)
                return jsonElement.TryGetDouble(out numericValue);

            if (jsonElement.ValueKind == JsonValueKind.String)
            {
                return double.TryParse(
                    jsonElement.GetString(),
                    NumberStyles.Float,
                    CultureInfo.InvariantCulture,
                    out numericValue);
            }

            return false;
        }

        return double.TryParse(
            Convert.ToString(value, CultureInfo.InvariantCulture),
            NumberStyles.Float,
            CultureInfo.InvariantCulture,
            out numericValue);
    }
}
