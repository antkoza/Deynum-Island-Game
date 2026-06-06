using UnityEngine;

public class CameraMode : MonoBehaviour
{
    public Transform cam;
    public Vector3 firstPersonOffset = new Vector3(0, 0.7f, 0.1f);
    public Vector3 thirdPersonOffset = new Vector3(0, 2f, -4f);
    public float smoothSpeed = 10f;

    bool isFirstPerson = true;

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.R))
            isFirstPerson = !isFirstPerson;

        Vector3 target = transform.TransformPoint(isFirstPerson ? firstPersonOffset : thirdPersonOffset);
        cam.position = Vector3.Lerp(cam.position, target, Time.deltaTime * smoothSpeed);
        cam.rotation = Quaternion.Lerp(cam.rotation, transform.rotation, Time.deltaTime * smoothSpeed);
    }
}