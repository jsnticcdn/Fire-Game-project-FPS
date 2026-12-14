using UnityEngine;

namespace AZE.AdvancedFirstPerson
{
    public class Punch_Forward_Move : MonoBehaviour
    {
        public float multiplier = 10f;
        // Start is called once before the first execution of Update after the MonoBehaviour is created
        void Start()
        {
        
        }

        // Update is called once per frame
        void Update()
        {
            transform.Translate(Vector3.forward * multiplier *Time.deltaTime);
        }
    }
}
