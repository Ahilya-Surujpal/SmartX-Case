
using SmartX.Api.Models;
using SmartX.Api.Services;

namespace SmartX.Api.Data.Part2;

// Coordinates command processing, registered-device lookup,
// telemetry history, active errors, and command undo.
public class CommandProcessingService
{
    private readonly Queue<DeviceCommand> _commandQueue = new();

    private readonly PriorityQueue<DeviceCommand, int> _priorityQueue = new();

    private readonly Stack<DeviceCommand> _commandHistory = new();

    private readonly List<DeviceCommand> _commandAuditTrail = new();

    // Registered devices indexed by MAC address.
    private readonly Dictionary<string, Sensor> _devices =
        new(StringComparer.OrdinalIgnoreCase);

    // Most recently processed command for each device.
    private readonly Dictionary<string, DeviceCommand> _latestCommandsByMac =
        new(StringComparer.OrdinalIgnoreCase);

    // Historical telemetry organised by timestamp.
    private readonly SortedDictionary<DateTime, List<TelemetryReading>>
        _telemetryHistory = new();

    // Stores unique active errors.
    private readonly HashSet<string> _activeErrors =
        new(StringComparer.OrdinalIgnoreCase);

    private readonly object _syncLock = new();

    private int _nextCommandId = 1;

    public CommandProcessingService(SensorService sensorService)
    {
        foreach (var sensor in sensorService.GetAllSensors())
        {
            RegisterDevice(sensor);
        }
    }

    public Sensor RegisterDevice(Sensor sensor)
    {
        ArgumentNullException.ThrowIfNull(sensor);

        if (string.IsNullOrWhiteSpace(sensor.MacAddress))
        {
            throw new ArgumentException(
                "A device must have a MAC address.",
                nameof(sensor));
        }

        lock (_syncLock)
        {
            _devices[sensor.MacAddress.Trim()] = sensor;
            return sensor;
        }
    }

    public void RegisterDevices(IEnumerable<Sensor> sensors)
    {
        ArgumentNullException.ThrowIfNull(sensors);

        foreach (var sensor in sensors)
        {
            RegisterDevice(sensor);
        }
    }

    public Sensor? GetRegisteredDeviceByMacAddress(string macAddress)
    {
        if (string.IsNullOrWhiteSpace(macAddress))
        {
            return null;
        }

        lock (_syncLock)
        {
            _devices.TryGetValue(macAddress.Trim(), out var sensor);
            return sensor;
        }
    }

    public List<Sensor> GetRegisteredDevices()
    {
        lock (_syncLock)
        {
            return _devices.Values
                .OrderBy(sensor => sensor.Id)
                .ToList();
        }
    }

    public int GetRegisteredDeviceCount()
    {
        lock (_syncLock)
        {
            return _devices.Count;
        }
    }

    public DeviceCommand SubmitCommand(
        DeviceCommand command,
        bool isCritical = false)
    {
        ArgumentNullException.ThrowIfNull(command);

        lock (_syncLock)
        {
            command.Id = _nextCommandId++;
            command.CreatedAt = DateTime.UtcNow;
            command.ExecutedAt = null;
            command.Status = "Pending";
            command.Message = isCritical
                ? "Critical command queued with priority."
                : "Command queued for processing.";

            if (isCritical)
            {
                // Lower values are processed first.
                _priorityQueue.Enqueue(command, 0);
            }
            else
            {
                _commandQueue.Enqueue(command);
            }

            return command;
        }
    }

    public DeviceCommand? ProcessNextCommand()
    {
        lock (_syncLock)
        {
            DeviceCommand? command = null;

            // Critical commands bypass the normal FIFO queue.
            if (_priorityQueue.Count > 0)
            {
                command = _priorityQueue.Dequeue();
            }
            else if (_commandQueue.Count > 0)
            {
                command = _commandQueue.Dequeue();
            }

            if (command is null)
            {
                return null;
            }

            command.Status = "Executed";
            command.ExecutedAt = DateTime.UtcNow;
            command.Message = "Command processed successfully.";

            _commandHistory.Push(command);
            _commandAuditTrail.Add(command);

            if (!string.IsNullOrWhiteSpace(command.MacAddress))
            {
                _latestCommandsByMac[command.MacAddress.Trim()] = command;
            }

            return command;
        }
    }

    public List<DeviceCommand> GetPendingCommands()
    {
        lock (_syncLock)
        {
            // Show critical commands first in the pending list.
            var criticalCommands = _priorityQueue
                .UnorderedItems
                .OrderBy(item => item.Priority)
                .ThenBy(item => item.Element.CreatedAt)
                .Select(item => item.Element);

            var normalCommands = _commandQueue
                .AsEnumerable();

            return criticalCommands
                .Concat(normalCommands)
                .ToList();
        }
    }

    public List<DeviceCommand> GetCommandHistory()
    {
        lock (_syncLock)
        {
            return _commandAuditTrail
                .OrderByDescending(command => command.ExecutedAt)
                .ThenByDescending(command => command.Id)
                .ToList();
        }
    }

    public DeviceCommand? UndoLastCommand()
    {
        lock (_syncLock)
        {
            if (_commandHistory.Count == 0)
            {
                return null;
            }

            var command = _commandHistory.Pop();

            command.Status = "Undone";
            command.Message = "Command was undone.";

            // Retain the command in the audit trail.
            // Do not remove its execution record.
            if (!string.IsNullOrWhiteSpace(command.MacAddress))
            {
                var macAddress = command.MacAddress.Trim();

                var previousCommand = _commandHistory
                    .FirstOrDefault(previous =>
                        string.Equals(
                            previous.MacAddress?.Trim(),
                            macAddress,
                            StringComparison.OrdinalIgnoreCase));

                if (previousCommand is not null)
                {
                    _latestCommandsByMac[macAddress] = previousCommand;
                }
                else
                {
                    _latestCommandsByMac.Remove(macAddress);
                }
            }

            return command;
        }
    }

    // Returns the latest non-undone command for a device.
    public DeviceCommand? GetDeviceByMacAddress(string macAddress)
    {
        if (string.IsNullOrWhiteSpace(macAddress))
        {
            return null;
        }

        lock (_syncLock)
        {
            _latestCommandsByMac.TryGetValue(
                macAddress.Trim(),
                out var command);

            return command;
        }
    }

    public void StoreTelemetry(TelemetryReading reading)
    {
        ArgumentNullException.ThrowIfNull(reading);

        lock (_syncLock)
        {
            var timestamp = reading.Timestamp;

            if (!_telemetryHistory.TryGetValue(
                    timestamp,
                    out var readingsAtTimestamp))
            {
                readingsAtTimestamp = new List<TelemetryReading>();
                _telemetryHistory[timestamp] = readingsAtTimestamp;
            }

            readingsAtTimestamp.Add(reading);
        }
    }

    public List<TelemetryReading> GetTelemetryHistory()
    {
        lock (_syncLock)
        {
            return _telemetryHistory
                .SelectMany(entry => entry.Value)
                .ToList();
        }
    }

    public bool AddActiveError(string error)
    {
        if (string.IsNullOrWhiteSpace(error))
        {
            return false;
        }

        lock (_syncLock)
        {
            return _activeErrors.Add(error.Trim());
        }
    }

    public bool ResolveActiveError(string error)
    {
        if (string.IsNullOrWhiteSpace(error))
        {
            return false;
        }

        lock (_syncLock)
        {
            return _activeErrors.Remove(error.Trim());
        }
    }

    public List<string> GetActiveErrors()
    {
        lock (_syncLock)
        {
            return _activeErrors
                .OrderBy(error => error)
                .ToList();
        }
    }

    public int GetPendingCommandCount()
    {
        lock (_syncLock)
        {
            return _commandQueue.Count + _priorityQueue.Count;
        }
    }
}
