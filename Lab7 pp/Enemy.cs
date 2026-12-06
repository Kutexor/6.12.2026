public class Enemy
{
    public string Name { get; }
    public int Health { get; set; }
    public int Damage { get; }

    public Enemy(string name, int health, int damage)
    {
        Name = name;
        Health = health;
        Damage = damage;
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
