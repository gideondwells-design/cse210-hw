public class SimpleGoal : Goal
{
    private bool _isComplete;

    public SimpleGoal(string name, string description, int points)
        : base(name, description, points)
    {
    }

    public override void RecordEvent()
    {
        _isComplete = true;
    }
    public override bool IsComplete()
    {
        return _isComplete;
    }
    public void RestoreCompletion(bool isComplete)
    {
        _isComplete = isComplete;
    }
    public override string GetStringRepesentation()
    {
        return $"Name: {Name}, Description: {Description}, IsComplete: {_isComplete}";
    }
}