using UnityEngine;

public class PusherTrigger : MonoBehaviour
{
    public Animator animator;
    public Conveyor boxConveyor;

    public SO_Event onDefect;

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("BoxDefect"))
        {
            animator.SetBool("isPushing", true);
            onDefect.Raise(); 
        }
    }
}