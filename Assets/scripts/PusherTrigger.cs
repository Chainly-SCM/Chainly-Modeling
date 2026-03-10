using UnityEngine;

public class PusherTrigger : MonoBehaviour
{
    public Animator animator;
    //public float pushDuration = 1f;
    public SO_Event onDefect;

    private bool isPushing;

    private void OnTriggerExit(Collider other)
    {
        //if (isPushing) return;

        if (other.CompareTag("BoxDefect"))
        {
            //isPushing = true;
            //Debug.Log("Pusher triggered by BoxDefect");
            animator.SetTrigger("isPushing");
            onDefect.Raise();

            Renderer renderer = other.GetComponent<Renderer>();
            renderer.material.color = new Color32(139, 0, 0, 255);
            
            Destroy(other.gameObject, 2f);
        }
    }

}