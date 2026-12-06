// Base class: shared attributes and behaviors for every kind of goal.
public abstract class Goal
{
    private string _shortName;
    private string _description;
    private int _points;
    private GoalCategory _category;

    protected Goal(string name, string description, int points, GoalCategory category)
    {
        _shortName = name;
        _description = description;
        _points = points;
        _category = category;
    }

    public string ShortName => _shortName;
    public GoalCategory Category => _category;
    protected string Description => _description;
    protected int Points => _points;

    // Records an event and returns the points earned (0 if nothing was earned).
    public abstract int RecordEvent();
    public abstract bool IsComplete();
    public abstract string GetStringRepresentation();

    public virtual string GetDetailsString()
    {
        string box = IsComplete() ? "[X]" : "[ ]";
        return $"{box} {_shortName} ({_description})";
    }

    // Shared part of the saved line: name|description|points|category
    protected string BaseData()
    {
        return $"{_shortName}|{_description}|{_points}|{_category}";
    }
}