using UnityEngine;

public class PusherTrigger : MonoBehaviour
{
    public Animator animator;

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Box"))
        {
            animator.Play("pusher idle");
        }
    }
}