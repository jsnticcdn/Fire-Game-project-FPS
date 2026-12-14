using UnityEngine;
using AZE.AdvancedFirstPerson.Studios.Main.Scripts.Shared;

public class Drone_Bullet : MonoBehaviour
{
    public float lifeTime = 10f;
    public int damage = 10;

    // change this on the prefab if the bullet points the wrong way
    public Vector3 rotationOffset = new Vector3(90f, 0f, 0f);

    // Drone_Script calls this right after it spawns the bullet
    public void SetDirection(Vector3 direction, float speed)
    {
        if (direction == Vector3.zero) return;

        Quaternion targetRot = Quaternion.LookRotation(direction) * Quaternion.Euler(rotationOffset);
        transform.rotation = targetRot;

        Rigidbody rb = GetComponent<Rigidbody>();
        if (rb == null)
        {
            rb = gameObject.AddComponent<Rigidbody>();
        }

        rb.useGravity = false;
        rb.collisionDetectionMode = CollisionDetectionMode.ContinuousDynamic;
        rb.rotation = targetRot;
        rb.freezeRotation = true;
        rb.linearVelocity = direction * speed;
    }

    void Start()
    {
        Destroy(gameObject, lifeTime);
    }

    void OnTriggerEnter(Collider other)
    {
        Debug.Log("bullet touch me nuts " + other.name);

        // ignore the drone that shot it
        if (other.GetComponentInParent<Drone_Script>() != null) return;

        if (other.CompareTag("Player"))
        {
            Health playerHealth = other.GetComponentInParent<Health>();

            // do the damage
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