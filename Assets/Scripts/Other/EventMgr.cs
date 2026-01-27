using System;
using System.Collections.Generic;
using System.Linq;

/// <summary>
///Simple Event System
/// </summary>
public static class EventMgr
{
    private static readonly Dictionary<string, Dictionary<object, Action<object>>> _events
        = new();

    public static void AddEvent(string eventKey, object owner, Action<object> callback)
    {
        if (!_events.TryGetValue(eventKey, out var ownerMap))
        {
            ownerMap = new Dictionary<object, Action<object>>();
            _events[eventKey] = ownerMap;
        }

        if (ownerMap.TryGetValue(owner, out var action))
        {
            var list = action?.GetInvocationList();
            var exists = list != null && Array.Exists(list, d => d.Equals(callback));
            if (!exists)
                ownerMap[owner] += callback;
        }
        else
        {
            ownerMap[owner] = callback;
        }
    }

    public static void Remove(string eventKey, object owner)
    {
        if (!_events.TryGetValue(eventKey, out var ownerMap)) return;
        ownerMap.Remove(owner);
        if (ownerMap.Count == 0)
            _events.Remove(eventKey);
    }

    public static void TriggerEvent(string eventKey, object param = null)
    {
        if (!_events.TryGetValue(eventKey, out var ownerMap))
            return;
        foreach (var action in ownerMap.Values.ToArray())
            action?.Invoke(param);
    }


    public static void RemoveAll(object owner)
    {
        foreach (var ownerMap in _events.Values)
            ownerMap.Remove(owner);
    }
}