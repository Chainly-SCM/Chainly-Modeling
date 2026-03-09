using UnityEngine;

public class PusherTrigger : MonoBehaviour
{
    public Animator animator;
    public float pushDuration = 1f;
    public SO_Event onDefect;

    private bool isPushing;

    private void OnTriggerEnter(Collider other)
    {
        if (isPushing) return;

        if (other.CompareTag("BoxDefect"))
        {
            isPushing = true;

            animator.SetBool("isPushing", true);
            onDefect.Raise();

            Invoke(nameof(ResetPusher), pushDuration);
        }
    }

    private void ResetPusher()
    {
        animator.SetBool("isPushing", false);
        isPushing = false;
    }
}