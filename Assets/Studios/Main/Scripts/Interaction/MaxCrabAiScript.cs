using UnityEngine;
using UnityEngine;
using System.Collections;
using System;
using UnityEditor.Animations;
using Random = System.Random;
namespace AZE.AdvancedFirstPerson
{
    public class MaxCrabAiScript : MonoBehaviour
    {
        public Animator MaxCrabAnimations;
        private GameObject x;
        public GameObject punchspot;
        public GameObject punch;
        public Rigidbody punchrb;
        public GameObject followpoint;
        public Rigidbody MaxCrabRigidbody;
        public GameObject MaxCrabimage;
        private float[] _time;
        private float time01;
        private float time02;
        private float time03;
        private GameObject player;
        private bool Player_Detected;
        
        public float roam_speed = 4;
        public float Run_Speed = 9;
        public float punch_speed = 8;
        public float moving_speed = 0.001f;
        
        private Random rand = new Random();
        private Vector3 randomvector3 =  new Vector3();
        private Vector3 player_past_position = new Vector3();
        Vector3 followpoint_position = new Vector3();
        
        private bool IsinRoam;
        private bool IsinChase;
        private bool IsinPunch;
        // Start is called once before the first execution of Update after the MonoBehaviour is created
        void Start()
        {
            
            IsinRoam = true;MaxCrabAnimations.GetComponent<Animator>();
        }

        // Update is called once per frame
        void Update()
        {
            
            time01 += Time.deltaTime;
            time02 += Time.deltaTime;
            if (time01 > 2)
            {
                
                ResetFollowPointPosition();
                time01 = 0;
            }

            if (IsinRoam)
            {
                RoamScript();
            }
            if (IsinChase)
            {
                ChasePlayer();
                MaxCrabAnimations.SetBool("IsOnChase", true);
            }
            if (IsinPunch)
            {
                MaxCrabAnimations.SetBool("IsOnChase", false);
                StartCoroutine(AttackPlayer());
                MaxCrabAnimations.SetBool("IsOnAttack", true);
            }
            
        
        }

        void FixedUpdate()
        {
            

        }

        void ResetFollowPointPosition()
        {
            followpoint.transform.position = new Vector3(followpoint.transform.position.x+ rand.Next(-10, 10), transform.position.y ,followpoint.transform.position.z+ rand.Next(-10, 10));
            
        }

        void RoamScript()
        {
            followpoint_position = Vector3.MoveTowards(MaxCrabRigidbody.transform.localPosition, followpoint.transform.position, roam_speed * Time.deltaTime);
           
            MaxCrabRigidbody.MovePosition(followpoint_position);
            if (Player_Detected)
            {
                transform.position =  new Vector3(transform.position.x, transform.position.y + 2, transform.position.z);
                player_past_position.x = player.transform.position.x;
                player_past_position.z = player.transform.position.z;
                IsinRoam = false;
                IsinChase = true;
            }
        }

        void ChasePlayer()
        {
            followpoint_position = Vector3.MoveTowards(MaxCrabRigidbody.transform.localPosition, player_past_position, Run_Speed * Time.deltaTime);
            MaxCrabRigidbody.MovePosition(followpoint_position);
            if (Vector3.Distance(transform.localPosition, player_past_position) < 3f)
            {
                IsinRoam = false;
                IsinChase = false;
                IsinPunch = true;
            }
            
        }

        private IEnumerator AttackPlayer()
        {
            followpoint_position = Vector3.MoveTowards(MaxCrabRigidbody.transform.localPosition, randomvector3, moving_speed * Time.deltaTime);
            yield return new WaitForSeconds(2);
            if (time02 >= 4)
            {
               
                x = Instantiate(punch, punchspot.transform.position, MaxCrabimage.transform.rotation);
                    
                
                punchrb = x.GetComponent<Rigidbody>();
                punchrb.AddForce(punchspot.transform.forward*punch_speed, ForceMode.Impulse);
                time02 = 0;
               
                
                 
                
               
                
            }
            transform.position = new Vector3(player_past_position.x,  transform.position.y, player_past_position.z);
            
           
            yield return new WaitForSeconds(2);
            
            if (Player_Detected == false )
            {
               
                IsinRoam = true;
                IsinChase = false;
                IsinPunch = false;
                MaxCrabAnimations.SetBool("IsOnChase", false);
                MaxCrabAnimations.SetBool("IsOnAttack", false);
            }
            else
            {
                
                IsinChase = true;
                MaxCrabAnimations.SetBool("IsOnChase", true);
            }
            
            
        }

        void OnTriggerEnter(Collider other)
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

        /*void OnTriggerStay(Collider other)
        {
            foreach (Transform child in other.transform)
            {
                if (child.gameObject.CompareTag("Player"))
                {
                    player = child.gameObject;
                    Player_Detected = true;
                   
                }
                
                
            }
            
        }*/

        void OnTriggerExit(Collider other)
        {
            Player_Detected = false;
            
        }
    }
}
