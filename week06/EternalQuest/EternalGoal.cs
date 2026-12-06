public class EternalGoal : Goal
{
    public EternalGoal(string name, string description, int points, GoalCategory category)
        : base(name, description, points, category)
    {
    }

    public override int RecordEvent() => Points;

    // An eternal goal is never complete.
    public override bool IsComplete() => false;

    public override string GetStringRepresentation()
    {
        return $"EternalGoal:{BaseData()}";
    }
}