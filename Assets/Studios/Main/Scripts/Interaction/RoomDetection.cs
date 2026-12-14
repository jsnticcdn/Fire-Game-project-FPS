using UnityEngine;

namespace AZE.AdvancedFirstPerson
{
    public class RoomDetection : MonoBehaviour
    {
        
        public GameObject[] SpawnPoints = {null,null,null,null};
        // Start is called once before the first execution of Update after the MonoBehaviour is created
        void Start()
        {
            SpawnPoints[0].SetActive(true);
            SpawnPoints[1].SetActive(true);
            SpawnPoints[2].SetActive(false);
            SpawnPoints[3].SetActive(false);
            
        }

        // Update is called once per frame
        void Update()
        {
        
        }

        void OnTriggerEnter(Collider other)
        {
            foreach (Transform child in other.transform)
            {
                if (child.CompareTag("Player"))
                {
                    SpawnPoints[0].SetActive(false);
                    SpawnPoints[1].SetActive(false);
                    SpawnPoints[2].SetActive(true);
                    SpawnPoints[3].SetActive(true);
                    Destroy(this.gameObject);
                }
            }

           
           
        }
        
    }
}
