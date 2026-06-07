using UnityEngine;

public class ZiplineRider : MonoBehaviour
{
    public float gravity = 9.9f;
    public float detachBoostMultiplier = 1f;

    bool riding;
    Zipline current;
    float t;
    float speed;
    int direction;
    CharController charController;
    Camera cam;

    void Awake()
    {
        charController = GetComponent<CharController>();
        cam = Camera.main;
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.E))
        {
            if (riding) Detach();
            else TryAttach();
        }

        if (riding) Ride();
    }

    void TryAttach()
    {
        foreach (var z in FindObjectsByType<Zipline>(FindObjectsSortMode.None))
        {
            float dStart = Vector3.Distance(transform.position, z.startPoint.position);
            float dEnd   = Vector3.Distance(transform.position, z.endPoint.position);

            if (dStart <= z.attachRadius) { Attach(z, 0f,  1); return; }
            if (dEnd   <= z.attachRadius) { Attach(z, 1f, -1); return; }
        }
    }

    void Attach(Zipline z, float startT, int dir)
    {
        current   = z;
        t         = startT;
        direction = dir;
        speed     = 0f;
        riding    = true;
        charController.enabled = false;
    }

    void Detach()
    {
        riding = false;
        current = null;
        charController.enabled = true;
    }

    void Ride()
    {
        // slope-based acceleration
        Vector3 lineDir = (current.endPoint.position - current.startPoint.position).normalized;
        float slope = -lineDir.y * direction;
        speed += slope * gravity * Time.deltaTime;
        speed = Mathf.Max(speed, 0.5f);

        float lineLength = Vector3.Distance(current.startPoint.position, current.endPoint.position);
        t += direction * (speed / lineLength) * Time.deltaTime;
        t = Mathf.Clamp01(t);

        transform.position = Vector3.Lerp(current.startPoint.position, current.endPoint.position, t);

        // camera still works — only disable charcontroller movement, not look
        charController.pitch = charController.pitch; // keep pitch alive

        if (t <= 0f || t >= 1f) Detach();
    }
}