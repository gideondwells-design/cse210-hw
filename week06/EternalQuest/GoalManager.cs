public class GoalManager
{
    private List<Goal> goals = new List<Goal>();
    public int _score;
    private const string SaveFileName = "goals.txt";

    public GoalManager()
    {
        _score = 0;
    }

    public IReadOnlyList<Goal> Goals => goals;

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
        int number = 1;
        foreach (var goal in goals)
        {
            Console.WriteLine($"{number}. {goal.Name}");
            number++;
        }
    }
    public void ListGoalsDetails()
    {
        foreach (var goal in goals)
        {
            string status = goal.IsComplete() ? "[X]" : "[ ]";
            Console.WriteLine($"{status} {goal.GetDetailsString()}");
        }
    }
    public void CreateGoal(Goal goal)
    {
        goals.Add(goal);
    }
    public void RecordEvent(string eventName)
    {
        var goal = goals.FirstOrDefault(item =>
            item.Name.Equals(eventName, StringComparison.OrdinalIgnoreCase));

        if (goal != null)
        {
            RecordEvent(goal);
        }
    }

    public bool RecordEvent(int index)
    {
        if (index < 0 || index >= goals.Count)
        {
            return false;
        }

        RecordEvent(goals[index]);
        return true;
    }

    private void RecordEvent(Goal goal)
    {
        if (goal.IsComplete())
        {
            Console.WriteLine($"{goal.Name} is already complete.");
            return;
        }

        bool wasComplete = goal.IsComplete();
        goal.RecordEvent();

        _score += goal.Points;

        if (!wasComplete && goal is ChecklistGoal checklist && goal.IsComplete())
        {
            _score += checklist.Bonus;
            Console.WriteLine($"Goal complete! You earned {goal.Points} points plus a {checklist.Bonus}-point bonus.");
        }
        else
        {
            Console.WriteLine($"Event recorded: {goal.Name}");
            Console.WriteLine($"You earned {goal.Points} points!");
        }

        Console.WriteLine($"Total score: {_score}");
    }

    public void SaveGoals()
    {
        using StreamWriter writer = new StreamWriter(SaveFileName);
        writer.WriteLine(_score);

        foreach (var goal in goals)
        {
            if (goal is SimpleGoal simple)
            {
                writer.WriteLine($"Simple|{simple.Name}|{simple.Description}|{simple.Points}|{simple.IsComplete()}");
            }
            else if (goal is EternalGoal eternal)
            {
                writer.WriteLine($"Eternal|{eternal.Name}|{eternal.Description}|{eternal.Points}");
            }
            else if (goal is ChecklistGoal checklist)
            {
                writer.WriteLine($"Checklist|{checklist.Name}|{checklist.Description}|{checklist.Points}|{checklist.AmountCompleted}|{checklist.Target}|{checklist.Bonus}");
            }
        }

        Console.WriteLine($"Goals saved to {SaveFileName}");
    }

    public void LoadGoals()
    {
        if (!File.Exists(SaveFileName))
        {
            Console.WriteLine("No saved goals file found.");
            return;
        }

        goals.Clear();
        string[] lines = File.ReadAllLines(SaveFileName);

        if (lines.Length == 0)
        {
            Console.WriteLine("The saved goals file is empty.");
            return;
        }

        if (!int.TryParse(lines[0], out _score))
        {
            _score = 0;
        }

        for (int i = 1; i < lines.Length; i++)
        {
            string[] parts = lines[i].Split('|');

            if (parts.Length >= 4 && parts[0] == "Simple")
            {
                var goal = new SimpleGoal(parts[1], parts[2], int.Parse(parts[3]));
                goal.RestoreCompletion(parts.Length >= 5 && bool.Parse(parts[4]));
                goals.Add(goal);
            }
            else if (parts.Length >= 4 && parts[0] == "Eternal")
            {
                goals.Add(new EternalGoal(parts[1], parts[2], int.Parse(parts[3])));
            }
            else if (parts.Length >= 7 && parts[0] == "Checklist")
            {
                var goal = new ChecklistGoal(
                    parts[1],
                    parts[2],
                    int.Parse(parts[3]),
                    int.Parse(parts[5]),
                    int.Parse(parts[6]));
                goal.RestoreProgress(int.Parse(parts[4]));
                goals.Add(goal);
            }
        }

        Console.WriteLine($"Loaded {goals.Count} goals.");
    }
}