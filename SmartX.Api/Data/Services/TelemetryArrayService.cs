using System.Text.Json;
using SmartX.Api.Data;
using SmartX.Api.Models;

namespace SmartX.Api.Services;
// Handles telemetry array creation and collection optimisation.
public class TelemetryArrayService
{
    public double[,] CreateTelemetryMatrix()
    {
        var matrix = new double[TelemetryData.Readings.Count, 2];

        for (var i = 0; i < TelemetryData.Readings.Count; i++)
        {
            var reading = TelemetryData.Readings[i];

            matrix[i, 0] = reading.SensorId;
            matrix[i, 1] = ConvertTelemetryValueToDouble(reading.Value);
        }

        return matrix;
    }

    public double[][] CreateTelemetryJaggedArray()
    {
        var groupedReadings = TelemetryData.Readings
            .GroupBy(reading => reading.SensorId)
            .ToList();

        var jaggedArray = new double[groupedReadings.Count][];

        for (var i = 0; i < groupedReadings.Count; i++)
        {
            var readings = groupedReadings[i].ToList();

            jaggedArray[i] = new double[readings.Count];

            for (var j = 0; j < readings.Count; j++)
            {
                jaggedArray[i][j] = ConvertTelemetryValueToDouble(
                    readings[j].Value);
            }
        }

        return jaggedArray;
    }

    public double[][] ConvertMatrixToJagged(double[,] matrix)
    {
        var rows = matrix.GetLength(0);
        var columns = matrix.GetLength(1);

        var jaggedArray = new double[rows][];

        for (var i = 0; i < rows; i++)
        {
            jaggedArray[i] = new double[columns];

            for (var j = 0; j < columns; j++)
            {
                jaggedArray[i][j] = matrix[i, j];
            }
        }

        return jaggedArray;
    }

    public TelemetryCollection<TelemetryReading> ConvertRawArrayToCollection(
        TelemetryReading[] rawReadings)
    {
        var optimizedCollection =
            new TelemetryCollection<TelemetryReading>();

        optimizedCollection.AddRange(rawReadings);

        return optimizedCollection;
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