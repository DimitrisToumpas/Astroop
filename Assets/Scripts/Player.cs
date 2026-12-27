using UnityEngine;

public class Player : MonoBehaviour
{
    public PlayerState State = new PlayerState();
    public Vector2Int GridPos => State.GridPos;

    // Τοποθετεί τον παίκτη σε κελί (και στον κόσμο).
    public void PlaceAt(Vector3 worldPos)
    {
        var cc = GetComponent<CharacterController>();
        if (cc) cc.enabled = false;   // αλλιώς μπορεί να αγνοηθεί η τηλεμεταφορά
        transform.position = worldPos;
        if (cc) cc.enabled = true;
    }

    // Η κατάσταση του παίκτη: HP, οξυγόνο, κάρτα.
    [System.Serializable]
    public class PlayerState
    {
        public const int MaxAP = 2;
        public const int MaxHP = 10;
        public const int MaxOxygen = 18;

        public Vector2Int GridPos;
        public int AP = MaxAP;
        public int HP = MaxHP;
        public int Oxygen = MaxOxygen;
        public bool HasAccessCard;
        public bool Won;

        public bool Lost => HP <= 0 || Oxygen <= 0;
    }
}