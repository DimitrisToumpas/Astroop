// Η κατάσταση ενός drone (όπως το PlayerState για τον παίκτη).
[System.Serializable]
public class Drone : Entity
{
    public const int MaxHP = 6;
    public const int AttackPower = 2;

    public Drone() : base(MaxHP, AttackPower) { }

    public int HP => Health.HP;
    public bool IsAlive => Health.IsAlive;
}
