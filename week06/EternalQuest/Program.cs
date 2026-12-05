using System;

class Program
{
    static void Main(string[] args)
    {
        GoalManager manager = new GoalManager();

        while (true)
        {
            Console.WriteLine($"You have earned {manager._score} points.");
            Console.WriteLine();
            Console.WriteLine("Menu Options:");
            Console.WriteLine("  1. Create Goal");
            Console.WriteLine("  2. List Goals");
            Console.WriteLine("  3. Display Player Info");
            Console.WriteLine("  4. Record Event");
            Console.WriteLine("  5. Save Goals");
            Console.WriteLine("  6. Load Goals");
            Console.WriteLine("  7. Quit");
            Console.Write("Select a choice from the menu: ");

            string choice = Console.ReadLine();
            Console.WriteLine();

            switch (choice)
            {
                case "1":
                    CreateGoal(manager);
                    break;
                case "2":
                    manager.ListGoalsNames();
                    Console.WriteLine();
                    manager.ListGoalsDetails();
                    break;
                case "3":
                    manager.DisplayPlayerInfo();
                    break;
                case "4":
                    RecordGoalEvent(manager);
                    break;
                case "5":
                    manager.SaveGoals();
                    break;
                case "6":
                    manager.LoadGoals();
                    break;
                case "7":
                    return;
                default:
                    Console.WriteLine("Please enter a number from 1 to 7.");
                    break;
            }
        }
    }

    static void CreateGoal(GoalManager manager)
    {
        Console.WriteLine("The types of goals are:");
        Console.WriteLine("  1. Simple Goal");
        Console.WriteLine("  2. Eternal Goal");
        Console.WriteLine("  3. Checklist Goal");
        Console.Write("Which type of goal would you like to create? ");

        string goalType = Console.ReadLine();
        Console.Write("What is the name of your goal? ");
        string name = Console.ReadLine() ?? "";
        Console.Write("What is a short description of it? ");
        string description = Console.ReadLine() ?? "";
        int points = ReadPositiveInt("What is the amount of points associated with this goal? ");

        switch (goalType)
        {
            case "1":
                manager.CreateGoal(new SimpleGoal(name, description, points));
                break;
            case "2":
                manager.CreateGoal(new EternalGoal(name, description, points));
                break;
            case "3":
                int target = ReadPositiveInt("How many times does this goal need to be accomplished for a bonus? ");
                int bonus = ReadPositiveInt("What is the bonus for accomplishing it that many times? ");
                manager.CreateGoal(new ChecklistGoal(name, description, points, target, bonus));
                break;
            default:
                Console.WriteLine("Invalid goal type.");
                break;
        }
    }

    static void RecordGoalEvent(GoalManager manager)
    {
        if (manager.Goals.Count == 0)
        {
            Console.WriteLine("There are no goals to record.");
            return;
        }

        Console.WriteLine("The goals are:");
        manager.ListGoalsNames();
        int goalNumber = ReadPositiveInt("Which goal did you accomplish? ");

        if (!manager.RecordEvent(goalNumber - 1))
        {
            Console.WriteLine("That goal number is not valid.");
        }
    }

    static int ReadPositiveInt(string prompt)
    {
        while (true)
        {
            Console.Write(prompt);
            string input = Console.ReadLine();

            if (int.TryParse(input, out int value) && value >= 0)
            {
                return value;
            }

            Console.WriteLine("Please enter a valid whole number.");
        }
    }
}