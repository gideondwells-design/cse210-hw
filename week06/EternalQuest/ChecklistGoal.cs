public class ChecklistGoal : Goal
{
    private int _amountCompleted;
    private int _target ;
    private int _bonus;

    public int AmountCompleted => _amountCompleted;
    public int Target => _target;
    public int Bonus => _bonus;

    public ChecklistGoal(string name, string description, int points, int target, int bonus)
        : base(name, description, points)
    {
        _target = target;
        _bonus = bonus;
        _amountCompleted = 0;
    }

    public override void RecordEvent()
    {
        _amountCompleted++;
    }
    public override bool IsComplete()
    {
        return _amountCompleted >= _target;
    }
    public void RestoreProgress(int amountCompleted)
    {
        _amountCompleted = Math.Max(0, Math.Min(amountCompleted, _target));
    }
    public override string GetStringRepesentation()
    {
        return $"Name: {Name}, Description: {Description}, Points: {Points}, AmountCompleted: {_amountCompleted}, Target: {_target}, Bonus: {_bonus}";
    }
}