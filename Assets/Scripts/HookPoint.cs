using System.Collections.Generic;
using UnityEngine;

// A copper ring the hero can hook onto with G.
public class HookPoint : MonoBehaviour
{
    public static readonly List<HookPoint> All = new List<HookPoint>();

    void OnEnable() => All.Add(this);
    void OnDisable() => All.Remove(this);

    // The ring nearest to the middle of the view, within reach.
    public static HookPoint Best(Vector3 from, Transform view, float range)
    {
        HookPoint best = null;
        float narrowest = 40f;
        foreach (var point in All)
        {
            float distance = Vector3.Distance(from, point.transform.position);
            if (distance > range || distance < 2f) continue;
            float angle = Vector3.Angle(view.forward, point.transform.position - view.position);
            if (angle < narrowest) { narrowest = angle; best = point; }
        }
        return best;
    }
}
