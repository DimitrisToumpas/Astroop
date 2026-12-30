using UnityEngine;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

// Πλήκτρα και προσωρινό HUD για δοκιμές.
// Βελάκια / WASD = κίνηση, F = Attack, R = Retreat.
public class GameControls : MonoBehaviour
{
    [SerializeField] GameManager game;
    [SerializeField] Player player;


    [SerializeField] RoomGrid grid;
    [SerializeField] float speed = 6f;

    [SerializeField] float turnSpeed = 120f;   // μοίρες το δευτερόλεπτο

    void Update()
    {
        var k = Keyboard.current;
        if (k == null) return;

        if (k.fKey.wasPressedThisFrame) game.Attack();
        if (k.rKey.wasPressedThisFrame) game.Retreat();
        if (k.tKey.wasPressedThisFrame) game.UseOxygenTank();
        if (k.hKey.wasPressedThisFrame) game.CloseControlPanel();
        if (k.escapeKey.wasPressedThisFrame) game.ToggleMainMenu();

        if (game.State != GameState.Exploring) return;   // καμία κίνηση σε μάχη ή τέλος

        // Περιστροφή με Q / E
        float turn = 0;
        if (k.qKey.isPressed) turn -= 1;
        if (k.eKey.isPressed) turn += 1;
        player.transform.Rotate(0, turn * turnSpeed * Time.deltaTime, 0, Space.World);

        float x = 0, z = 0;
        if (k.aKey.isPressed || k.leftArrowKey.isPressed) x -= 1;
        if (k.dKey.isPressed || k.rightArrowKey.isPressed) x += 1;
        if (k.sKey.isPressed || k.downArrowKey.isPressed) z -= 1;
        if (k.wKey.isPressed || k.upArrowKey.isPressed) z += 1;

        // Κίνηση σε σχέση με το πού κοιτάζει ο χαρακτήρας
        Vector3 move = player.transform.right * x + player.transform.forward * z;
        move.y = 0;

        Vector3 before = player.transform.position;
        player.GetComponent<CharacterController>().Move(move.normalized * speed * Time.deltaTime);

        // Έλεγχος αν πέρασε σε άλλο δωμάτιο
        Vector3 d = player.transform.position - grid.GridToWorld(player.GridPos);
        float margin = 0.3f;

        Vector2Int dir = Vector2Int.zero;
        if (Mathf.Abs(d.x) > grid.cellSize.x / 2 + margin) dir.x = d.x > 0 ? 1 : -1;
        else if (Mathf.Abs(d.z) > grid.cellSize.y / 2 + margin) dir.y = d.z > 0 ? -1 : 1;

        if (dir == Vector2Int.zero) return;

        if (!grid.InBounds(player.GridPos + dir) || !game.TryMove(dir))
            if (player.State.HasAccessCard) return;
            player.PlaceAt(before);
    }
}