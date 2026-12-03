using UnityEngine;
using AZE.AdvancedFirstPerson.Studios.Main.Scripts.Shared;

public class Drone_Bullet : MonoBehaviour
{
    public float lifeTime = 10f;
    public int damage = 10;

    void Start()
    {
        Destroy(gameObject, lifeTime);
    }

    void OnTriggerEnter(Collider other)
    {
        Debug.Log("bullet touch me nuts" + other.name);
        
        // ignore the drone that shot it
        if (other.GetComponentInParent<Drone_Script>() != null) return;

        if (other.CompareTag("Player"))
        {
            Health playerHealth = other.GetComponentInParent<Health>();

            //do the damage
            if (playerHealth != null)
            {
                playerHealth.TakeDamage(damage, gameObject);
                Debug.Log("Drone bullet hit the player for " + damage);
            }
            else
            {
                Debug.LogWarning("hit the player but there's no Health script on it");
            }
        }

        Destroy(gameObject);
    }
}