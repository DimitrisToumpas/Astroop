using UnityEngine;

[System.Serializable]
public class Player : MonoBehaviour
{

    public PlayerState State = new PlayerState();
    // Η κατάσταση του παίκτη: HP, οξυγόνο, κάρτα.
    public class PlayerState
    {
        public const int MaxHP = 10;
        public const int MaxOxygen = 10;

        public int HP = MaxHP;
        public int Oxygen = MaxOxygen;
        public bool HasAccessCard;
        public bool Won;

        public bool Lost => HP <= 0 || Oxygen <= 0;
    }

}
