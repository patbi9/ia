using UnityEngine;

public class CrusherHitbox : MonoBehaviour
{
    // private void OnTriggerStay(Collider other)
    // {
    //     PlayerHealth health = other.GetComponent<PlayerHealth>();
    //     if (health != null)
    //     {
    //         health.Die();
    //     }
    // }
    
    private void OnTriggerEnter(Collider other)
    {
        JugadorcitoSalud health = other.GetComponent<JugadorcitoSalud>();
        if (health != null)
        {
            health.Die();
        }
    }
}