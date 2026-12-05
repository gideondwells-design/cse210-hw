public class GoalManager
{
    private readonly List<Goal> _goals = new List<Goal>();
    private readonly List<int> _scoreMilestones = new List<int> { 100, 200, 3000 };
    private int _score;
    private const string _saveFileName = "goals.txt";

    public int Score => _score;

    public GoalManager()
    {
        _score = 0;
    }

    public IReadOnlyList<Goal> Goals => _goals;
    public IReadOnlyList<int> ScoreMilestones => _scoreMilestones;

    public bool SetScoreMilestones(IEnumerable<int> milestones)
    {
        var validMilestones = milestones
            .Where(milestone => milestone > 0)
            .Distinct()
            .OrderBy(milestone => milestone)
            .ToList();

        if (validMilestones.Count == 0)
        {
            return false;
        }

        _scoreMilestones.Clear();
        _scoreMilestones.AddRange(validMilestones);
        return true;
    }

    public void DisplayPlayerInfo()
    {
        Console.WriteLine($"Score: {_score}");
    }

    public void ListGoalsNames()
    {
        int number = 1;
        foreach (var goal in _goals)
        {
            Console.WriteLine($"{number}. {goal.Name}");
            number++;
        }
    }

    public void ListGoalsDetails()
    {
        foreach (var goal in _goals)
        {
            string status = goal.IsComplete() ? "[X]" : "[ ]";
            Console.WriteLine($"{status} {goal.GetDetailsString()}");
        }
    }

    public void CreateGoal(Goal goal)
    {
        _goals.Add(goal);
    }

    public void RecordEvent(string eventName)
    {
        var goal = _goals.FirstOrDefault(item =>
            item.Name.Equals(eventName, StringComparison.OrdinalIgnoreCase));

        if (goal != null)
        {
            RecordEvent(goal);
        }
    }

    public bool RecordEvent(int index)
    {
        if (index < 0 || index >= _goals.Count)
        {
            return false;
        }

        RecordEvent(_goals[index]);
        return true;
    }

    private void RecordEvent(Goal goal)
    {
        if (goal.IsComplete())
        {
            Console.WriteLine($"{goal.Name} is already complete.");
            return;
        }

        int previousScore = _score;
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

        AnnounceScoreMilestones(previousScore);
        Console.WriteLine($"Total score: {_score}");
    }

    private void AnnounceScoreMilestones(int previousScore)
    {
        foreach (int milestone in _scoreMilestones)
        {
            if (previousScore < milestone && _score >= milestone)
            {
                Console.WriteLine();
                Console.WriteLine($"Congratulations! You reached {milestone} points!");
            }
        }
    }

    public void SaveGoals()
    {
        using StreamWriter writer = new StreamWriter(_saveFileName);
        writer.WriteLine($"{_score}|{string.Join(",", _scoreMilestones)}");

        foreach (var goal in _goals)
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

        Console.WriteLine($"Goals saved to {_saveFileName}");
    }

    public void LoadGoals()
    {
        if (!File.Exists(_saveFileName))
        {
            Console.WriteLine("No saved goals file found.");
            return;
        }

        _goals.Clear();
        string[] lines = File.ReadAllLines(_saveFileName);

        if (lines.Length == 0)
        {
            Console.WriteLine("The saved goals file is empty.");
            return;
        }

        string[] scoreParts = lines[0].Split('|');

        if (!int.TryParse(scoreParts[0], out _score))
        {
            _score = 0;
        }

        if (scoreParts.Length >= 2)
        {
            var milestones = scoreParts[1]
                .Split(',', StringSplitOptions.RemoveEmptyEntries)
                .Select(value => int.TryParse(value, out int milestone) ? milestone : 0);

            SetScoreMilestones(milestones);
        }

        for (int i = 1; i < lines.Length; i++)
        {
            string[] parts = lines[i].Split('|');

            if (parts.Length >= 5 &&
                parts[0] == "Simple" &&
                int.TryParse(parts[3], out int simplePoints) &&
                bool.TryParse(parts[4], out bool isComplete))
            {
                var goal = new SimpleGoal(parts[1], parts[2], simplePoints);
                goal.RestoreCompletion(isComplete);
                _goals.Add(goal);
            }
            else if (parts.Length >= 4 &&
                     parts[0] == "Eternal" &&
                     int.TryParse(parts[3], out int eternalPoints))
            {
                _goals.Add(new EternalGoal(parts[1], parts[2], eternalPoints));
            }
            else if (parts.Length >= 7 &&
                     parts[0] == "Checklist" &&
                     int.TryParse(parts[3], out int checklistPoints) &&
                     int.TryParse(parts[4], out int amountCompleted) &&
                     int.TryParse(parts[5], out int target) &&
                     int.TryParse(parts[6], out int bonus) &&
                     target > 0)
            {
                var goal = new ChecklistGoal(
                    parts[1],
                    parts[2],
                    checklistPoints,
                    target,
                    bonus);
                goal.RestoreProgress(amountCompleted);
                _goals.Add(goal);
            }
        }

        Console.WriteLine($"Loaded {_goals.Count} goals.");
    }
}