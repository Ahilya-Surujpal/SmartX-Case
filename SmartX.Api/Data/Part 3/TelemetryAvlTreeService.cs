
using SmartX.Api.Models;

namespace SmartX.Api.Data.Part3;

// Stores historical telemetry readings in a self-balancing AVL tree.
public class TelemetryAvlTreeService
{
    private class AvlNode
    {
        public DateTime Timestamp { get; set; }
        public List<TelemetryReading> Readings { get; set; } = new();
        public int Height { get; set; } = 1;

        public AvlNode? Left { get; set; }
        public AvlNode? Right { get; set; }

        public AvlNode(TelemetryReading reading)
        {
            Timestamp = reading.Timestamp;
            Readings.Add(reading);
        }
    }

    private AvlNode? _root;
    private readonly object _lock = new();

    // Inserts a telemetry reading into the AVL tree.
    public void AddReading(TelemetryReading reading)
    {
        ArgumentNullException.ThrowIfNull(reading);

        try
        {
            lock (_lock)
            {
                _root = Insert(_root, reading);
            }
        }
        catch (Exception ex)
        {
            throw new InvalidOperationException(
                "Unable to insert the telemetry reading into the AVL tree.",
                ex);
        }
    }

    private AvlNode Insert(AvlNode? node, TelemetryReading reading)
    {
        if (node == null)
            return new AvlNode(reading);

        if (reading.Timestamp < node.Timestamp)
        {
            node.Left = Insert(node.Left, reading);
        }
        else if (reading.Timestamp > node.Timestamp)
        {
            node.Right = Insert(node.Right, reading);
        }
        else
        {
            node.Readings.Add(reading);
            return node;
        }

        UpdateHeight(node);

        int balance = GetBalance(node);

        // Left-Left case.
        if (balance > 1 && reading.Timestamp < node.Left!.Timestamp)
            return RotateRight(node);

        // Right-Right case.
        if (balance < -1 && reading.Timestamp > node.Right!.Timestamp)
            return RotateLeft(node);

        // Left-Right case.
        if (balance > 1 && reading.Timestamp > node.Left!.Timestamp)
        {
            node.Left = RotateLeft(node.Left!);
            return RotateRight(node);
        }

        // Right-Left case.
        if (balance < -1 && reading.Timestamp < node.Right!.Timestamp)
        {
            node.Right = RotateRight(node.Right!);
            return RotateLeft(node);
        }

        return node;
    }

    // Retrieves readings within an inclusive timestamp range.
    public List<TelemetryReading> GetReadingsInRange(
        DateTime startTime,
        DateTime endTime,
        int? sensorId = null)
    {
        if (startTime > endTime)
            throw new ArgumentException(
                "Start time cannot be later than end time.");

        try
        {
            lock (_lock)
            {
                var results = new List<TelemetryReading>();

                QueryRange(_root, startTime, endTime, results);

                if (sensorId.HasValue)
                {
                    results = results
                        .Where(reading => reading.SensorId == sensorId.Value)
                        .ToList();
                }

                return results
                    .OrderBy(reading => reading.Timestamp)
                    .ToList();
            }
        }
        catch (Exception ex)
        {
            throw new InvalidOperationException(
                "Unable to retrieve telemetry readings for the requested time range.",
                ex);
        }
    }

    // Searches only the relevant timestamp branches of the tree.
    private void QueryRange(
        AvlNode? node,
        DateTime startTime,
        DateTime endTime,
        List<TelemetryReading> results)
    {
        if (node == null)
            return;

        if (startTime < node.Timestamp)
            QueryRange(node.Left, startTime, endTime, results);

        if (node.Timestamp >= startTime && node.Timestamp <= endTime)
            results.AddRange(node.Readings);

        if (endTime > node.Timestamp)
            QueryRange(node.Right, startTime, endTime, results);
    }

    private int GetHeight(AvlNode? node)
    {
        return node?.Height ?? 0;
    }

    private void UpdateHeight(AvlNode node)
    {
        node.Height = 1 + Math.Max(
            GetHeight(node.Left),
            GetHeight(node.Right));
    }

    private int GetBalance(AvlNode? node)
    {
        return node == null
            ? 0
            : GetHeight(node.Left) - GetHeight(node.Right);
    }

    // Right rotation.
    private AvlNode RotateRight(AvlNode y)
    {
        var x = y.Left!;
        var temporary = x.Right;

        x.Right = y;
        y.Left = temporary;

        UpdateHeight(y);
        UpdateHeight(x);

        return x;
    }

    // Left rotation.
    private AvlNode RotateLeft(AvlNode x)
    {
        var y = x.Right!;
        var temporary = y.Left;

        y.Left = x;
        x.Right = temporary;

        UpdateHeight(x);
        UpdateHeight(y);

        return y;
    }

    // Returns the total number of readings stored in the tree.
    public int GetReadingCount()
    {
        lock (_lock)
        {
            return CountReadings(_root);
        }
    }

    private int CountReadings(AvlNode? node)
    {
        if (node == null)
            return 0;

        return node.Readings.Count
            + CountReadings(node.Left)
            + CountReadings(node.Right);
    }
}
