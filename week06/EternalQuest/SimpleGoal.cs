public class SimpleGoal : Goal
{
    private bool _isComplete;

    private SimpleGoal(string name, string description, int points)
    {
        Name = name;
        Description = description;
        Points = points;

    }

    public void RecordEvent()
    {
        _isComplete = true;
    }
    public bool IsComplete()
    {
        return _isComplete;
    }
    public string GetStringRepesentation()
    {
        return $"Name: {Name}, Description: {Description}, IsComplete: {_isComplete}";
    }
}