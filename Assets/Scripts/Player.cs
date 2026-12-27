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

    // Η οντότητα του παίκτη: Health, Combat (από το Entity) + Movement, Inventory, Oxygen.
    [System.Serializable]
    public class PlayerState : Entity
    {
        public const int MaxAP = 2;
        public const int MaxHP = 10;
        public const int MaxOxygen = 18;
        public const int AttackDamage = 3;

        public MovementComponent Movement = new MovementComponent();
        public InventoryComponent Inventory = new InventoryComponent();
        public OxygenComponent OxygenSupply = new OxygenComponent(MaxOxygen);

        public int AP = MaxAP;
        public bool Won;

        public PlayerState() : base(MaxHP, AttackDamage) { }

        // Συντομεύσεις, ώστε τα άλλα script να δουλεύουν όπως πριν.
        public int HP { get => Health.HP; set => Health.HP = value; }
        public int Oxygen { get => OxygenSupply.Oxygen; set => OxygenSupply.Oxygen = value; }
        public Vector2Int GridPos { get => Movement.GridPos; set => Movement.GridPos = value; }
        public bool HasAccessCard { get => Inventory.HasAccessCard; set => Inventory.HasAccessCard = value; }

        public bool Lost => HP <= 0 || Oxygen <= 0;
    }
}