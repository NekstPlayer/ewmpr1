using Pr1;
var entityList = new List<Enemy>();

for (var i = 0; i < 5; i++)
{
    entityList.Add(EnemyFactory.Create(name: "Wolf"));
}
var player = new Player(name: "Hero", maxHealth: 400);
var dice = 0;
var enemyId = 0;
var round = 1;

while (true)
{
    if (player.IsDead)
    {
        Console.WriteLine($"Игра окончена! {player.Name} погиб!");
        break;
    }
    var currentEnemy = entityList.ElementAt(enemyId);
    if (currentEnemy.IsDead)
    {
        Console.WriteLine(($"Враг {currentEnemy.Name} ({enemyId}) побеждён!\n"));
        enemyId++;
        round = 0;
        Console.WriteLine(($"{player.Name} отдыхает между врагами (+20 HP)"));
        player.Health += 20;
        currentEnemy = entityList.ElementAt(enemyId);
    }
    Console.WriteLine("###############################");
    Console.WriteLine($"Раунд: {round} \t {player} vs. {currentEnemy}");
    Console.WriteLine("###############################");
    if (entityList.All(x=> x.IsDead))
    {
        Console.WriteLine($"Игра окончена! {player.Name} победил!");
        break;
    }
    while (enemyId < entityList.Count && entityList[enemyId].IsDead)
    {
        enemyId++;
    }
    if (enemyId >= entityList.Count)
    {
        Console.WriteLine($"Игра окончена! {player.Name} победил!");
        break;
    }
    dice = Random.Shared.Next(0, 20) + Random.Shared.Next(0, 20);
    if (dice > currentEnemy.CD)
    {
        dice = Random.Shared.Next(0, 100);
        if (dice > currentEnemy.EvadeChance)
        {
            double damage = player.Attack(1.5);
            currentEnemy.Health -= player.Attack(1.5);
            Console.Write($"{currentEnemy.Name} получил урон от {player.Name} ({dice}) - урон:({damage:F1})\n");
        }
        else
        {
            double damage = player.Attack(0.2);
            currentEnemy.Health -= player.Attack(0.2);
            Console.Write($"{currentEnemy.Name} увернулся от атаки ({dice}), но получил урон:({damage:F1})\n");
        }
    }
    else
    {
        Console.Write($"{player.Name} неудачная атака {currentEnemy.Name} ({dice})\n");
    }
    dice = Random.Shared.Next(0, 20) + Random.Shared.Next(0, 20);
    if (dice > player.CD)
    {
        dice = Random.Shared.Next(0, 100);
        if (dice > player.EvadeChance)
        {
            double damage = currentEnemy.Attack(1.5);
            player.Health -= currentEnemy.Attack(1.5);
            Console.Write($"{player.Name} получил урон от {currentEnemy.Name} ({dice}) - урон:({damage:F1})\n");
        }
        else
        {
            double damage = currentEnemy.Attack(0.2);
            player.Health -= currentEnemy.Attack(0.2);
            Console.Write($"{player.Name} увернулся от атаки {currentEnemy.Name} ({dice}), но получил урон:({damage:F1})\n");
        }
    }
    else
    {
        Console.Write($"{currentEnemy.Name} неудачно атакует {player.Name} ({dice})\n");
    }
    round++;
    Thread.Sleep(1500);
}

