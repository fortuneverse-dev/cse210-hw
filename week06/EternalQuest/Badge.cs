public class Badge
{
    public string Id { get; }
    public string Emoji { get; }
    public string Name { get; }
    public string HowToEarn { get; }

    public Badge(string id, string emoji, string name, string howToEarn)
    {
        Id = id;
        Emoji = emoji;
        Name = name;
        HowToEarn = howToEarn;
    }

    public override string ToString() => $"{Emoji} {Name}";
}