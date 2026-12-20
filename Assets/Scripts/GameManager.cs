using System;
using UnityEngine;
using static UnityEditor.PlayerSettings;

public enum GameState { Exploring, InCombat, Won, Lost }
public enum CombatOutcome { Victory, Retreat }

// Κανόνες 3.1: AP, κινήσεις, σειρές, μάχη.
public class GameManager : MonoBehaviour
{
    public const int ActionPointsPerTurn = 2;
    public const int OxygenLossPerTurn = 1;

    [SerializeField] RoomGrid grid;
    Vector2Int startRoomPos = new Vector2Int(0, 0);   // το P στο χάρτη, hardcoded για απλότητα
    [SerializeField] Player player;

    public int ActionPoints { get; private set; } = ActionPointsPerTurn;
    public int Turn { get; private set; } = 1;
    public GameState State { get; private set; } = GameState.Exploring;

    // Για UI / σύστημα μάχης.
    public event Action<string> MessageRaised;
    public event Action StatsChanged;
    public event Action<DroneRoom> CombatStarted;
    public event Action<bool> GameOver;          // true = νίκη

    Vector2Int previousPos;
    DroneRoom currentDrone;

    void Start()
    {
        MovePlayerTo(startRoomPos);

        StatsChanged?.Invoke();
    }

    // dir: (1,0) δεξιά, (-1,0) αριστερά, (0,1) κάτω (επόμενη γραμμή), (0,-1) πάνω.
    public bool TryMove(Vector2Int dir)
    {
        if (State != GameState.Exploring) return false;
        if (Mathf.Abs(dir.x) + Mathf.Abs(dir.y) != 1) return false;   // μόνο γειτονικό δωμάτιο

        Vector2Int target = player.GridPos + dir;
        if (!grid.InBounds(target))
        {
            Say("Όριο χάρτη. Μένεις στη θέση σου.");   // χωρίς κόστος AP
            return false;
        }

        // Επιτυχημένη μετακίνηση: κοστίζει 1 AP.
        ActionPoints--;
        previousPos = player.GridPos;
        MovePlayerTo(target);

        // Πρώτα ολοκληρώνεται το συμβάν του νέου δωματίου.
        BaseRoom room = grid.GetRoom(target);
       // Say(room.Enter(player.State));

        if (CheckGameOver()) return true;

        //if (room is DroneRoom drone && drone.DroneAlive)
        //{
        //    // Όσο διαρκεί η μάχη, δεν ξεκινά νέα σειρά.
        //    currentDrone = drone;
        //    State = GameState.InCombat;
        //    StatsChanged?.Invoke();
        //    CombatStarted?.Invoke(drone);
        //    return true;
        //}

        if (ActionPoints <= 0) StartNextTurn();
        StatsChanged?.Invoke();
        return true;
    }

    // Το καλεί το σύστημα μάχης όταν τελειώσει. Η ζημιά (HP) εφαρμόζεται από εκεί.
    public void EndCombat(CombatOutcome outcome)
    {
        if (State != GameState.InCombat) return;

        if (outcome == CombatOutcome.Victory)
        {
            //currentDrone.DroneAlive = false;
            Say("Το drone καταστράφηκε.");
        }
        else
        {
            // Υποχώρηση: πίσω στο προηγούμενο δωμάτιο, χωρίς AP και χωρίς νέο συμβάν.
            MovePlayerTo(previousPos);
            Say("Υποχώρησες στο προηγούμενο δωμάτιο.");
        }
        currentDrone = null;
        State = GameState.Exploring;

        if (CheckGameOver()) return;

        // Αν τελείωσαν τα AP (π.χ. η μάχη ήταν στη 2η κίνηση), ξεκινά τώρα η επόμενη σειρά.
        if (ActionPoints <= 0) StartNextTurn();
        StatsChanged?.Invoke();
    }

    void StartNextTurn()
    {
        Turn++;
        ActionPoints = ActionPointsPerTurn;
        player.State.Oxygen -= OxygenLossPerTurn;
        Say($"Σειρά {Turn}: -{OxygenLossPerTurn} O2");
        CheckGameOver();
    }

    // Η νίκη ελέγχεται πρώτη. Επιστρέφει true αν τελείωσε το παιχνίδι.
    bool CheckGameOver()
    {
        var s = player.State;
        s.HP = Mathf.Max(0, s.HP);
        s.Oxygen = Mathf.Max(0, s.Oxygen);

        if (s.Won) State = GameState.Won;
        else if (s.Lost) State = GameState.Lost;
        else return false;

        StatsChanged?.Invoke();
        GameOver?.Invoke(State == GameState.Won);
        return true;
    }

    void Say(string msg) => MessageRaised?.Invoke(msg);


    void MovePlayerTo(Vector2Int pos)
    {
        player.State.GridPos = pos;                  // λογική
        player.PlaceAt(grid.GridToWorld(pos));      // οπτικό
    }
}
