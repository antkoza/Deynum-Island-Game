using UnityEngine;

public class BulletHit : MonoBehaviour
{
    public float knockbackForce = 10f;

    void OnCollisionEnter(Collision col)
    {
        if (col.rigidbody != null)
        {
            Vector3 dir = col.transform.position - transform.position;
            col.rigidbody.AddForce(dir.normalized * knockbackForce, ForceMode.Impulse);
        }
        Destroy(gameObject);
    }
}