using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CollectEffect : MonoBehaviour
{
    public GameObject pickupEffect;

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            // Spawn particle effect at the collectible's position
            Instantiate(
                pickupEffect,
                transform.position,
                Quaternion.identity
            );

            // Destroy the collectible
            Destroy(gameObject);
        }
    }
}