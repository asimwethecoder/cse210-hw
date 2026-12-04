public class GoalManager
{
    private List<Goal> _goals = new List<Goal>();
    private int _score = 0;

    private static readonly string[] Titles =
    {
        "Humble Beginner", "Faithful Seeker", "Steady Disciple", "Diligent Servant",
        "Valiant Pilgrim", "Covenant Keeper", "Mighty Ninja Unicorn"
    };

    // Level up every 1000 points.
    private int GetLevel()
    {
        return Math.Max(0, _score) / 1000 + 1;
    }

    private string GetTitle()
    {
        return Titles[Math.Min(GetLevel(), Titles.Length) - 1];
    }

    public void Start()
    {
        int choice = 0;
        while (choice != 6)
        {
            DisplayPlayerInfo();
            Console.WriteLine("\nMenu Options:");
            Console.WriteLine("  1. Create New Goal");
            Console.WriteLine("  2. List Goals");
            Console.WriteLine("  3. Save Goals");
            Console.WriteLine("  4. Load Goals");
            Console.WriteLine("  5. Record Event");
            Console.WriteLine("  6. Quit");
            Console.Write("Select a choice from the menu: ");

            if (!int.TryParse(Console.ReadLine(), out choice))
            {
                choice = 0;
            }

            switch (choice)
            {
                case 1: CreateGoal(); break;
                case 2: ListGoals(); break;
                case 3: SaveGoals(); break;
                case 4: LoadGoals(); break;
                case 5: RecordEvent(); break;
                case 6: Console.WriteLine("Farewell, and keep questing!"); break;
                default: Console.WriteLine("Please choose 1-6."); break;
            }
        }
    }

    private void DisplayPlayerInfo()
    {
        int levelBase = (GetLevel() - 1) * 1000;
        int into = Math.Max(0, _score) - levelBase;
        int filled = Math.Min(10, into / 100);
        string bar = new string('#', filled) + new string('-', 10 - filled);
        Console.WriteLine($"\nYou have {_score} points.");
        Console.WriteLine($"Level {GetLevel()} {GetTitle()}  [{bar}] {into}/1000 to next level");
    }

    private void CreateGoal()
    {
        Console.WriteLine("The types of Goals are:");
        Console.WriteLine("  1. Simple Goal");
        Console.WriteLine("  2. Eternal Goal");
        Console.WriteLine("  3. Checklist Goal");
        Console.WriteLine("  4. Negative Goal (bad habit)");
        Console.Write("Which type of goal would you like to create? ");
        if (!int.TryParse(Console.ReadLine(), out int type) || type < 1 || type > 4)
        {
            Console.WriteLine("Invalid goal type.");
            return;
        }

        Console.Write("What is the name of your goal? ");
        string name = Console.ReadLine();
        Console.Write("What is a short description of it? ");
        string description = Console.ReadLine();

        if (type == 4)
        {
            int penalty = ReadInt("How many points should a slip cost? ");
            _goals.Add(new NegativeGoal(name, description, penalty));
            return;
        }

        int points = ReadInt("What is the amount of points associated with this goal? ");
        switch (type)
        {
            case 1:
                _goals.Add(new SimpleGoal(name, description, points));
                break;
            case 2:
                _goals.Add(new EternalGoal(name, description, points));
                break;
            case 3:
                int target = ReadInt("How many times does this goal need to be accomplished for a bonus? ");
                int bonus = ReadInt("What is the bonus for accomplishing it that many times? ");
                _goals.Add(new ChecklistGoal(name, description, points, target, bonus));
                break;
        }
    }

    private void ListGoals()
    {
        if (_goals.Count == 0)
        {
            Console.WriteLine("No goals yet.");
            return;
        }
        Console.WriteLine("The goals are:");
        for (int i = 0; i < _goals.Count; i++)
        {
            Console.WriteLine($"{i + 1}. {_goals[i].GetDetailsString()}");
        }
    }

    private void RecordEvent()
    {
        if (_goals.Count == 0)
        {
            Console.WriteLine("No goals yet.");
            return;
        }
        Console.WriteLine("The goals are:");
        for (int i = 0; i < _goals.Count; i++)
        {
            Console.WriteLine($"{i + 1}. {_goals[i].GetName()}");
        }
        int index = ReadInt("Which goal did you accomplish? ") - 1;
        if (index < 0 || index >= _goals.Count)
        {
            Console.WriteLine("Invalid goal number.");
            return;
        }

        int oldLevel = GetLevel();
        int earned = _goals[index].RecordEvent();
        _score += earned;

        if (earned > 0)
        {
            Console.WriteLine($"Congratulations! You have earned {earned} points!");
        }
        else if (earned < 0)
        {
            Console.WriteLine($"Ouch. You lost {-earned} points. Tomorrow is a new day!");
        }
        else
        {
            Console.WriteLine("That goal is already complete, so no points this time.");
        }
        Console.WriteLine($"You now have {_score} points.");

        if (GetLevel() > oldLevel)
        {
            Console.WriteLine($"*** LEVEL UP! You are now Level {GetLevel()}: {GetTitle()}! ***");
        }
    }

    private void SaveGoals()
    {
        Console.Write("What is the filename for the goal file? ");
        string file = Console.ReadLine();
        try
        {
            using (StreamWriter writer = new StreamWriter(file))
            {
                writer.WriteLine(_score);
                foreach (Goal goal in _goals)
                {
                    writer.WriteLine(goal.GetStringRepresentation());
                }
            }
            Console.WriteLine("Saved.");
        }
        catch (Exception e)
        {
            Console.WriteLine($"Could not save: {e.Message}");
        }
    }

    private void LoadGoals()
    {
        Console.Write("What is the filename for the goal file? ");
        string file = Console.ReadLine();
        if (!File.Exists(file))
        {
            Console.WriteLine("File not found.");
            return;
        }

        try
        {
            string[] lines = File.ReadAllLines(file);
            List<Goal> loaded = new List<Goal>();
            int score = int.Parse(lines[0]);
            for (int i = 1; i < lines.Length; i++)
            {
                if (lines[i].Trim() == "") continue;
                loaded.Add(ParseGoal(lines[i]));
            }
            _score = score;
            _goals = loaded;
            Console.WriteLine("Loaded.");
        }
        catch (Exception)
        {
            Console.WriteLine("That file is not a valid goal file.");
        }
    }

    private Goal ParseGoal(string line)
    {
        string[] parts = line.Split(':', 2);
        string[] f = parts[1].Split('|');
        switch (parts[0])
        {
            case "SimpleGoal":
                return new SimpleGoal(f[0], f[1], int.Parse(f[2]), bool.Parse(f[3]));
            case "EternalGoal":
                return new EternalGoal(f[0], f[1], int.Parse(f[2]));
            case "ChecklistGoal":
                return new ChecklistGoal(f[0], f[1], int.Parse(f[2]), int.Parse(f[4]), int.Parse(f[3]), int.Parse(f[5]));
            case "NegativeGoal":
                return new NegativeGoal(f[0], f[1], int.Parse(f[2]), int.Parse(f[3]));
            default:
                throw new FormatException("Unknown goal type");
        }
    }

    private int ReadInt(string prompt)
    {
        while (true)
        {
            Console.Write(prompt);
            if (int.TryParse(Console.ReadLine(), out int value) && value >= 0)
            {
                return value;
            }
            Console.WriteLine("Please enter a whole number (0 or more).");
        }
    }
}
