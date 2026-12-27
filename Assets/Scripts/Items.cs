// Αντικείμενα του παιχνιδιού.

public interface ICollectible
{
    string Name { get; }
    void Collect(Player.PlayerState player);
}

public interface IUsable
{
    // true αν χρησιμοποιήθηκε (άρα καταναλώθηκε).
    bool Use(Player.PlayerState player);
}

// Μόνο συλλέξιμη.
public class AccessCard : ICollectible
{
    public string Name => "Access Card";
    public void Collect(Player.PlayerState p) => p.Inventory.Add(this);
}

// Συλλέξιμο και αναλώσιμο.
public class OxygenTank : ICollectible, IUsable
{
    public const int Amount = 2;
    public string Name => "Φιάλη O2";

    public void Collect(Player.PlayerState p) => p.Inventory.Add(this);

    public bool Use(Player.PlayerState p)
    {
        // Αν το οξυγόνο είναι γεμάτο, η φιάλη δεν χαραμίζεται.
        if (p.Oxygen >= Player.PlayerState.MaxOxygen) return false;

        p.Oxygen = System.Math.Min(Player.PlayerState.MaxOxygen, p.Oxygen + Amount);
        p.Inventory.Remove(this);
        return true;
    }
}
