using UnityEngine;

public class Zipline : MonoBehaviour
{
    public Transform startPoint;
    public Transform endPoint;
    public float attachRadius = 2f;

    LineRenderer line;

    void Awake()
    {
        line = gameObject.AddComponent<LineRenderer>();
        line.positionCount = 2;
        line.startWidth = 0.5f;
        line.endWidth = 0.5f;
        line.material = new Material(Shader.Find("Sprites/Default"));
        line.startColor = new Color(0.6f, 0.4f, 0.1f);
        line.endColor = new Color(0.6f, 0.4f, 0.1f);
    }

    void Update()
    {
        if (startPoint == null || endPoint == null) return;
        line.SetPosition(0, startPoint.position);
        line.SetPosition(1, endPoint.position);
    }

    void OnDrawGizmos()
    {
        if (startPoint == null || endPoint == null) return;
        Gizmos.color = Color.yellow;
        Gizmos.DrawLine(startPoint.position, endPoint.position);
        Gizmos.DrawWireSphere(startPoint.position, attachRadius);
        Gizmos.DrawWireSphere(endPoint.position, attachRadius);
    }
}