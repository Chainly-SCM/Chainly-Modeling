using UnityEngine;

public class Conveyor : MonoBehaviour
{
    public float speed = 2f;

    void OnCollisionStay(Collision collision)
    {
        Rigidbody rb = collision.rigidbody;

        if (rb != null)
        {
            rb.linearVelocity = new Vector3(speed, rb.linearVelocity.y, 0);
        }
    }
}