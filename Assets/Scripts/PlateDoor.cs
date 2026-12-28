using UnityEngine;

// Put on the plate. The door rises while the player stands on it,
// and stays open once opened.
public class PlateDoor : MonoBehaviour
{
    public Transform player;
    public Transform door;
    public float openHeight = 4f;
    public float openSpeed = 3f;

    Vector3 openPosition;
    public bool Opened { get; set; }

    void Start() => openPosition = door.position + Vector3.up * openHeight;

    void Update()
    {
        Vector3 d = player.position - transform.position;
        if (Mathf.Abs(d.x) < 1f && Mathf.Abs(d.z) < 1f && d.y < 1.5f) Opened = true;
        if (Opened)
            door.position = Vector3.MoveTowards(door.position, openPosition, openSpeed * Time.deltaTime);
    }
}
