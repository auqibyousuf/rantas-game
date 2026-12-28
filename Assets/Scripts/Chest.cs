using UnityEngine;

// A walnut chest with Paunse, claimed once by walking up to it.
public class Chest : MonoBehaviour
{
    public Progress progress;
    public int paunse = 30;

    void Update()
    {
        if (Vector3.Distance(progress.transform.position, transform.position) > 1.8f) return;
        if (progress.Claim(name, paunse))
            progress.GetComponent<PlayerCombat>().Say("Found " + paunse + " Paunse.");
        foreach (var part in GetComponentsInChildren<Renderer>()) part.enabled = false;
        enabled = false;
    }
}
