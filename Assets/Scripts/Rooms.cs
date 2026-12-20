using UnityEngine;
using static Player;

// Βασική κλάση: κάθε δωμάτιο έχει ID, θέση στο πλέγμα και συμπεριφορά.
public abstract class BaseRoom
{
    public string Id { get; }
    public Vector2Int GridPos { get; }   // x = στήλη, y = γραμμή

    protected BaseRoom(string type, Vector2Int gridPos)
    {
        GridPos = gridPos;
        Id = $"{type}_{gridPos.x}_{gridPos.y}";
    }

    // Καλείται όταν ο παίκτης μπαίνει στο δωμάτιο. Επιστρέφει μήνυμα για το UI.
    public abstract string OnEnter(PlayerState player);
}

public class StartRoom : BaseRoom
{
    public StartRoom(Vector2Int pos) : base("Start", pos) { }
    public override string OnEnter(PlayerState p) => "Αρχική θέση.";
}

public class EmptyRoom : BaseRoom
{
    public EmptyRoom(Vector2Int pos) : base("Empty", pos) { }
    public override string OnEnter(PlayerState p) => "Άδειο δωμάτιο.";
}

public class LeakRoom : BaseRoom
{
    public LeakRoom(Vector2Int pos) : base("Leak", pos) { }
    public override string OnEnter(PlayerState p)
    {
        p.Oxygen -= 2;
        return "Διαρροή! -2 O2";
    }
}

public class DroneRoom : BaseRoom
{
    public DroneRoom(Vector2Int pos) : base("Drone", pos) { }
    public override string OnEnter(PlayerState p)
    {
        p.HP -= 2;
        return "Drone! -2 HP";
    }
}

public class RestRoom : BaseRoom
{
    public RestRoom(Vector2Int pos) : base("Rest", pos) { }
    public override string OnEnter(PlayerState p)
    {
        p.HP = Mathf.Min(PlayerState.MaxHP, p.HP + 3);
        return "Ανάπαυση! +3 HP";
    }
}

public class SupplyRoom : BaseRoom
{
    public bool HasAccessCard;   // ορίζεται από το RoomGrid

    public SupplyRoom(Vector2Int pos) : base("Supply", pos) { }

    public override string OnEnter(PlayerState p)
    {
        p.Oxygen = Mathf.Min(PlayerState.MaxOxygen, p.Oxygen + 2);
        if (HasAccessCard)
        {
            HasAccessCard = false;
            p.HasAccessCard = true;
            return "Εφόδια! +2 O2. Βρήκες την Access Card!";
        }
        return "Εφόδια! +2 O2";
    }
}

public class ExitRoom : BaseRoom
{
    public ExitRoom(Vector2Int pos) : base("Exit", pos) { }
    public override string OnEnter(PlayerState p)
    {
        if (p.HasAccessCard)
        {
            p.Won = true;
            return "Έφτασες στο Escape Pod. Νίκη!";
        }
        return "Η έξοδος είναι κλειδωμένη. Χρειάζεσαι την Access Card.";
    }
}
