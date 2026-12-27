// Η κατάσταση ενός drone (όπως το PlayerState για τον παίκτη).
[System.Serializable]
public class Drone
{
    public const int MaxHP = 6;
    public const int AttackPower = 2;

    public int HP = MaxHP;
    public bool IsAlive => HP > 0;

    public void TakeDamage(int amount) => HP = System.Math.Max(0, HP - amount);
}
