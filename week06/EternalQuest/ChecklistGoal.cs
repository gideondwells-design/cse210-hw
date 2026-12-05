public class ChecklistGoal : Goal
{
    private int _amountCompleted;
    private int _target ;
    private int _bonus;

    private ChecklistGoal(string name, string description, int points, int target, int bonus)
    {
        Name = name;
        Description = description;
        Points = points;
        _target = target;
        _bonus = bonus;
        _amountCompleted = 0;
    }

    public void RecordEvent()
    {
        _amountCompleted++;
    }
    public bool IsComplete()
    {
        return _amountCompleted >= _target;
    }
    public string GetStringRepesentation()
    {
        return $"Name: {Name}, Description: {Description}, Points: {Points}, AmountCompleted: {_amountCompleted}, Target: {_target}, Bonus: {_bonus}";
    }
    public string GetStringRepesentation()
    {
        return $"Name: {Name}, Description: {Description}, Points: {Points}, AmountCompleted: {_amountCompleted}, Target: {_target}, Bonus: {_bonus}";
    }
}