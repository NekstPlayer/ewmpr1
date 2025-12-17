namespace Pr1;

public class Enemy
{
    private readonly double _baseDamage = 10.0;
    private double _health;
    public Enemy(string name, double maxHealth)
    {
        Name = name;
        MaxHealth = maxHealth;
        Health = maxHealth;
    }
    public string Name { get; }
    public double MaxHealth { get; }
    public double Health
    {
        get => _health;
        set => _health = Math.Max(0, value);
    }
    public int Damage { get; }
    public int CD { get; set; } = 10;
    public int EvadeChance { get; set; } = 10;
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