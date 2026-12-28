using UnityEngine;

// Kangris scattered on the ground, spilling flame. Raiders standing in them lose mask strength.
public class GroundFire : MonoBehaviour
{
    float radius;
    float age;
    float nextBurn;

    public static void Light(Vector3 position, float radius)
    {
        var fire = new GameObject("GroundFire").AddComponent<GroundFire>();
        fire.transform.position = position;
        fire.radius = radius;
        for (int i = 0; i < 5; i++)
        {
            float a = i * Mathf.PI * 2f / 5f;
            KashmirFx.Kangri(fire.transform, new Vector3(Mathf.Cos(a), 0f, Mathf.Sin(a)) * radius * 0.7f);
        }
        for (int i = 0; i < 14; i++)
        {
            var flame = Flyer.Shape(PrimitiveType.Cube, new Color(1f, Random.Range(0.25f, 0.7f), 0.05f), Vector3.one * 0.3f);
            flame.transform.SetParent(fire.transform, false);
            Vector2 spot = Random.insideUnitCircle * radius;
            flame.transform.localPosition = new Vector3(spot.x, 0.2f, spot.y);
        }
    }

    void Update()
    {
        age += Time.deltaTime;
        foreach (Transform flame in transform)
            if (flame.name != "Kangri")
            flame.localScale = new Vector3(0.3f, 0.3f + 0.5f * Mathf.PerlinNoise(age * 8f, flame.position.x), 0.3f);

        if (age >= nextBurn)
        {
            nextBurn = age + 1f;
            foreach (var enemy in Frostbound.All.ToArray())
            {
                Vector3 to = enemy.transform.position - transform.position;
                to.y = 0f;
                if (to.magnitude <= radius) enemy.Burn(1);
            }
        }
        if (age >= 4f) Destroy(gameObject);
    }
}
