public class Player
{
    public string Name { get; }
    public int Health { get; set; }
    public int MaxHealth { get; }
    public int Gold { get; set; }
    public int Xp { get; set; }
    public int Level { get; set; }
    public int potion { get; set; }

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
        if (Health < 0)
        {
            Health = 0;
        }

        if (damage < 0)
        {
            damage = 0;
        }
        Health -= damage;
    }

    public void Heal(int amount)
    {
        if (amount < 0)
        {
            amount = 0;
        }

        if (Health > MaxHealth)
        {
            Health = MaxHealth;
        }

        Health += amount;
    }

    public bool IsAlive()
    {
        return Health > 0;
    }
}
