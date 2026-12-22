class Mage : Character
{
	public Mage(string name) : base(name) { }
	public void CastFireBall() =>
		Console.WriteLine($"{Name} casts Fireball");
	public ovveride void Attack() =>
		Console.WriteLine($"{Name) blasts!");