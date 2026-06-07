using UnityEngine;

public class Gun : MonoBehaviour
{
    public float fireForce = 20f;
    public float bulletSize = 0.1f;
    public float knockbackForce = 10f;
    public float bulletLifetime = 3f;
    public Color bulletColor = Color.yellow;
    public Transform muzzle;

    Camera cam;

    void Awake()
    {
        cam = Camera.main;
    }

    void Update()
    {
        if (Input.GetMouseButtonDown(1))
            Shoot();
    }

    void Shoot()
    {
        if (PlayerStats.Instance.ammo <= 0) return;
        PlayerStats.Instance.ammo--;
        GameObject bullet = GameObject.CreatePrimitive(PrimitiveType.Cube);
        bullet.transform.position = muzzle != null ? muzzle.position : cam.transform.position + cam.transform.forward;
        bullet.transform.localScale = Vector3.one * bulletSize;

        var mat = bullet.GetComponent<Renderer>().material;
        mat.color = bulletColor;

        var rb = bullet.AddComponent<Rigidbody>();
        rb.useGravity = false;
        rb.linearVelocity = cam.transform.forward * fireForce;

        var trail = bullet.AddComponent<TrailRenderer>();
        trail.time = 0.15f;
        trail.startWidth = bulletSize;
        trail.endWidth = 0f;
        trail.material = mat;

        var hit = bullet.AddComponent<BulletHit>();
        hit.knockbackForce = knockbackForce;

        Destroy(bullet, bulletLifetime);
    }
}