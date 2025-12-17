namespace Pr1;

static class EnemyFactory
{
    public static Enemy Create(string name)
    {
        return new Enemy(name, maxHealth: Random.Shared.Next(120, 225));
    }
}