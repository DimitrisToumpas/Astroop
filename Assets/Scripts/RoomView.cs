using UnityEngine;

// Μπαίνει πάνω στο μοντέλο κάθε δωματίου και το συνδέει με το αντικείμενο Room.
public class RoomView : MonoBehaviour
{
    public Room Room { get; private set; }

    public string roomId;
    public string roomClass;
    public Vector2Int gridPos;



    public void Bind(Room room)
    {
        Room = room;
        gameObject.name = room.Id;   // π.χ. Leak_2_0 στο Hierarchy

        roomId = room.Id;
        roomClass = room.GetType().Name;
        gridPos = room.GridPos;
    }
}
