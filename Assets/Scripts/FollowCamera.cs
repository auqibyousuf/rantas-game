using UnityEngine;

public class FollowCamera : MonoBehaviour
{
    public Transform target;
    public Vector3 offset = new Vector3(0, 7, -9);

    float shake;

    public void Shake(float amount) => shake = Mathf.Max(shake, amount);

    void LateUpdate()
    {
        if (target == null) return;
        transform.position = target.position + offset;
        transform.LookAt(target);
        if (shake > 0f)
        {
            transform.position += Random.insideUnitSphere * shake * 0.4f;
            shake -= Time.deltaTime * 2f;
        }
    }
}
