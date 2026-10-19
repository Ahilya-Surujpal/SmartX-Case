
using System.Globalization;
using System.Text.Json;
using SmartX.Api.Data;
using SmartX.Api.Models;

namespace SmartX.Api.Data.Part2;

// Analyses telemetry and executed commands to generate
// predictive recommendations for the Smart-X dashboard.
public class PredictiveActionService
{
    private const double LowMoistureThreshold = 30.0;
    private const double HighPowerThreshold = 5000.0;
    private const double HighTemperatureThreshold = 35.0;
    private const double HighHumidityThreshold = 85.0;

    private readonly CommandProcessingService _commandService;

    public PredictiveActionService(CommandProcessingService commandService)
    {
        _commandService = commandService;
    }

    public List<PredictiveAction> GenerateActions()
    {
        // Use the main telemetry store so each reading is analysed once.
        var readings = TelemetryData.Readings
            .OrderByDescending(reading => reading.Timestamp)
            .ToList();

        var actions = new List<PredictiveAction>();

        if (readings.Count == 0)
        {
            return actions;
        }

        var readingsBySensor = readings
            .GroupBy(reading => reading.SensorId)
            .ToDictionary(
                group => group.Key,
                group => group
                    .OrderByDescending(reading => reading.Timestamp)
                    .ToList());

        var commandHistory = _commandService.GetCommandHistory();

        foreach (var sensorReadings in readingsBySensor.Values)
        {
            var latest = sensorReadings[0];

            if (!TryGetNumericValue(latest, out var value))
            {
                continue;
            }

            var dataType = (latest.DataType ?? string.Empty)
                .Trim()
                .ToLowerInvariant();

            var unit = (latest.Unit ?? string.Empty).Trim();
            var sensorName = latest.SensorName ?? string.Empty;

            var isPower = unit.Equals(
                "W",
                StringComparison.OrdinalIgnoreCase);

            var isMoisture = sensorName.Contains(
                "Moisture",
                StringComparison.OrdinalIgnoreCase);

            var isTemperature =
                unit.Equals("°C", StringComparison.OrdinalIgnoreCase) ||
                sensorName.Contains(
                    "Temp",
                    StringComparison.OrdinalIgnoreCase) ||
                sensorName.Contains(
                    "Temperature",
                    StringComparison.OrdinalIgnoreCase);

            var isHumidity = sensorName.Contains(
                "Humidity",
                StringComparison.OrdinalIgnoreCase);

            // Rule 1: high power consumption.
            // Power is a sensor category in some incoming readings,
            // not necessarily a CLR-style numeric data type.
            if (isPower && value > HighPowerThreshold)
            {
                AddAction(
                    actions,
                    latest,
                    "Energy",
                    "High",
                    "High power consumption detected",
                    "Inspect the connected equipment and investigate unusual power usage.",
                    value,
                    unit);
            }

            // Rule 2: low soil moisture.
            if (isMoisture &&
                unit == "%" &&
                value < LowMoistureThreshold)
            {
                AddAction(
                    actions,
                    latest,
                    "Irrigation",
                    "High",
                    "Low soil moisture detected",
                    "Check soil conditions and consider activating irrigation.",
                    value,
                    unit);
            }

            // Rule 3: high temperature.
            if (isTemperature &&
                unit.Equals("°C", StringComparison.OrdinalIgnoreCase) &&
                value > HighTemperatureThreshold)
            {
                AddAction(
                    actions,
                    latest,
                    "Temperature",
                    "High",
                    "High temperature detected",
                    "Inspect the environment and check the cooling or ventilation system.",
                    value,
                    unit);
            }

            // Rule 4: high humidity.
            if (isHumidity &&
                unit == "%" &&
                value > HighHumidityThreshold)
            {
                AddAction(
                    actions,
                    latest,
                    "Humidity",
                    "Medium",
                    "High humidity detected",
                    "Check ventilation and monitor humidity levels.",
                    value,
                    unit);
            }

            // Rule 5: identify worsening trends across recent readings.
            var comparableReadings = sensorReadings
                .Where(reading =>
                    string.Equals(
                        (reading.Unit ?? string.Empty).Trim(),
                        unit,
                        StringComparison.OrdinalIgnoreCase))
                .Take(3)
                .ToList();

            if (comparableReadings.Count >= 3 &&
                TryGetNumericValue(comparableReadings[1], out var previous) &&
                TryGetNumericValue(comparableReadings[2], out var oldest))
            {
                var isWorsening =
                    (isMoisture &&
                     unit == "%" &&
                     value < previous &&
                     previous < oldest &&
                     value < 40.0) ||

                    (isPower &&
                     value > previous &&
                     previous > oldest &&
                     value > 4000.0) ||

                    (isTemperature &&
                     unit.Equals("°C", StringComparison.OrdinalIgnoreCase) &&
                     value > previous &&
                     previous > oldest &&
                     value > 30.0) ||

                    (isHumidity &&
                     unit == "%" &&
                     value > previous &&
                     previous > oldest &&
                     value > 75.0);

                if (isWorsening)
                {
                    var category = isMoisture
                        ? "Irrigation"
                        : isPower
                            ? "Energy"
                            : isTemperature
                                ? "Temperature"
                                : "Humidity";

                    var direction = category == "Irrigation"
                        ? "decreasing"
                        : "increasing";

                    AddAction(
                        actions,
                        latest,
                        category,
                        "High",
                        $"Worsening {category.ToLowerInvariant()} trend detected",
                        $"Recent readings show a consistently {direction} trend. " +
                        "Investigate the device before the condition becomes critical.",
                        value,
                        unit);
                }
            }

            // Rule 6: repeated executed commands can indicate a recurring issue.
            var recentCommands = commandHistory
                .Where(command =>
                    command.SensorId == latest.SensorId &&
                    string.Equals(
                        command.Status,
                        "Executed",
                        StringComparison.OrdinalIgnoreCase))
                .OrderByDescending(command => command.ExecutedAt)
                .Take(5)
                .ToList();

            if (recentCommands.Count >= 3 &&
                recentCommands
                    .Select(command => command.CommandType)
                    .Distinct(StringComparer.OrdinalIgnoreCase)
                    .Count() == 1)
            {
                AddAction(
                    actions,
                    latest,
                    "Device Management",
                    "Medium",
                    "Repeated manual commands detected",
                    "The same command has been executed repeatedly for this device. " +
                    "Review its recent behaviour and investigate any underlying issue.",
                    value,
                    unit);
            }
        }

        // Keep one recommendation per sensor and title.
        return actions
            .GroupBy(action => new
            {
                action.SensorId,
                action.Title
            })
            .Select(group => group.First())
            .OrderByDescending(action =>
                action.Severity.Equals(
                    "High",
                    StringComparison.OrdinalIgnoreCase))
            .ThenByDescending(action => action.ReadingTimestamp)
            .ToList();
    }

    private static void AddAction(
        List<PredictiveAction> actions,
        TelemetryReading reading,
        string category,
        string severity,
        string title,
        string recommendation,
        double observedValue,
        string unit)
    {
        actions.Add(new PredictiveAction
        {
            SensorId = reading.SensorId,
            SensorName = reading.SensorName,
            Category = category,
            Severity = severity,
            Title = title,
            Recommendation = recommendation,
            ObservedValue = observedValue,
            Unit = unit,
            ReadingTimestamp = reading.Timestamp
        });
    }

    private static bool TryGetNumericValue(
        TelemetryReading reading,
        out double value)
    {
        value = 0;

        if (reading.Value is null)
        {
            return false;
        }

        try
        {
            if (reading.Value is JsonElement jsonElement)
            {
                if (jsonElement.ValueKind == JsonValueKind.Number)
                {
                    value = jsonElement.GetDouble();
                    return double.IsFinite(value);
                }

                if (jsonElement.ValueKind == JsonValueKind.String)
                {
                    return double.TryParse(
                        jsonElement.GetString(),
                        NumberStyles.Float,
                        CultureInfo.InvariantCulture,
                        out value) &&
                        double.IsFinite(value);
                }

                return false;
            }

            value = Convert.ToDouble(
                reading.Value,
                CultureInfo.InvariantCulture);

            return double.IsFinite(value);
        }
        catch (FormatException)
        {
            return false;
        }
        catch (InvalidCastException)
        {
            return false;
        }
        catch (OverflowException)
        {
            return false;
        }
        catch (JsonException)
        {
            return false;
        }
    }
}

// Response model used by the API and React Automated Insights panel.
public class PredictiveAction
{
    public int SensorId { get; set; }

    public string SensorName { get; set; } = string.Empty;

    public string Category { get; set; } = string.Empty;

    public string Severity { get; set; } = string.Empty;

    public string Title { get; set; } = string.Empty;

    public string Recommendation { get; set; } = string.Empty;

    public double ObservedValue { get; set; }

    public string Unit { get; set; } = string.Empty;

    public DateTime ReadingTimestamp { get; set; }
}
