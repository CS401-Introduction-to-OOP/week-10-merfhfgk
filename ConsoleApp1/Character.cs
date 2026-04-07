namespace ConsoleApp1;

public class Character
{
    public string Name { get; set; }
    public string Role { get; set; }
    public int Level { get; set; }
    public int Health { get; set; }
    public int Gold { get; set; }
    public CharanterState State {get; set;}
    public override string ToString()
    {
        return $"{Role} {Name} has level: {Level}, Health at {Health}, Gold: {Gold}, State: {State}";
    }
    
}

public enum CharanterState
{
    Active,
    Wounded,
    Incapacitated
}

