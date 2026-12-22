class Warrior : Character
{
    public Warrior(string name) : base(name) { }
    public void HeavySlash() =>
        Console.WriteLine($"{Name} uses HeavySlash");
}