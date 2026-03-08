using UnityEngine;

public class Conveyor : MonoBehaviour
{
    public float speed = 2f;
    public Rigidbody rb;
    private bool isMoving = true;
    void Update()
    {
        if (rb != null && isMoving)
        {
            rb.linearVelocity = new Vector3(rb.linearVelocity.x, rb.linearVelocity.y, (speed * 100)*Time.deltaTime );
        }
    }

    public void StopConveyor()
    {
        isMoving = false;
    }
}