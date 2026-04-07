namespace ConsoleApp1;

public class GameEvent
{
    public int TurnNumber { get; set; }
    public string Description { get; set; }
    public EventType Type { get; set; }
    public int StatChange { get; set; }

    public override string ToString()
    {
        return $"Turn {TurnNumber} ({Type}): {Description} (Chande: {StatChange})";
    }
}

public enum EventType
{
    Combat,
    Discovery,
    Healing,
    Trap
}