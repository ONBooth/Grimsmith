using UnityEngine;

[RequireComponent(typeof(Collider))]
public class RoomTrigger : MonoBehaviour
{
    [SerializeField] string roomName = "hall";   // must match the room name in ink / the map list

    void Reset()
    {
        GetComponent<Collider>().isTrigger = true;
    }

    void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player")) return;
        if (InkStoryManager.Instance != null)
            InkStoryManager.Instance.EnterRoom(roomName);
    }
}