using UnityEngine;

// Entity: κοινή βάση για Player και Drone, με σύνθεση από components.

public interface IDamageable
{
    void TakeDamage(int amount);
}

[System.Serializable]
public abstract class Entity : IDamageable
{
    public HealthComponent Health;
    public CombatComponent Combat;

    protected Entity(int maxHP, int attackPower)
    {
        Health = new HealthComponent(maxHP);
        Combat = new CombatComponent(attackPower);
    }

    public void TakeDamage(int amount) => Health.TakeDamage(amount);
}

// ---------- Components ----------

[System.Serializable]
public class HealthComponent
{
    public int Max;
    public int HP;

    public HealthComponent(int max) { Max = HP = max; }

    public bool IsAlive => HP > 0;
    public void TakeDamage(int amount) => HP = Mathf.Max(0, HP - amount);
    public void Heal(int amount) => HP = Mathf.Min(Max, HP + amount);
}

[System.Serializable]
public class CombatComponent
{
    public int AttackPower;

    public CombatComponent(int attackPower) { AttackPower = attackPower; }

    public void Attack(IDamageable target) => target.TakeDamage(AttackPower);
}

[System.Serializable]
public class MovementComponent
{
    public Vector2Int GridPos;
}


[System.Serializable]
public class OxygenComponent
{
    public int Max;
    public int Oxygen;

    public OxygenComponent(int max) { Max = Oxygen = max; }
}