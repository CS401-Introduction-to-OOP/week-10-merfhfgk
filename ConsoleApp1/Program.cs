namespace ConsoleApp1;

class Program
{
    static void Main(string[] args)
    {
        var party = new Party();
        var eventLog = new EventLog();

        party.AddMember(new Character
            { Name = "Name1", Role = "cool role", Level = 5, Health = 50, Gold = 80, State = CharacterState.Active });
        party.AddMember(new Character
            { Name = "Name2", Role = "very cool role", Level = 11, Health = 70, Gold = 120, State = CharacterState.Wounded });
        party.AddMember(new Character
            { Name = "Name3", Role = "nice role", Level = 2, Health = 100, Gold = 55, State = CharacterState.Incapacitated });
        
        eventLog.AddEvent(new GameEvent{TurnNumber = 1, Type = EventType.Combat, Description = "d", StatChange = 0});
        eventLog.AddEvent(new GameEvent{TurnNumber = 2, Type = EventType.Discovery, Description = "d", StatChange = -15});
        eventLog.AddEvent(new GameEvent{TurnNumber = 3, Type = EventType.Healing, Description = "d", StatChange = 30});

    }
}