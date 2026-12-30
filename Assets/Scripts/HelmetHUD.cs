using System;
using System.Drawing;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

// HUD πάνω στο κράνος: HP, O2, AP, κάρτα και μηνύματα.
public class HelmetHUD : MonoBehaviour
{

    [SerializeField] Image hpFill, o2Fill , apFill;   

    [SerializeField] GameManager game;
    [SerializeField] Player player;
    //[SerializeField] TMP_Text statsText;
    [SerializeField] TMP_Text hpText;
    [SerializeField] TMP_Text o2Text;
    [SerializeField] TMP_Text apText;


    [Header("Inventory")]
    [SerializeField] GameObject tankIcon;
    [SerializeField] TMP_Text tankCount; 
    [SerializeField] GameObject cardIcon;
    //[SerializeField] TMP_Text cardCount;

    [SerializeField] TMP_Text messageText;
    [SerializeField] int maxMessages = 3;
    private bool firstMessage;
    readonly System.Collections.Generic.List<string> messages = new();

    void OnEnable() => game.MessageRaised += AddMessage;
    void OnDisable() => game.MessageRaised -= AddMessage;

    private void Start()
    {
        AddMessage("<b><color=red>ΣΥΝΑΓΕΡΜΟΣ! Δεχόμαστε επίθεση!</color></b>\n" +
                   "Ο σταθμός έχει παραβιαστεί, υπάρχουν διαρροές οξυγόνου.\n" +
                   "Βρες το <color=#00FFFF>Escape Pod</color> και εγκατάλειψε τον σταθμό!");
        firstMessage=true;
    }


    // Κρατά μόνο τα τελευταία μηνύματα, με το νεότερο πανω.
    void AddMessage(string msg)
    {
        if (firstMessage)
        {
            messages.Clear();
            firstMessage = false;
        }

        //messages.Insert(0, msg);  deprecated: το νεότερο πάνω, τα παλιά κάτω. τωρα βαζω τα μηνηματα turn απο κατω.
        if (msg.StartsWith("Σειρά") && messages.Count > 0)
            messages.Insert(1, msg);   // δεύτερο, κάτω από το νεότερο
        else
            messages.Insert(0, msg);
                   
        if (messages.Count > maxMessages)
            messages.RemoveAt(messages.Count - 1);

        //κωδικας για να εμφανίζονται τα παλια μηνύματα με διαφορετικά χρώματα
        var lines = new System.Collections.Generic.List<string>();

        for (int i = 0; i < messages.Count; i++)
        {
            if (i == 0)
            {
                lines.Add(messages[i]); // νεότερο: κανονικά χρώματα
            }
            else
            {
                // βγάζουμε τα δικά του χρώματα, αλλιώς υπερισχύουν του γκρι
                string plain = System.Text.RegularExpressions.Regex.Replace(messages[i], "</?color[^>]*>", "");
                lines.Add($"<color=#808080>{plain}</color>");
            }
        }


        //messageText.text = string.Join("\n", messages); // με messages, τα παλιά μηνύματα έχουν τα χρώματα τους
        messageText.text = string.Join("\n", lines);
    }

    void Update()
    {
        var s = player.State;
        // string card = s.HasAccessCard ? "ΝΑΙ" : "ΟΧΙ";

        hpFill.fillAmount = (float)s.HP / Player.PlayerState.MaxHP;
        o2Fill.fillAmount = (float)s.Oxygen / Player.PlayerState.MaxOxygen;
        //o2Fill.color = s.Oxygen <= 5 ? new UnityEngine.Color(1f, 0.5f, 0f) : UnityEngine.Color.cyan;

        //statsText.text =
        //    $"HP {s.HP}/{Player.PlayerState.MaxHP}\n" +
        //    $"O2 {s.Oxygen}/{Player.PlayerState.MaxOxygen}\n" +
        //    $"AP {game.ActionPoints}";

        hpText.text= s.HP >= 5 ? $"{s.HP}/{Player.PlayerState.MaxHP}" : $"<color=#B00000>{s.HP}/{Player.PlayerState.MaxHP}</color>";
        o2Text.text= s.Oxygen >= 9 ? $"{s.Oxygen}/{Player.PlayerState.MaxOxygen}" : $"<color=#B00000>{s.Oxygen}/{Player.PlayerState.MaxOxygen}</color>";
        apText.text= game.ActionPoints >= 2 ? $"{game.ActionPoints}/{Player.PlayerState.MaxAP}" : $"<color=#ba7702>{game.ActionPoints}/{Player.PlayerState.MaxAP}</color>";
                                            

        UpdateInventory();
    }

    void UpdateInventory()
    {
        var inventory = player.State.Inventory;
        ShowItem(tankIcon, tankCount, inventory.Count<OxygenTank>());
        ShowItem(cardIcon, null , inventory.Count<AccessCard>());
    }

    // Το κυκλάκι είναι παιδί του εικονιδίου, οπότε κρύβεται μαζί του.
    void ShowItem(GameObject icon, TMP_Text countText, int count)
    {
        icon.SetActive(count > 0);
        if (countText != null) countText.text = count.ToString();
    }
}
