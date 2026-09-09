using SmartX.Api.Models;

namespace SmartX.Api.Validators;

public static class TelemetryValidator
{
    public static List<string> Validate(TelemetryReading reading)
    {
        var errors = new List<string>();

        if (reading.SensorId <= 0)
        {
            errors.Add("A valid sensor ID is required.");
        }

        if (string.IsNullOrWhiteSpace(reading.SensorName))
        {
            errors.Add("Sensor name is required.");
        }

        if (reading.Value is null)
        {
            errors.Add("Telemetry value is required.");
        }

        if (string.IsNullOrWhiteSpace(reading.DataType))
        {
            errors.Add("Data type is required.");
        }

        if (string.IsNullOrWhiteSpace(reading.Unit))
        {
            errors.Add("Unit is required.");
        }

        return errors;
    }
}