using System;
using TMPro;
using UnityEngine;

public enum GameState { Exploring, Event, InCombat, Won, Lost }
public enum CombatOutcome { Victory, Retreat }

// Κανόνες 3.1: AP, κινήσεις, σειρές, μάχη.
public class GameManager : MonoBehaviour
{

    [SerializeField] AudioSource sfx;

    [Header("Sounds")]
    [SerializeField] AudioClip AddSupplySound;
    [SerializeField] AudioClip useItemSound;
    [SerializeField] AudioClip combactSound;
    [SerializeField] AudioClip attackSound;
    [SerializeField] AudioClip droneAttack;
    [SerializeField] AudioClip retreatSound;
    [SerializeField] AudioClip winSound;
    [SerializeField] AudioClip loseSound;

    public const int OxygenLossPerTurn = 1;
    public const int PlayerAttackPower = 3;
    public const int RetreatHPPenalty = 2;

    [SerializeField] GameObject ControlsPanel ;
    [SerializeField] GameObject mainMenu;
    public TMP_Text titleText;   // το Text (TMP)
    public TMP_Text resumeText;  // το Text (TMP)


    [SerializeField] RoomGrid grid;
    [SerializeField] Vector2Int startRoomPos = new Vector2Int(0, 0);   // το P στο χάρτη, hardcoded για απλότητα
    [SerializeField] Player player;

    public int ActionPoints => player.State.AP;
    public int Turn { get; private set; } = 1;
    public GameState State { get; private set; } = GameState.Exploring;
   
    // Για UI / σύστημα μάχης.
    public event Action<string> MessageRaised;
    public event Action StatsChanged;
    public event Action<DroneRoom> CombatStarted;
    public event Action ExitUnlocked;
    public event Action<bool> GameOver;          // true = νίκη

    Vector2Int previousPos;
    DroneRoom currentDrone;

    void Start()
    {
        if (mainMenu != null && mainMenu.activeSelf) mainMenu.SetActive(false);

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
        player.State.AP--;
        previousPos = player.GridPos;
        player.State.GridPos = target;   // ΠΑΝΤΑ, χωρίς τηλεμεταφορά

        // Πρώτα ολοκληρώνεται το συμβάν του νέου δωματίου.
        BaseRoom room = grid.GetRoom(target);
        //Debug.Log($"Entered room {room.Id} at {target}. Room type: {room.GetType().Name}");
        //Debug.Log($"se state game: {State}");

        int tanksBefore = player.State.Inventory.Count<OxygenTank>();

        Say(room.OnEnter(player.State));

        if (player.State.Inventory.Count<OxygenTank>() > tanksBefore)   
        sfx.PlayOneShot(AddSupplySound);

        if (room is ExitRoom && player.State.HasAccessCard)
            ExitUnlocked?.Invoke();


        if (CheckGameOver()) return true;

        if (room is DroneRoom droneRoom && droneRoom.Drone.IsAlive)
        {
           sfx.PlayOneShot(combactSound);
            // Όσο διαρκεί η μάχη, δεν ξεκινά νέα σειρά.
            Say($"Attack or Retreat?");
            currentDrone = droneRoom;
            State = GameState.InCombat;
            StatsChanged?.Invoke();
            CombatStarted?.Invoke(droneRoom);
            return true;
        }

        // Νέα σειρά ΜΟΝΟ όταν τελειώσουν τα AP.
        if (ActionPoints <= 0) StartNextTurn();

        StatsChanged?.Invoke();
        return true;
    }

    // ---------- Μάχη----------

    public void Attack()
    {
        if (State != GameState.InCombat) return;

        sfx.PlayOneShot(attackSound);

        currentDrone.Drone.TakeDamage(PlayerAttackPower);
        if (!currentDrone.Drone.IsAlive)
        {
            Say("Το drone καταστράφηκε.");
            EndCombat(CombatOutcome.Victory);
            return;
        }

        sfx.PlayOneShot(droneAttack);
        player.State.HP -= Drone.AttackPower;
        Say($"Drone: {currentDrone.Drone.HP} HP. Δέχτηκες -{Drone.AttackPower} HP.");
        if (CheckGameOver()) return;
        StatsChanged?.Invoke();
    }

    public void Retreat()
    {
        if (State != GameState.InCombat) return;

        sfx.PlayOneShot(retreatSound);
        MovePlayerTo(previousPos);
        sfx.PlayOneShot(droneAttack);
        player.State.HP -= RetreatHPPenalty;
        Say($"Υποχώρησες. -{RetreatHPPenalty} HP");
        EndCombat(CombatOutcome.Retreat);
    }

    void EndCombat(CombatOutcome outcome)
    {
        currentDrone = null;
        State = GameState.Exploring;

        if (CheckGameOver()) return;
        if (ActionPoints <= 0) StartNextTurn();
        StatsChanged?.Invoke();
    }

    void StartNextTurn()
    {
        Turn++;
        player.State.AP = Player.PlayerState.MaxAP;
        player.State.Oxygen -= OxygenLossPerTurn;
        Say($"Σειρά {Turn}: -{OxygenLossPerTurn} O2");
        CheckGameOver();   // αν χάσει εδώ, το State μένει Lost
    }


    // Το καλεί το trigger της πόρτας όταν ο παίκτης την περάσει.
    public void ReachEscapePod()
    {
        if (State != GameState.Exploring) return;
        if (!player.State.HasAccessCard) return;

        player.State.Won = true;
        sfx.PlayOneShot(winSound);
        Say("Έφτασες στο Escape Pod!");
        CheckGameOver();
    }

    // Η νίκη ελέγχεται πρώτη. Επιστρέφει true αν τελείωσε το παιχνίδι.
    bool CheckGameOver()
    {
        var s = player.State;
        s.HP = Mathf.Max(0, s.HP);
        s.Oxygen = Mathf.Max(0, s.Oxygen);

        if (s.Won) State = GameState.Won;
        else if (s.Lost)
        {
            State = GameState.Lost;

            sfx.PlayOneShot(loseSound);
            if (player.State.Lost)
            {
                mainMenu.SetActive(true);
                titleText.text = "Game Over";
                resumeText.text = "<color=#8B0000><size=150%><cspace=0.05em>YOU DIED</cspace></size></color>";
            }

            if (s.HP <= 0)
            {
                Say("<color=red>Η ζωή σου έφτασε στο 0.</color>");
                Say($"Game Over. Lasted {Turn} turns.");
            }
               
            else if (s.Oxygen <= 0)
            {
                Say("<color=red>Tο οξυγόνο σου τελείωσε.</color>");
                Say($"Game Over. Lasted {Turn} turns.");
            }
              
            //Debug.Log($"Game Over. State: {State}. HP: {s.HP}, O2: {s.Oxygen}");
        }
        else return false;

        StatsChanged?.Invoke();
        GameOver?.Invoke(State == GameState.Won);
        if (player.State.Won)
        {
            mainMenu.SetActive(true);
            titleText.text = "Game Over";
            resumeText.text = $"You Escaped in {Turn} turns!";
        }
        return true;
    }

    void Say(string msg) => MessageRaised?.Invoke(msg);

    public void UseOxygenTank()
    {
        if (State != GameState.Exploring) return;   // όχι σε μάχη ή μετά το τέλος

        var tank = player.State.Inventory.First<OxygenTank>();
        if (tank == null) Say("Δεν έχεις φιάλη O2.");
        else if (tank.Use(player.State))
        {
            sfx.PlayOneShot(useItemSound);
            Say($"Χρησιμοποίησες φιάλη. +{OxygenTank.Amount} O2");
        }
        else Say("Το οξυγόνο είναι ήδη γεμάτο.");
    }


    void MovePlayerTo(Vector2Int pos)
    {
        player.State.GridPos = pos;                  // λογική
        player.PlaceAt(grid.GridToWorld(pos));      // οπτικό
    }

    public void CloseControlPanel()
    {
        ControlsPanel.SetActive(!ControlsPanel.activeSelf);
    }

    public void ToggleMainMenu()
    {
        mainMenu.SetActive(!mainMenu.activeSelf);
        if (mainMenu.activeSelf) ControlsPanel.SetActive(false);
       
        Time.timeScale = mainMenu.activeSelf ? 0f : 1f; // Παύση ή επαναφορά του παιχνιδιού
    }
   
}