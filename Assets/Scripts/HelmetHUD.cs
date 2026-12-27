using System.Drawing;
using TMPro;
using UnityEngine;

// HUD πάνω στο κράνος: HP, O2, AP, κάρτα και μηνύματα.
public class HelmetHUD : MonoBehaviour
{
    [SerializeField] GameManager game;
    [SerializeField] Player player;
    [SerializeField] TMP_Text statsText;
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
                   "Βρες το<color=#00FFFF>Escape Pod</color> και εγκατάλειψε τον σταθμό!");
        firstMessage=true;
    }


    // Κρατά μόνο τα τελευταία μηνύματα, με το νεότερο πανω.
    void AddMessage(string msg)
    {
        if (firstMessage)
        {
            messages.Clear();
            firstMessage=false;
        }
        messages.Insert(0, msg);                     
        if (messages.Count > maxMessages)
            messages.RemoveAt(messages.Count - 1); 
        messageText.text = string.Join("\n", messages);
    }

    void Update()
    {
        var s = player.State;
        // string card = s.HasAccessCard ? "ΝΑΙ" : "ΟΧΙ";
        statsText.text =
            $"HP {s.HP}/{Player.PlayerState.MaxHP}\n" +
            $"O2 {s.Oxygen}/{Player.PlayerState.MaxOxygen}\n" +
            $"AP {game.ActionPoints}";
    }
}
