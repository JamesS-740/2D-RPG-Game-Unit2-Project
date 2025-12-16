using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class HealthCollectible : MonoBehaviour
{
    public AudioClip collectedClip;
  

    void OnTriggerEnter2D(Collider2D other)
    {
        int randHeal = Random.Range(1, 3);

        PlayerController controller = other.GetComponent<PlayerController>();

        if (controller != null && controller.health < controller.maxHealth)
        { 
            controller.ChangeHealth(randHeal);
            controller.PlaySound(collectedClip);
            Destroy(gameObject);
        }
    }
}
