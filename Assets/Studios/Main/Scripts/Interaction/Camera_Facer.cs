using System;
using UnityEngine;

namespace AZE.AdvancedFirstPerson
{
    public class Camera_Facer : MonoBehaviour
    {
        public bool Lock_Y_Rotation = false;
        private bool Player_Detected = false;
        private GameObject player;
        // Start is called once before the first execution of Update after the MonoBehaviour is created
        void Start()
        {
        
        }

        // Update is called once per frame
        void Update()
        {
            LookAtPlayer();
            if (Lock_Y_Rotation)
            {
                transform.eulerAngles = new Vector3(0, transform.eulerAngles.y, 0);
            }
          
            
            if (transform.rotation.eulerAngles.x < -20)
            {
                transform.eulerAngles = new Vector3(-20, transform.eulerAngles.y, transform.eulerAngles.z);
                
            }
           
        
        }

        void LookAtPlayer()
        {
            if (Player_Detected)
            {
                transform.LookAt(player.transform, Vector3.up);
            }
            else
            {
                return;
            }
             
            
        }
        

        private void OnTriggerEnter(Collider other)
        {
            foreach (Transform child in other.transform)
            {
                if (child.gameObject.CompareTag("Player"))
                {
                    player = child.gameObject;
                    Player_Detected = true;
                    
                }
                
            }
           
        }


      
    }
}
