public class GoalManager
{
    private List<Goal> goals = new List<Goal>();
    public int _score;

    public GoalManager()
    {
        _score = 0;
    }
    public void Start()
    {
        _score = 0;
    }   
    public void DisplayPlayerInfo()
    {
        Console.WriteLine($"Score: {_score}");
    }
    public void ListGoalsNames()
    {
        foreach (var goal in goals)
        {
            Console.WriteLine(goal.Name);
        }
    }
    public void ListGoalsDetails()
    {
        foreach (var goal in goals)
        {
            Console.WriteLine($"Name: {goal.Name}, Description: {goal.Description}");
        }
    }
    public void CreateGoal(Goal goal)
    {
        goals.Add(goal);
    }
    public void RecordEvent(string eventName)
    {
        Console.WriteLine($"Event recorded: {eventName}");
    }  
    public void SaveGoals()
    {
        foreach (var goal in goals)
        {
            Console.WriteLine($"Saving goal: {goal.Name}");
        }
    }
    public void LoadGoals()
    {
        foreach (var goal in goals)
        {
            Console.WriteLine($"Loading goal: {goal.Name}");
        }
    }
}