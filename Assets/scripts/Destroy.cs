using UnityEngine;

public class Destroy : MonoBehaviour
{
    public float destroyDistance = 2f;
    public float destroyDelay = 2f;

    private Transform conveyorStart;
    private bool scheduled = false;

    void Start()
    {
        conveyorStart = GameObject.FindWithTag("ConveyorStart").transform;
    }

    void Update()
    {
        if (conveyorStart == null || scheduled) return;

        if (Vector3.Distance(transform.position, conveyorStart.position) <= destroyDistance)
        {
            scheduled = true; 
            Destroy(gameObject, destroyDelay);
        }
    }
}