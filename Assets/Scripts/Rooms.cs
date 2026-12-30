using Assets.Scripts;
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

public class LeakRoom : BaseRoom, IInteractable
{
    public LeakRoom(Vector2Int pos) : base("Leak", pos) { }
    public override string OnEnter(PlayerState p)
    {
        p.Oxygen -= 2;
        return "Διαρροή!<color=red> -2 O2</color>";
    }
}

public class DroneRoom : BaseRoom , IInteractable
{
    public Drone Drone;   // ορίζεται από το RoomGrid

    public DroneRoom(Vector2Int pos) : base("Drone", pos) { }

    // Η ζημιά γίνεται μόνο μέσα στη μάχη, όχι με την είσοδο.
    public override string OnEnter(PlayerState p) =>
        Drone != null && Drone.IsAlive ? $"Εχθρικό drone! <color=red>({Drone.HP} HP)</color>" : "Το drone είναι ήδη κατεστραμμένο.";
}

public class RestRoom : BaseRoom, IInteractable
{
    bool hasRested;   // για να μην ξεπερνά το HP το μέγιστο
    public RestRoom(Vector2Int pos) : base("Rest", pos) { }
    public override string OnEnter(PlayerState p)
    {
        if (hasRested && p.HP <= 3 ) return "<color=#FFEE6c>No Rest For The Wicked</color>";// edw easterEgg TODO:
        else if(hasRested) return "Δεν μπορείς να ξεκουραστείς άλλο.";
        p.HP = Mathf.Min(PlayerState.MaxHP, p.HP + 3);
        hasRested = true;
        return "Ανάπαυση! <color=green>+3 HP</color>";
    }
}

public class SupplyRoom : BaseRoom, IInteractable
{
    public bool HasAccessCard;   // ορίζεται από το RoomGrid
    bool collected;
    public SupplyRoom(Vector2Int pos) : base("Supply", pos) { }

    public override string OnEnter(PlayerState p)
    {

        if (collected) return "Τα εφόδια έχουν ήδη συλλεχθεί.";
        collected = true;
        new OxygenTank().Collect(p);
        if (!HasAccessCard) return "Πήρες μια <color=green>φιάλη O2</color>.";

        //p.Oxygen = Mathf.Min(PlayerState.MaxOxygen, p.Oxygen + 2);
        if (HasAccessCard)
        {
            p.HasAccessCard = true;
            HasAccessCard = false;
            new AccessCard().Collect(p);
            return "Πήρες μια <color=green>φιάλη O2.</color> και την <color=#61c7bb>Access Card</color>!";
        }
        return "";
    }
}

public class ExitRoom : BaseRoom , IInteractable
{
    public ExitRoom(Vector2Int pos) : base("Exit", pos) { }
    public override string OnEnter(PlayerState p)
    {
        if (p.HasAccessCard)
        {
            //p.Won = true;
            return "<color=green>Η πόρτα άνοιξε</color>, πήγαινε στο Escape Pod!";
        }
        return "<color=orange>Η έξοδος είναι κλειδωμένη.</color> Χρειάζεσαι την <color=#61c7bb>Access Card</color>.";
    }
}
