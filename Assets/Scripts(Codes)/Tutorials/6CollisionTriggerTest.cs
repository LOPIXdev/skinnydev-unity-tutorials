using UnityEngine;

public class CollisionTriggerTest : MonoBehaviour
{
    private void OnCollisionEnter(Collision collision)
    {
        print("Collision");
    }

    private void OnTriggerEnter(Collider other)
    {
        print("Trigger");
    }
}
