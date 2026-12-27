using System.Collections.Generic;
using UnityEngine;

public class RoomGrid : MonoBehaviour
{
    [SerializeField]
    private float playerY = 2.5f;   // για να φαίνεται σωστά ο παίκτης πάνω στο μοντέλο δωματίου 
    Vector3 playerOffset => new (-0.5f, playerY, 0.5f);


    [SerializeField]
    bool buildOnAwake = false;

    [Header("Το μοντέλο δωματίου (FBX ή prefab)")]
    public GameObject roomModel;
    [Header("Walls prefab")]
    public GameObject wallsPrefab;
    [Header("Το μοντέλο Drone")]
    public GameObject dronePrefab;
    [Header("Doors prefab")]
    public GameObject roomDoorsPrefab;

    public float droneHeight = 3f;

    public Vector2 cellSize = new Vector2(10f, 10f);

    [Header("Χάρτης")]
    public bool randomLayout = true;     // false = ο σταθερός χάρτης της εκφώνησης
    public int seed = 0;                 // 0 = διαφορετικός χάρτης κάθε φορά

    // Τα γράμματα που επιλέγονται τυχαία. Όσες περισσότερες φορές γράψεις ένα γράμμα,
    // τόσο πιο συχνά εμφανίζεται. Εδώ τα E είναι τα περισσότερα.
    public string randomPool = "EEEEEELLSDDR";

    // Το μέγεθος του χάρτη είναι πάντα 5x5.
    public const int Rows = 5;
    public const int Columns = 5;

    // P=έναρξη  E=άδειο  L=διαρροή  S=εφόδια  D=drone  R=ανάπαυση  X=έξοδος
    // Πρέπει να έχει ακριβώς 5 γραμμές των 5 γραμμάτων.
    static readonly string[] FixedLayout =
    {
        "PELES",
        "EDEEE",
        "EEERE",
        "SLEDE",
        "EEEEX"
    };

    // Κλειδί = θέση (x = στήλη, y = γραμμή), τιμή = το γράμμα του χάρτη.
    Dictionary<Vector2Int, char> layout;
 

    // Κλειδί = θέση, τιμή = το αντικείμενο Room που υπάρχει εκεί.
    public Dictionary<Vector2Int, BaseRoom> Rooms { get; private set; }



    public bool InBounds(Vector2Int pos) =>
      pos.x >= 0 && pos.x < Columns && pos.y >= 0 && pos.y < Rows;

    // Επιστρέφει το δωμάτιο στη θέση ή null αν δεν υπάρχει.
    public BaseRoom GetRoom(Vector2Int pos) =>
        Rooms.TryGetValue(pos, out BaseRoom room) ? room : null;

    void Awake()
    {
        if (buildOnAwake)
        {
            if (seed != 0) Random.InitState(seed);
            layout = randomLayout ? GenerateRandomLayout() : ParseFixedLayout();
            Build();
        }
       
    }

    // ---------- Χάρτης ----------

    Dictionary<Vector2Int, char> ParseFixedLayout()
    {
        var map = new Dictionary<Vector2Int, char>();
        for (int r = 0; r < Rows; r++)
            for (int c = 0; c < Columns; c++)
                map[new Vector2Int(c, r)] = FixedLayout[r][c];
        return map;
    }

    Dictionary<Vector2Int, char> GenerateRandomLayout()
    {
        var map = new Dictionary<Vector2Int, char>();

        // 1. Κάθε κελί παίρνει ένα τυχαίο γράμμα από το randomPool.
        for (int r = 0; r < Rows; r++)
            for (int c = 0; c < Columns; c++)
                map[new Vector2Int(c, r)] = randomPool[Random.Range(0, randomPool.Length)];

        // 2. Η αρχή και η έξοδος μπαίνουν σε σταθερές γωνίες.
        map[new Vector2Int(0, 0)] = 'P';
        map[new Vector2Int(Columns - 1, Rows - 1)] = 'X';

        // 3. Πρέπει να υπάρχει τουλάχιστον ένα δωμάτιο εφοδίων (για την Access Card).
        if (!map.ContainsValue('S'))
        {
            Vector2Int pos;
            do
            {
                pos = new Vector2Int(Random.Range(0, Columns), Random.Range(0, Rows));
            }
            while (map[pos] == 'P' || map[pos] == 'X');
            map[pos] = 'S';
        }

        return map;
    }

    // ---------- Δημιουργία δωματίων στη σκηνή ----------

    void Build()
    {
        Rooms = new Dictionary<Vector2Int, BaseRoom>();
        var views = new List<(RoomView view,BaseRoom room)>();
        var supplies = new List<SupplyRoom>();

        // Τα for εξασφαλίζουν πάντα την ίδια σειρά, ώστε το seed να δίνει τον ίδιο χάρτη.
        for (int row = 0; row < Rows; row++)
        {
            for (int col = 0; col < Columns; col++)
            {
                var gridPos = new Vector2Int(col, row);
                BaseRoom room = CreateRoom(layout[gridPos], gridPos);
                Rooms[gridPos] = room;
                if (room is SupplyRoom supply) supplies.Add(supply);

                if (room is DroneRoom droneRoom) droneRoom.Drone = new Drone(); 

                // Το ίδιο μοντέλο σε κάθε κελί.
                Vector3 worldPos = new Vector3(col * cellSize.x, 0f, -row * cellSize.y);
                GameObject go = Instantiate(roomModel, worldPos, Quaternion.identity, transform);
                var view = go.AddComponent<RoomView>();
                views.Add((view, room));
            }
        }

        if (wallsPrefab != null)
            Instantiate(wallsPrefab, transform);
        if (roomDoorsPrefab != null)
            Instantiate(roomDoorsPrefab, transform);

        // Η Access Card μπαίνει σε τυχαίο δωμάτιο εφοδίων.
        if (supplies.Count > 0)
            supplies[Random.Range(0, supplies.Count)].HasAccessCard = true;

        // Κάθε view συνδέεται με το αντίστοιχο Room.
        foreach (var (view, room) in views)
        {
            view.Bind(room);
            if (room is DroneRoom d && d.Drone != null && d.Drone.IsAlive && dronePrefab != null)
                view.SpawnDrone(dronePrefab, droneHeight);
        }
           
    }

    BaseRoom CreateRoom(char code, Vector2Int pos)
    {
        switch (code)
        {
            case 'P': return new StartRoom(pos);
            case 'L': return new LeakRoom(pos);
            case 'S': return new SupplyRoom(pos);
            case 'D': return new DroneRoom(pos);
            case 'R': return new RestRoom(pos);
            case 'X': return new ExitRoom(pos);
            default:  return new EmptyRoom(pos);
        }
    }

    // Θέση κελιού στον κόσμο (ίδιος τύπος με το Build).
    public Vector3 GridToWorld(Vector2Int pos) =>
        new(pos.x * cellSize.x + playerOffset.x, 0f + playerOffset.y, -pos.y * cellSize.y + playerOffset.z);
}
