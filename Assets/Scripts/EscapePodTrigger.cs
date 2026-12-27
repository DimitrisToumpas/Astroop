using UnityEngine;

// Βάλ' το σε άδειο αντικείμενο με Box Collider (Is Trigger) ακριβώς πίσω από την πόρτα.
public class EscapePodTrigger : MonoBehaviour
{
    GameManager game;

    void Start() => game = FindAnyObjectByType<GameManager>();

    void OnTriggerEnter(Collider other)
    {
        Debug.Log($"EscapePodTrigger: {other.name} entered trigger.");
        if (game == null) return;
        if (other.GetComponent<Player>() != null)   // μόνο ο αστροναύτης
            game.ReachEscapePod();
    }
}
