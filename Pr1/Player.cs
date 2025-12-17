namespace Pr1;

public class Player
{
    public Player(string name, double maxHealth)
    {
        Name = name;
        MaxHealth = maxHealth;
        Health = maxHealth;
    }
    private readonly double _baseDamage = 10.0;
    private double _health;
    public string Name { get; }
    public double MaxHealth { get; }
    public double Health
    {
        get => _health;
        set => _health = Math.Max(0, Math.Min(MaxHealth, value));
    }
    public int CD { get; set; } = 16;
    public int EvadeChance { get; set; } = 30;
    public bool IsDead => Health <= 0;
    public override string ToString()
    {
        return $"{Name} ({Health:F1}/{MaxHealth})";
    }
    public double Attack(double modifier)
    {
        return _baseDamage * modifier;
    }
}