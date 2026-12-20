using UnityEngine;

public class Player : MonoBehaviour
{
    public PlayerState State = new PlayerState();
    public Vector2Int GridPos { get; private set; }

    // Τοποθετεί τον παίκτη σε κελί (και στον κόσμο).
    public void PlaceAt(Vector3 worldPos)
    {
        transform.position = worldPos;
    }

    // Η κατάσταση του παίκτη: HP, οξυγόνο, κάρτα.
    [System.Serializable]
    public class PlayerState
    {
        public const int MaxHP = 10;
        public const int MaxOxygen = 10;

        public Vector2Int GridPos;
        public int HP = MaxHP;
        public int Oxygen = MaxOxygen;
        public bool HasAccessCard;
        public bool Won;

        public bool Lost => HP <= 0 || Oxygen <= 0;
    }
}