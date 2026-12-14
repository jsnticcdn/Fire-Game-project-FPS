using UnityEngine;

namespace AZE.AdvancedFirstPerson
{
    public class CrabHealth : MonoBehaviour
    {
        public float Health = 200;

        public GameObject MaxCrab;
        // Start is called once before the first execution of Update after the MonoBehaviour is created
        void Start()
        {
        
        }

        // Update is called once per frame
        void Update()
        {
            if (Health <= 0f)
            {
                Kill();
            }
        
        }

        void Kill()
        {
            Destroy(MaxCrab);
        }
        void OnTriggerEnter(Collider other)
        {
            if (other.CompareTag("Bullet"))
            {
                Health -= 1;
                Destroy(other.gameObject);
                if (Health <= 0f)
                {
                    Kill();
                }
                
            }
            else if (other.CompareTag("Big_Bullet"))
            {
                Health -= 200;
                //Destroy(other.gameObject);
                if (Health <= 0f)
                {
                    Kill();
                }
            }
        }
    }
}
