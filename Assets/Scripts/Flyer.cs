using UnityEngine;

// A visual effect that flies forward, then disappears.
public class Flyer : MonoBehaviour
{
    float speed;
    float life;

    public static GameObject Shape(PrimitiveType type, Color color, Vector3 size)
    {
        var effect = GameObject.CreatePrimitive(type);
        var solid = effect.GetComponent<Collider>();
        solid.enabled = false;
        Destroy(solid);
        effect.GetComponent<Renderer>().material.color = color;
        effect.transform.localScale = size;
        return effect;
    }

    public static void Launch(Vector3 from, Vector3 forward, Color color, Vector3 size, float speed, float range)
    {
        var effect = Shape(PrimitiveType.Cube, color, size);
        effect.transform.position = from;
        effect.transform.forward = forward;
        var flyer = effect.AddComponent<Flyer>();
        flyer.speed = speed;
        flyer.life = range / speed;
    }

    void Update()
    {
        transform.position += transform.forward * speed * Time.deltaTime;
        life -= Time.deltaTime;
        if (life <= 0f) Destroy(gameObject);
    }
}
