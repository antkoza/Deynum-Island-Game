using UnityEngine;

public class ObjectGrabber : MonoBehaviour
{
    public float grabDistance = 3f;

    bool isGrabbing;
    GameObject grabbedObject;
    Rigidbody grabbedRb;
    Camera cam;

    void Awake()
    {
        cam = Camera.main;
    }

    void Update()
    {
        if (Input.GetMouseButtonDown(0))
        {
            if (isGrabbing) ReleaseObject();
            else GrabObject();
        }

        if (isGrabbing) UpdateObjectPosition();
    }

    void GrabObject()
    {
        if (Physics.Raycast(cam.transform.position, cam.transform.forward, out RaycastHit hit, grabDistance))
        {
            if (hit.collider.TryGetComponent<Rigidbody>(out grabbedRb))
            {
                grabbedObject = hit.collider.gameObject;
                grabbedRb.isKinematic = true;
                isGrabbing = true;
            }
        }
    }

    void ReleaseObject()
    {
        grabbedRb.isKinematic = false;
        grabbedObject = null;
        grabbedRb = null;
        isGrabbing = false;
    }

    void UpdateObjectPosition()
    {
        Vector3 target = cam.transform.position + cam.transform.forward * grabDistance;
        grabbedRb.MovePosition(target);
    }
}