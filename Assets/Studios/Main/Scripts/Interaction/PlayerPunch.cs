using UnityEngine;
using System.Collections;
using UnityEngine.InputSystem;

namespace AZE.AdvancedFirstPerson
{
    public class PlayerPunch : MonoBehaviour
    {
        public GameObject parent;
        public Animator PunchAnimation;
        public InputAction PunchAction;
        public float Punch_Detect;
        public bool Punchstate;
        public float holddownstate;

        private GameObject x;
        public float cooldown;
        public GameObject Punch_Bullet;
        // Start is called once before the first execution of Update after the MonoBehaviour is created
        void Start()
        {
            PunchAction.Enable();
            PunchAnimation.GetComponent<Animator>();
        }

        // Update is called once per frame
        void Update()
        {
            //cooldown += Time.fixedDeltaTime;
            Punch_Detect = PunchAction.ReadValue<float>();
            if (Punch_Detect > 0)
            {
                Punchstate = true;

            }

            if (Punch_Detect <= 0)
            {
                Punchstate = false;
            }
        }

        void FixedUpdate()
        {
            cooldown += Time.fixedDeltaTime;
            if (Punchstate == true)
            {
                PunchAnimation.SetBool("PressedPunch", true);
                StartCoroutine(WhilePressed());
                StopCoroutine("WhilePressed");
                


            }
            else if (Punchstate == false)
            {
                PunchAnimation.SetBool("PressedPunch", false);
                
            }
            

            
        }


 
         private void Punch()
        {
            PunchAnimation.SetBool("PressedPunch", true);
            x = Instantiate(Punch_Bullet, transform.position, parent.transform.rotation);
            
            PunchAnimation.ResetControllerState();
            
           
        }

        private IEnumerator WhilePressed()
        {
            if (Punchstate == true)
            {
                holddownstate += Time.deltaTime;
                if (holddownstate > 2)
                {
                    PunchAnimation.SetBool("PressedPunch", true);
                    Punch();
                       
                    holddownstate = 0;
                }
            }
            else
            {
                PunchAnimation.SetBool("PressedPunch", false);
                holddownstate = 0;
            }

            yield return new WaitForSeconds(.5f);
        }
    }
}
