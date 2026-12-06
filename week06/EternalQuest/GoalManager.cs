using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

public class GoalManager
{
    private List<Goal> _goals = new List<Goal>();
    private int _score;                       // total XP
    private int _challengesCompleted;
    private HashSet<string> _badges = new HashSet<string>();
    private Dictionary<GoalCategory, int> _eventCounts = new Dictionary<GoalCategory, int>();
    private Random _random = new Random();

    private const int XpPerLevel = 100;

    private static readonly string[] LevelTitles =
    {
        "Seeker", "Learner", "Disciple", "Builder", "Servant", "Guide", "Champion", "Faithful Steward"
    };

    private static readonly List<Badge> AllBadges = new List<Badge>
    {
        new Badge("faith",       "🌱", "Faith Builder",      "Complete a spiritual reflection"),
        new Badge("love",        "❤️", "Love in Action",     "Perform an act of kindness"),
        new Badge("prayer",      "🙏", "Prayer Warrior",     "Record 7 prayer events (a consistent habit)"),
        new Badge("scripture",   "📖", "Scripture Explorer", "Study and reflect on scriptures 5 times"),
        new Badge("service",     "🤝", "Service Champion",   "Take part in 3 service activities"),
        new Badge("perseverance","🌟", "Perseverance Badge", "Finish a checklist goal")
    };

    private static readonly (string Name, int Xp, GoalCategory Category)[] QuickActivities =
    {
        ("Complete a daily reflection",       10, GoalCategory.Faith),
        ("Read and reflect on scripture",     15, GoalCategory.Scripture),
        ("Complete a weekly challenge",       25, GoalCategory.General),
        ("Help someone in need",              30, GoalCategory.Service),
        ("Participate in a group discussion", 10, GoalCategory.General),
        ("Complete a learning module",        50, GoalCategory.General)
    };

    private static readonly List<MysteryChallenge> Challenges = new List<MysteryChallenge>
    {
        new MysteryChallenge("Encourage someone who is struggling.", GoalCategory.Love, 25),
        new MysteryChallenge("Express gratitude to three people.", GoalCategory.Love, 25),
        new MysteryChallenge("Spend 10 minutes reflecting on your personal growth.", GoalCategory.Faith, 20),
        new MysteryChallenge("Find a scripture that inspires you and explain why.", GoalCategory.Scripture, 30),
        new MysteryChallenge("Perform an act of kindness without expecting recognition.", GoalCategory.Love, 30)
    };

    // ---------- Main loop ----------

    public void Start()
    {
        int choice = 0;
        while (choice != 9)
        {
            Console.WriteLine();
            DisplayPlayerInfo();
            Console.WriteLine("\nMenu Options:");
            Console.WriteLine("  1. Create New Goal");
            Console.WriteLine("  2. List Goals");
            Console.WriteLine("  3. Record Goal Event");
            Console.WriteLine("  4. Quick Activity (XP)");
            Console.WriteLine("  5. Mystery Challenge 🔐");
            Console.WriteLine("  6. View Badges 🏆");
            Console.WriteLine("  7. Save Goals");
            Console.WriteLine("  8. Load Goals");
            Console.WriteLine("  9. Quit");
            choice = ReadInt("Select a choice from the menu: ", 1, 9);

            switch (choice)
            {
                case 1: CreateGoal(); break;
                case 2: ListGoalDetails(); break;
                case 3: RecordEvent(); break;
                case 4: DoQuickActivity(); break;
                case 5: DoMysteryChallenge(); break;
                case 6: DisplayBadges(); break;
                case 7: SaveGoals(); break;
                case 8: LoadGoals(); break;
            }
        }
        Console.WriteLine("May you keep growing on your Eternal Quest. Goodbye!");
    }

    // ---------- Player info, levels ----------

    private int GetLevel() => 1 + _score / XpPerLevel;

    private string GetTitle() => LevelTitles[Math.Min(GetLevel() - 1, LevelTitles.Length - 1)];

    public void DisplayPlayerInfo()
    {
        int intoLevel = _score % XpPerLevel;
        int filled = intoLevel / 10;
        string bar = new string('#', filled) + new string('-', 10 - filled);
        Console.WriteLine($"⭐ You have {_score} XP | Level {GetLevel()}: {GetTitle()}");
        Console.WriteLine($"   Next level: [{bar}] {intoLevel}/{XpPerLevel}   |   🏆 Badges: {_badges.Count}/{AllBadges.Count}");
    }

    // ---------- Goals ----------

    public void ListGoalNames()
    {
        Console.WriteLine("The goals are:");
        for (int i = 0; i < _goals.Count; i++)
        {
            Console.WriteLine($"{i + 1}. {_goals[i].ShortName}");
        }
    }

    public void ListGoalDetails()
    {
        if (_goals.Count == 0)
        {
            Console.WriteLine("You have no goals yet.");
            return;
        }
        Console.WriteLine("The goals are:");
        for (int i = 0; i < _goals.Count; i++)
        {
            Console.WriteLine($"{i + 1}. {_goals[i].GetDetailsString()}");
        }
    }

    public void CreateGoal()
    {
        Console.WriteLine("The types of Goals are:");
        Console.WriteLine("  1. Simple Goal");
        Console.WriteLine("  2. Eternal Goal");
        Console.WriteLine("  3. Checklist Goal");
        int type = ReadInt("Which type of goal would you like to create? ", 1, 3);

        string name = ReadText("What is the name of your goal? ");
        string description = ReadText("What is a short description of it? ");
        int points = ReadInt("What is the amount of points associated with this goal? ", 0, 100000);
        GoalCategory category = ReadCategory();

        if (type == 1)
        {
            _goals.Add(new SimpleGoal(name, description, points, category));
        }
        else if (type == 2)
        {
            _goals.Add(new EternalGoal(name, description, points, category));
        }
        else
        {
            int target = ReadInt("How many times does this goal need to be accomplished for a bonus? ", 1, 1000);
            int bonus = ReadInt("What is the bonus for accomplishing it that many times? ", 0, 100000);
            _goals.Add(new ChecklistGoal(name, description, points, category, target, bonus));
        }
        Console.WriteLine("Goal created!");
    }

    public void RecordEvent()
    {
        if (_goals.Count == 0)
        {
            Console.WriteLine("Create a goal first.");
            return;
        }
        ListGoalNames();
        int index = ReadInt("Which goal did you accomplish? ", 1, _goals.Count) - 1;
        Goal goal = _goals[index];

        bool wasComplete = goal.IsComplete();
        int earned = goal.RecordEvent();

        if (earned == 0)
        {
            Console.WriteLine("That goal is already complete. No points earned.");
            return;
        }

        Console.WriteLine($"Congratulations! You have earned {earned} points!");
        bool finishedChecklist = goal is ChecklistGoal && !wasComplete && goal.IsComplete();
        AwardXp(earned, goal.Category, finishedChecklist);
    }

    // ---------- Gamification ----------

    private void AwardXp(int xp, GoalCategory category, bool finishedChecklist = false)
    {
        int levelBefore = GetLevel();
        _score += xp;

        _eventCounts.TryGetValue(category, out int count);
        _eventCounts[category] = count + 1;

        CheckBadges(finishedChecklist);

        if (GetLevel() > levelBefore)
        {
            Console.WriteLine($"🎉 LEVEL UP! You are now Level {GetLevel()}: {GetTitle()}!");
        }
    }

    private int Count(GoalCategory category)
    {
        return _eventCounts.TryGetValue(category, out int c) ? c : 0;
    }

    private void CheckBadges(bool finishedChecklist)
    {
        if (Count(GoalCategory.Faith) >= 1) Unlock("faith");
        if (Count(GoalCategory.Love) >= 1) Unlock("love");
        if (Count(GoalCategory.Prayer) >= 7) Unlock("prayer");
        if (Count(GoalCategory.Scripture) >= 5) Unlock("scripture");
        if (Count(GoalCategory.Service) >= 3) Unlock("service");
        if (finishedChecklist) Unlock("perseverance");
    }

    private void Unlock(string id)
    {
        if (_badges.Add(id))
        {
            Badge badge = AllBadges.First(b => b.Id == id);
            Console.WriteLine($"🏆 New badge unlocked: {badge}!");
        }
    }

    public void DisplayBadges()
    {
        Console.WriteLine("Your badges:");
        foreach (Badge badge in AllBadges)
        {
            string status = _badges.Contains(badge.Id) ? "[X]" : "[ ]";
            Console.WriteLine($"{status} {badge} - {badge.HowToEarn}");
        }
    }

    private void DoQuickActivity()
    {
        Console.WriteLine("Quick activities:");
        for (int i = 0; i < QuickActivities.Length; i++)
        {
            Console.WriteLine($"  {i + 1}. {QuickActivities[i].Name} ({QuickActivities[i].Xp} XP)");
        }
        int index = ReadInt("Which activity did you complete? ", 1, QuickActivities.Length) - 1;
        var activity = QuickActivities[index];
        Console.WriteLine($"You earned {activity.Xp} XP!");
        AwardXp(activity.Xp, activity.Category);
    }

    private void DoMysteryChallenge()
    {
        MysteryChallenge challenge = Challenges[_random.Next(Challenges.Count)];
        Console.WriteLine("\n🔐 MYSTERY CHALLENGE 🔐");
        Console.WriteLine(challenge.Description);
        Console.WriteLine($"Reward: {challenge.Xp} XP");

        string answer = ReadText("Did you complete this challenge? (y/n) ").ToLower();
        if (answer == "y" || answer == "yes")
        {
            _challengesCompleted++;
            Console.WriteLine($"Well done! Mystery challenges completed: {_challengesCompleted}");
            AwardXp(challenge.Xp, challenge.Category);
        }
        else
        {
            Console.WriteLine("No problem. Your challenge will be waiting when you are ready!");
        }
    }

    // ---------- Save / Load ----------
    // File layout:
    //   line 1: score
    //   line 2: mystery challenges completed
    //   line 3: badge ids (comma separated)
    //   line 4: category counts (Faith=2,Love=1)
    //   line 5+: goals (one per line, using GetStringRepresentation)

    public void SaveGoals()
    {
        string filename = ReadText("What is the filename for the goal file? ");
        using (StreamWriter output = new StreamWriter(filename))
        {
            output.WriteLine(_score);
            output.WriteLine(_challengesCompleted);
            output.WriteLine(string.Join(",", _badges));
            output.WriteLine(string.Join(",", _eventCounts.Select(kv => $"{kv.Key}={kv.Value}")));
            foreach (Goal goal in _goals)
            {
                output.WriteLine(goal.GetStringRepresentation());
            }
        }
        Console.WriteLine("Saved!");
    }

    public void LoadGoals()
    {
        string filename = ReadText("What is the filename for the goal file? ");
        if (!File.Exists(filename))
        {
            Console.WriteLine("File not found.");
            return;
        }

        try
        {
            string[] lines = File.ReadAllLines(filename);
            int score = int.Parse(lines[0]);
            int challenges = int.Parse(lines[1]);
            var badges = new HashSet<string>(lines[2].Split(',', StringSplitOptions.RemoveEmptyEntries));

            var counts = new Dictionary<GoalCategory, int>();
            foreach (string pair in lines[3].Split(',', StringSplitOptions.RemoveEmptyEntries))
            {
                string[] kv = pair.Split('=');
                counts[Enum.Parse<GoalCategory>(kv[0])] = int.Parse(kv[1]);
            }

            var goals = new List<Goal>();
            for (int i = 4; i < lines.Length; i++)
            {
                if (lines[i].Trim() != "")
                {
                    goals.Add(CreateGoalFromString(lines[i]));
                }
            }

            // Only replace current data once everything loaded correctly.
            _score = score;
            _challengesCompleted = challenges;
            _badges = badges;
            _eventCounts = counts;
            _goals = goals;
            Console.WriteLine("Loaded!");
        }
        catch (Exception)
        {
            Console.WriteLine("That file could not be read. Is it a valid goal file?");
        }
    }

    // Simple "factory": rebuilds the right Goal subclass from a saved line.
    private Goal CreateGoalFromString(string line)
    {
        string[] split = line.Split(':', 2);
        string type = split[0];
        string[] p = split[1].Split('|');

        string name = p[0];
        string description = p[1];
        int points = int.Parse(p[2]);
        GoalCategory category = Enum.Parse<GoalCategory>(p[3]);

        switch (type)
        {
            case "SimpleGoal":
                return new SimpleGoal(name, description, points, category, bool.Parse(p[4]));
            case "EternalGoal":
                return new EternalGoal(name, description, points, category);
            case "ChecklistGoal":
                return new ChecklistGoal(name, description, points, category,
                    int.Parse(p[5]), int.Parse(p[4]), int.Parse(p[6]));
            default:
                throw new FormatException("Unknown goal type: " + type);
        }
    }

    // ---------- Input helpers ----------

    private string ReadText(string prompt)
    {
        Console.Write(prompt);
        // "|" and ":" are used by the save format, so replace "|" in free text.
        return (Console.ReadLine() ?? "").Replace("|", "/").Trim();
    }

    private int ReadInt(string prompt, int min, int max)
    {
        while (true)
        {
            Console.Write(prompt);
            if (int.TryParse(Console.ReadLine(), out int value) && value >= min && value <= max)
            {
                return value;
            }
            Console.WriteLine($"Please enter a number between {min} and {max}.");
        }
    }

    private GoalCategory ReadCategory()
    {
        Console.WriteLine("Which area does this goal help you grow in?");
        var values = Enum.GetValues<GoalCategory>();
        for (int i = 0; i < values.Length; i++)
        {
            Console.WriteLine($"  {i + 1}. {values[i]}");
        }
        return values[ReadInt("Choose a category: ", 1, values.Length) - 1];
    }
}