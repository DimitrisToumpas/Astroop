using UnityEngine;

// Μπαίνει πάνω στην πόρτα (wood door). Ανεβαίνει όταν ο παίκτης μπει στο Exit Room με την Access Card.
public class ExitDoor : MonoBehaviour
{
    [SerializeField] float openHeight = 4f;   // πόσο ψηλά ανεβαίνει
    [SerializeField] float speed = 2f;        // μονάδες το δευτερόλεπτο

    GameManager game;
    Vector3 targetPos;
    bool opening;

    void Start()
    {
        // Το prefab δεν κρατά αναφορές της σκηνής, οπότε τον βρίσκουμε εδώ.
        game = FindAnyObjectByType<GameManager>();
        if (game != null) game.ExitUnlocked += Open;
        else Debug.LogWarning("ExitDoor: δεν βρέθηκε GameManager στη σκηνή.");
    }

    void OnDestroy()
    {
        if (game != null) game.ExitUnlocked -= Open;
    }

    void Open()
    {
        if (opening) return;
        targetPos = transform.position + Vector3.up * openHeight;
        opening = true;
    }

    void Update()
    {
        if (!opening) return;

        transform.position = Vector3.MoveTowards(transform.position, targetPos, speed * Time.deltaTime);
        if (transform.position == targetPos) opening = false;
    }
}