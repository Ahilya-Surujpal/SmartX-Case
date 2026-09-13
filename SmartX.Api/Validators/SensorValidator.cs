using SmartX.Api.Data;
using SmartX.Api.Models;

namespace SmartX.Api.Validators;
// Validates sensor registration data before it is added to the system.
public static class SensorValidator
{
    public static List<string> Validate(Sensor sensor)
    {
        var errors = new List<string>();

        if (string.IsNullOrWhiteSpace(sensor.Name))
        {
            errors.Add("Sensor name is required.");
        }

        if (string.IsNullOrWhiteSpace(sensor.MacAddress))
        {
            errors.Add("MAC address is required.");
        }

        if (string.IsNullOrWhiteSpace(sensor.Location))
        {
            errors.Add("Sensor location is required.");
        }

        if (string.IsNullOrWhiteSpace(sensor.Type))
        {
            errors.Add("Sensor type is required.");
        }

        if (sensor.Name.Length > 100)
        {
            errors.Add("Sensor name cannot exceed 100 characters.");
        }

        if (sensor.MacAddress.Length > 17)
        {
            errors.Add("MAC address cannot exceed 17 characters.");
        }

        if (sensor.Location.Length > 150)
        {
            errors.Add("Sensor location cannot exceed 150 characters.");
        }

        if (sensor.Type.Length > 50)
        {
            errors.Add("Sensor type cannot exceed 50 characters.");
        }

        var macAddressExists = SensorData.Sensors.Any(existingSensor =>
            existingSensor.MacAddress.Equals(
                sensor.MacAddress,
                StringComparison.OrdinalIgnoreCase));

        if (macAddressExists)
        {
            errors.Add("A sensor with this MAC address already exists.");
        }

        return errors;
    }
}