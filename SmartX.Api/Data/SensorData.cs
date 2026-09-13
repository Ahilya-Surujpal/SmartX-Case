using SmartX.Api.Models;

namespace SmartX.Api.Data;

public static class SensorData
{// Provides the sample sensor records used by the Smart-X application.
    public static List<Sensor> Sensors { get; } =
    [
        new Sensor
        {
            Id = 1,
            Name = "Hydroponic-Temp-A01",
            MacAddress = "AA:BB:CC:11:22:01",
            Location = "Hydroponic Farm - Zone A",
            Type = "Temperature",
            Status = "Online",
            LastSeen = DateTime.UtcNow,
            Description = "Monitors temperature levels in the hydroponic growing environment."
        },

        new Sensor
        {
            Id = 2,
            Name = "Hydroponic-Moisture-A01",
            MacAddress = "AA:BB:CC:11:22:02",
            Location = "Hydroponic Farm - Zone A",
            Type = "Soil Moisture",
            Status = "Online",
            LastSeen = DateTime.UtcNow,
            Description = "Monitors moisture levels within the growing system."
        },

        new Sensor
        {
            Id = 3,
            Name = "Facility-Power-B02",
            MacAddress = "AA:BB:CC:22:33:01",
            Location = "Facility - Zone B",
            Type = "Power",
            Status = "Warning",
            LastSeen = DateTime.UtcNow.AddMinutes(-3),
            Description = "Monitors electrical power consumption within the facility."
        },

        new Sensor
        {
            Id = 4,
            Name = "Greenhouse-Humidity-C01",
            MacAddress = "AA:BB:CC:33:44:01",
            Location = "Greenhouse - Zone C",
            Type = "Humidity",
            Status = "Online",
            LastSeen = DateTime.UtcNow,
            Description = "Monitors humidity levels inside the greenhouse."
        },

        new Sensor
        {
            Id = 5,
            Name = "Irrigation-Valve-A04",
            MacAddress = "AA:BB:CC:11:22:04",
            Location = "Hydroponic Farm - Zone A",
            Type = "Valve State",
            Status = "Offline",
            LastSeen = DateTime.UtcNow.AddMinutes(-10),
            Description = "Monitors the operational state of the irrigation valve."
        }
    ];
}