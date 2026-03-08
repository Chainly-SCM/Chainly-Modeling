using UnityEngine;

public class SetState : MonoBehaviour
{
    public Animator animator;
    public float delayTime = 2;

    public void setAnimator()
    {
        animator.SetBool("isPushing", false);
    }

    public void Delay()
    {
        Invoke("setAnimator", delayTime);
    }
}
