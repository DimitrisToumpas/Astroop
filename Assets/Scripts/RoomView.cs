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
}
