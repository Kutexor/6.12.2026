Player player1= new Player("Maciek", 100, 25);
Enemy goblin = new Enemy("Goblin", 30, 8);

Console.WriteLine($"{player.Name} spotyka {goblin.Name}.");

goblin.TakeDamage(12);
Console.WriteLine($"{goblin.Name} ma {goblin.Health} HP.");

if (goblin.IsAlive())
{
    player.TakeDamage(goblin.Damage);
    Console.WriteLine($"{player.Name} ma {player.Health} HP.");
}
else
{
    Console.WriteLine("Przeciwnik został pokonany.");
}



List<Enemy> enemies = new List<Enemy>
{
    new Enemy("Goblin", 30, 8),
    new Enemy("Nietoperz", 20, 5),
    new Enemy("Ork", 70, 15)
};

foreach (Enemy enemy in enemies)
{
    Console.WriteLine($"{enemy.Name}: {enemy.Health} HP");
}
public class Player
{
    public string Name { get; set; }
    public int Health { get; set; }
    public int MaxHealth { get; set; }
    public int Gold { get; set; }
    public int Xp { get; set; }
    public int Level { get; set; }
    public int potion { get; set; }
    public int damage { get; set; }

    public Player(string name, int maxHealth, int gold)
    {
        Name = name;
        MaxHealth = maxHealth;
        Health = maxHealth;
        Gold = gold;
        Xp = 0;
        Level = 1;
        potion = 2;
        damage = 20;
    }
    public void GainExp(int expGained)
    {
        Xp += expGained;
        while (Xp >= 100)
        {
            Level++;
            Xp -= 100;
            MaxHealth += 10;
            Health = MaxHealth;
        }
    }

    public void TakeDamage(int damage)
    {
        if (damage < 0)
        {
            damage = 0;e
        }

        Health -= damage;

        if (Health < 0)
        {
            Health = 0;
        }
    }

    public void Heal(int amount)
    {
        if (amount < 0)
        {
            amount = 0;
        }

        Health += amount;

        if (Health > MaxHealth)
        {
            Health = MaxHealth;
        }
    }

    public bool IsAlive()
    {
        return Health > 0;
    }
}
public class Enemy
{
    public string Name { get; set; }
    public int Health { get; set; }
    public int Damage { get; set; }
    public int MaxHealth { get; set; }
    public Enemy(string name, int health, int damage)
    {
        Name = name;
        Health = health;
        Damage = damage;

    }
    public void TakeDamage(int damage)
    {
        if (damage < 0)
        {
            damage = 0;
        }

        Health -= damage;

        if (Health < 0)
        {
            Health = 0;
        }
    }

    public void Heal(int amount)
    {
        if (amount < 0)
        {
            amount = 0;
        }

        Health += amount;

        if (Health > MaxHealth)
        {
            Health = MaxHealth;
        }
    }

    public bool IsAlive()
    {
        return Health > 0;
    }
}


