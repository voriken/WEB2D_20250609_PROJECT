using UnityEngine;
public class CameraFollow : MonoBehaviour
{
    [SerializeField] Transform target; [SerializeField] float smoothSpeed=8f;
    [SerializeField] Vector3 offset=new Vector3(0,0,-10f);
    [SerializeField] bool constrainToMap;
    [SerializeField] Vector2 mapMin;
    [SerializeField] Vector2 mapMax;
    void LateUpdate()
    {
        if (target == null) return;
        var position = Vector3.Lerp(transform.position, target.position + offset, smoothSpeed * Time.deltaTime);
        var cam = GetComponent<Camera>();
        if (constrainToMap && cam != null && cam.orthographic)
        {
            float halfHeight = cam.orthographicSize;
            float halfWidth = halfHeight * cam.aspect;
            position.x = ClampAxis(position.x, mapMin.x, mapMax.x, halfWidth);
            position.y = ClampAxis(position.y, mapMin.y, mapMax.y, halfHeight);
        }
        transform.position = position;
    }
    static float ClampAxis(float value, float min, float max, float extent)
        => max - min <= extent * 2f ? (min + max) * 0.5f : Mathf.Clamp(value, min + extent, max - extent);
    public void SetMapBounds(Vector2 min, Vector2 max)
    {
        mapMin = min;
        mapMax = max;
        constrainToMap = true;
    }
    public void ClearMapBounds() => constrainToMap = false;
    public void SetTarget(Transform t)=>target=t;
}
