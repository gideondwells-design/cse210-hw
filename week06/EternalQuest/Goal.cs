public class Goal
{
    public string _shortName;
    public string _description;
    public string _points;

    public Goal(string shortName, string description, string points)
    {
        _shortName = shortName;
        _description = description;
        _points = points;
    }

    public void RecordEvent()
    {
    }
    public bool IsComplete()
    {
        return false;
    }
    public string GetDetailsString()
    {
        return $"Name: {_shortName}, Description: {_description}, Points: {_points}";
    }
    public string GetStringRepesentation()
    {
        return $"Name: {_shortName}, Description: {_description}, Points: {_points}";
    }
}