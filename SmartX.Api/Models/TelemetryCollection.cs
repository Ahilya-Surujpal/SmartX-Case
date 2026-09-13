using System.Collections;
using System.Collections.Generic;

namespace SmartX.Api.Models;
// Provides a custom collection for storing and managing telemetry readings.
public class TelemetryCollection<T> : IEnumerable<T>
{
    private readonly List<T> _items = [];

    public int Count => _items.Count;

    public void Add(T item)
    {
        _items.Add(item);
    }

    public void AddRange(IEnumerable<T> items)
    {
        _items.AddRange(items);
    }

    public T this[int index]
    {
        get => _items[index];
        set => _items[index] = value;
    }

    public List<T> ToList()
    {
        return new List<T>(_items);
    }

    public IEnumerator<T> GetEnumerator()
    {
        return _items.GetEnumerator();
    }

    IEnumerator IEnumerable.GetEnumerator()
    {
        return GetEnumerator();
    }
}