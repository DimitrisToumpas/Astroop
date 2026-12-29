using System.Security.Cryptography;
using UnityEngine;

// Μπαίνει πάνω στο μοντέλο κάθε δωματίου και το συνδέει με το αντικείμενο Room.
public class RoomView : MonoBehaviour
{
    public BaseRoom Room { get; private set; }

    public string roomId;
    public string roomClass;
    public Vector2Int gridPos;

    //[ShowIf("IsSupplyRoom")] θελει πακέτο NaughtyAttributes 
    public bool containsAccessCard;

    GameObject droneObject;
    
    GameManager gameManager;


    public void SpawnDrone(GameObject prefab, float height)
    {
        Vector3 pos = transform.position + Vector3.up * height;
        droneObject = Instantiate(prefab, pos, prefab.transform.rotation);
        droneObject.transform.SetParent(transform, true);   // κρατά το scale του

        gameManager = FindAnyObjectByType<GameManager>();
        if (gameManager != null) gameManager.CombatStarted += OnCombatStarted;
    }

    void OnCombatStarted(DroneRoom room)
    {
        // Το event το ακούνε όλα τα drone rooms, αντιδρά μόνο το σωστό.
        if (room == Room) SetDroneLayer("OuterSpace");
    }

    public void Bind(BaseRoom room)
    {
        Room = room;
        gameObject.name = room.Id;   // π.χ. Leak_2_0 στο Hierarchy

        roomId = room.Id;
        roomClass = room.GetType().Name;
        gridPos = room.GridPos;
        // supply room me access card
        containsAccessCard = room is SupplyRoom supplyRoom && supplyRoom.HasAccessCard;

        //containsAccessCard = ((SupplyRoom)room).HasAccessCard;  auto einai hard cast kai petaei InvalidCastException!

    }

    void SetDroneLayer(string layerName)
    {
        if (droneObject == null) return;

        int layer = LayerMask.NameToLayer(layerName);
        if (layer == -1)
        {
            Debug.LogError($"Δεν υπάρχει layer '{layerName}'.");
            return;
        }

        // Το layer δεν περνάει αυτόματα στα παιδιά, γι' αυτό αλλάζουμε όλα τα κομμάτια.
        foreach (Transform t in droneObject.GetComponentsInChildren<Transform>(true))
            t.gameObject.layer = layer;
    }

    void Update()
    {
        if (droneObject != null && Room is DroneRoom d && !d.Drone.IsAlive)
        {
            Destroy(droneObject);
            droneObject = null;
        }
    }
}
