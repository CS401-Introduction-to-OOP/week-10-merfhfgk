using System.Collections;

namespace ConsoleApp1;

public class EventLog : IEnumerable<GameEvent>
{
    private List<GameEvent> _events;

    public EventLog()
    {
        _events = [];
    }
    
    public void AddEvent(GameEvent eventt)
    {
        _events.Add(eventt);
    }

    public IEnumerator<GameEvent> GetEnumerator()
    {
        foreach (var eventt in _events)
        {
            yield return eventt;
        }
    }

    IEnumerator IEnumerable.GetEnumerator()
    {
        return GetEnumerator();
    }

    public IEnumerable<GameEvent> GetSpecific(EventType specific)
    {
        foreach (var eventt in _events)
        {
            if( eventt.Type == specific )
            {
                yield return eventt;
            }
        }
    }

    public IEnumerable<GameEvent> GetLastEventsN(int count)
    {
        int start = Math.Max(0, _events.Count - count);
        for (int i = start; i < _events.Count; i++)
        {
            yield return _events[i];
        }
    }
}