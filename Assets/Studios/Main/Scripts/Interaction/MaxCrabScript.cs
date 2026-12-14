using UnityEngine;
using System.Collections;
using System;
using Random = System.Random;

namespace AZE.AdvancedFirstPerson
{
    public class MaxCrabScript : MonoBehaviour
    {
        public GameObject punchspot;
        private GameObject x;
        public GameObject punch;
        private bool Player_Detected = false;
        public float roam_speed = 4;
        public float Run_Speed = 2;
        public float punch_speed = 8;
        private float[] time;
        private Random rand = new Random();
        private Vector3 randvec =  new Vector3();
        [HideInInspector]
        private GameObject player = null;

        private Vector3 player_past_position = new Vector3();
        public Rigidbody punchrb;
        private bool[] functionpath = {true,false,false};
        
        // Start is called once before the first execution of Update after the MonoBehaviour is created
        void Start()
        {
        }

        // Update is called once per frame
        void Update()
        {
            
            
            time[0] += Time.deltaTime;
            time[1]  += Time.deltaTime;
            //time[3] += Time.deltaTime;

            if (time[0] >= 2)
            {
                randvec = new Vector3(rand.Next(-10, 10), 0, rand.Next(-10, 10));
                time[0] = 0;

            }

            if (time[3] >= 3)
            {
                if (Player_Detected)
                {
                    player_past_position.x = player.transform.position.x;
                    player_past_position.z = player.transform.position.z;
                }
                
            }
            
            
            
            
            
            if (functionpath[0] == true)
            {
                RoamFunction();
                
            }
            if (functionpath[1] == true)
            {
                RunFunction();
                
            }
            if (functionpath[2] == true)
            {
                //attackfunction();
                StartCoroutine(attackf());
            }
            
            

           
           
            
        
        }
        void RoamFunction()
        {
                
                transform.localPosition = Vector3.MoveTowards(transform.localPosition, transform.localPosition+randvec, roam_speed * Time.deltaTime);
                if (Player_Detected)
                {
                    functionpath[0] = false;
                    functionpath[1] = true;
                    Debug.Log(player_past_position);
                }
                
            
                
          
            
        }

        void RunFunction()
        {
            
            transform.localPosition = Vector3.MoveTowards(transform.position, player_past_position, Run_Speed * Time.deltaTime);
            if (transform.localPosition.x.Equals(player_past_position.x) && transform.localPosition.z.Equals(player_past_position.z))
            {
               
                functionpath[0] = false;
                functionpath[1] = false;
                functionpath[2] = true;
            }
           

           
           
                
            
            
            
        }

        private IEnumerator attackf()
        {
            yield return new WaitForSeconds(2);
            if (time[1] >= 4)
            {
               
                x = Instantiate(punch, punchspot.transform.position, transform.rotation);
                    
                
                punchrb = x.GetComponent<Rigidbody>();
                punchrb.AddForce(punchspot.transform.forward*punch_speed, ForceMode.Impulse);
                
                 
                
               
                
            }
           
            yield return new WaitForSeconds(2);
            if (Player_Detected == false && time[1] < 3)
            {
                functionpath[0] = true;
                functionpath[2] = false;
            }
            time[1] = 0;
            
        }
        
        
        
        

        private void OnTriggerEnter(Collider other)
        {
            foreach (Transform child in other.transform)
            {
                if (child.gameObject.CompareTag("Player"))
                {
                    player = child.gameObject;
                    Player_Detected = true;
                    functionpath[0] = false;
                    functionpath[1] = true;
                }
                
            }
           
        }
        private void OnTriggerStay(Collider other)
        {
            foreach (Transform child in other.transform)
            {
                if (child.gameObject.CompareTag("Player"))
                {
                    player = child.gameObject;
                   
                    
                
               
                }
                
                
            }
            
        }
    }
}
