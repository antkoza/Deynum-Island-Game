using UnityEngine;

public class ObjectGrabber : MonoBehaviour
{
    public float grabDistance = 3f;
    Camera cam;

    void Awake()
    {
        cam = Camera.main;
        var tcGo = new GameObject("ThumbnailCamera");
        tcGo.AddComponent<ThumbnailCamera>();
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.E))
        {
            if (Inventory.Instance.HasItemInHand())
                Inventory.Instance.DropHandItem();
            else
                TryGrab();
        }
    }

    void TryGrab()
    {
        if (Physics.Raycast(cam.transform.position, cam.transform.forward, out RaycastHit hit, grabDistance))
        {
            if (hit.collider.CompareTag("Grabbable"))
                Inventory.Instance.GrabToHand(hit.collider.gameObject);
        }
    }
}