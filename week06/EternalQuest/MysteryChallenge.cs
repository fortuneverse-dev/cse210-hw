public class MysteryChallenge
{
    public string Description { get; }
    public GoalCategory Category { get; }
    public int Xp { get; }

    public MysteryChallenge(string description, GoalCategory category, int xp)
    {
        Description = description;
        Category = category;
        Xp = xp;
    }
}