using UnityEngine;

public class ScannerController : MonoBehaviour
{
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("BoxDefect"))
        {
            MachineController.Instance.RegisterDefect(true);
        }
        else 
        {
            MachineController.Instance.RegisterDefect(false);
        }
    }
}