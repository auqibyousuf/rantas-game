using UnityEngine;

// Gentle snow that keeps falling around the camera's view.
public class SnowFall : MonoBehaviour
{
    public int count = 220;
    Transform[] flakes;

    void Start()
    {
        flakes = new Transform[count];
        for (int i = 0; i < count; i++)
        {
            var flake = Flyer.Shape(PrimitiveType.Sphere, Color.white, Vector3.one * Random.Range(0.03f, 0.08f));
            flake.transform.SetParent(transform, true);
            flake.transform.position = Spot(Random.Range(0f, 9f));
            flakes[i] = flake.transform;
        }
    }

    Vector3 Spot(float height)
    {
        Vector3 centre = Camera.main != null ? Camera.main.transform.position + Vector3.ProjectOnPlane(Camera.main.transform.forward, Vector3.up).normalized * 9f
            : Vector3.zero;
        return new Vector3(centre.x + Random.Range(-14f, 14f), height, centre.z + Random.Range(-14f, 14f));
    }

    void Update()
    {
        for (int i = 0; i < flakes.Length; i++)
        {
            flakes[i].position += new Vector3(Mathf.Sin(Time.time + i) * 0.3f, -0.9f, 0f) * Time.deltaTime;
            if (flakes[i].position.y < 0f) flakes[i].position = Spot(9f);
        }
    }
}
