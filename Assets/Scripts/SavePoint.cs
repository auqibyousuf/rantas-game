using UnityEngine;

// Walk up to the lantern to save and heal fully.
public class SavePoint : MonoBehaviour
{
    public Progress progress;
    bool inside;

    void Update()
    {
        Vector3 to = progress.transform.position - transform.position;
        to.y = 0f;
        bool near = to.magnitude < 1.6f;
        if (near && !inside)
        {
            var combat = progress.GetComponent<PlayerCombat>();
            combat.HealFully();
            // Come back just beside the lantern, not inside it.
            progress.Save(new Vector3(transform.position.x, 1.1f, transform.position.z - 1.2f));
            combat.Say("Game saved. Health restored.");
        }
        inside = near;
    }
}
