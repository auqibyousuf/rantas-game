using UnityEngine;

// A flat ring of light that spreads over the ground, then disappears.
public class Ring : MonoBehaviour
{
    float radius;
    float age;

    public static void Spread(Vector3 position, Color color, float radius)
    {
        var shape = Flyer.Shape(PrimitiveType.Cylinder, color, new Vector3(1f, 0.05f, 1f));
        shape.transform.position = position;
        shape.AddComponent<Ring>().radius = radius;
    }

    void Update()
    {
        age += Time.deltaTime;
        float size = Mathf.Lerp(1f, radius * 2f, age / 0.3f);
        transform.localScale = new Vector3(size, 0.05f, size);
        if (age >= 0.3f) Destroy(gameObject);
    }
}
