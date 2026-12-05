public abstract class Goal
{
    private readonly string _name;
    private readonly string _description;
    private readonly int _points;

    public string Name => _name;
    public string Description => _description;
    public int Points => _points;

    public Goal(string name, string description, int points)
    {
        _name = name;
        _description = description;
        _points = points;
    }

    public abstract void RecordEvent();
    public abstract bool IsComplete();

    public virtual string GetDetailsString()
    {
        return $"{Name} ({Description})";
    }

    public virtual string GetStringRepresentation()
    {
        return $"Name: {Name}, Description: {Description}, Points: {Points}";
    }
}