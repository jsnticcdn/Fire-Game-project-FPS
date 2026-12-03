using UnityEngine;
using Microlight.MicroBar;

namespace AZE.AdvancedFirstPerson
{
    public class MainManager : MonoBehaviour
    {
        [SerializeField] private MicroBar healthBar;
        public static MainManager Instance;

        private float maxHealth = 100f;
        private float currentHealth;

        private void Awake()
        {
            if (Instance != null)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }

        private void Start()
        {
            currentHealth = maxHealth;

            if (healthBar == null)
            {
                Debug.LogWarning("MainManager: healthBar slot is empty");
            }
            else
            {
                healthBar.Initialize(maxHealth);
            }
        }
        //this should work
        public void SetHealth(float newHealth)
        {
            currentHealth = Mathf.Clamp(newHealth, 0f, maxHealth);
            Debug.Log("health is now " + currentHealth);

            if (healthBar != null)
            {
                healthBar.UpdateBar(currentHealth);
            }
        }

        // right-click the component in play mode to test the bar
        [ContextMenu("Test Damage")]
        private void TestDamage()
        {
            SetHealth(currentHealth - 10f);
        }

        [ContextMenu("Test Heal")]
        private void TestHeal()
        {
            SetHealth(currentHealth + 10f);
        }
    }
}