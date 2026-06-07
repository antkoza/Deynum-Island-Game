using UnityEngine;

public class ThumbnailCamera : MonoBehaviour
{
    public static ThumbnailCamera Instance;
    Camera thumbCam;

    void Awake()
    {
        Instance = this;
        thumbCam = gameObject.AddComponent<Camera>();
        thumbCam.clearFlags = CameraClearFlags.SolidColor;
        thumbCam.backgroundColor = new Color(0.15f, 0.15f, 0.15f, 1f);
        thumbCam.fieldOfView = 30f;
        thumbCam.enabled = false;
        transform.position = new Vector3(9999, 9999, 9999);
    }

    public RenderTexture Capture(GameObject obj)
    {
        var rt = new RenderTexture(128, 128, 16);
        thumbCam.targetTexture = rt;
        var clone = Instantiate(obj, transform.position + transform.forward * 2f, Quaternion.Euler(15f, -30f, 0f));
        clone.transform.localScale = obj.transform.lossyScale;
        var bounds = GetBounds(clone);
        float size = bounds.extents.magnitude;
        transform.position = bounds.center - transform.forward * (size * 3f);
        thumbCam.Render();
        DestroyImmediate(clone);
        thumbCam.targetTexture = null;
        return rt;
    }

    Bounds GetBounds(GameObject obj)
    {
        var renderers = obj.GetComponentsInChildren<Renderer>();
        if (renderers.Length == 0) return new Bounds(obj.transform.position, Vector3.one);
        var b = renderers[0].bounds;
        foreach (var r in renderers) b.Encapsulate(r.bounds);
        return b;
    }
}