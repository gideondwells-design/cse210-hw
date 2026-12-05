public class EternalGoal : Goal
{
    private EternalGoal(string name, string description, int points)
    {
        Name = name;
        Description = description;
        Points = points;
    }
    
    public void RecordEvent()
    {
    }
    public bool IsComplete()
    {
        return false;
    }
    public string GetStringRepesentation()
    {
        return $"Name: {Name}, Description: {Description}, Points: {Points}";
    }
}