using UnityEngine;

public class CameraFollow2D : MonoBehaviour
{
    public Transform target;
    public float smoothSpeed = 8f;
    public float offsetX = 2.5f;
    public float minX = 0f;
    public float maxX = 45f;

    void LateUpdate()
    {
        if (target == null) return;
        float desiredX = Mathf.Clamp(target.position.x + offsetX, minX, maxX);
        Vector3 pos = transform.position;
        pos.x = Mathf.Lerp(pos.x, desiredX, Mathf.Clamp01(smoothSpeed * Time.deltaTime));
        transform.position = pos;
    }
}
