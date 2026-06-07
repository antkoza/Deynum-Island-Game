using UnityEngine;

public class ObjectGrabber : MonoBehaviour
{
    public float grabDistance = 3f;
    public Transform handPosition;

    bool isGrabbing;
    bool isItemMode;
    GameObject grabbedObject;
    Rigidbody grabbedRb;
    Vector3 originalWorldScale;
    Camera cam;

    void Awake()
    {
        cam = Camera.main;
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.E))
        {
            if (isGrabbing) ReleaseObject();
            else GrabObject();
        }

        if (isGrabbing && Input.GetMouseButtonDown(0))
            ToggleItemMode();

        if (isGrabbing && !isItemMode)
            UpdateObjectPosition();
    }

    void GrabObject()
    {
        if (Physics.Raycast(cam.transform.position, cam.transform.forward, out RaycastHit hit, grabDistance))
        {
            if (hit.collider.TryGetComponent<Rigidbody>(out grabbedRb))
            {
                grabbedObject = hit.collider.gameObject;
                originalWorldScale = grabbedObject.transform.lossyScale;
                grabbedRb.isKinematic = true;
                isGrabbing = true;
                isItemMode = false;
            }
        }
    }

    void ReleaseObject()
    {
        grabbedRb.isKinematic = false;
        grabbedRb.detectCollisions = true;
        grabbedObject.transform.SetParent(null);
        ApplyWorldScale(grabbedObject.transform, originalWorldScale);
        grabbedObject = null;
        grabbedRb = null;
        isGrabbing = false;
        isItemMode = false;
    }

    void ToggleItemMode()
    {
        isItemMode = !isItemMode;

        if (isItemMode)
        {
            grabbedRb.isKinematic = true;
            grabbedRb.detectCollisions = false;
            grabbedObject.transform.SetParent(handPosition);
            grabbedObject.transform.localPosition = Vector3.zero;
            grabbedObject.transform.localRotation = Quaternion.identity;
            ApplyWorldScale(grabbedObject.transform, originalWorldScale / 4f);
        }
        else
        {
            grabbedObject.transform.SetParent(null);
            grabbedObject.transform.position = cam.transform.position + cam.transform.forward * grabDistance;
            ApplyWorldScale(grabbedObject.transform, originalWorldScale);
            grabbedRb.detectCollisions = true;
        }
    }

    void UpdateObjectPosition()
    {
        Vector3 target = cam.transform.position + cam.transform.forward * grabDistance;
        grabbedRb.MovePosition(target);
    }

    void ApplyWorldScale(Transform t, Vector3 worldScale)
    {
        t.localScale = Vector3.one;
        Vector3 parent = t.parent != null ? t.parent.lossyScale : Vector3.one;
        t.localScale = new Vector3(worldScale.x / parent.x, worldScale.y / parent.y, worldScale.z / parent.z);
    }
}