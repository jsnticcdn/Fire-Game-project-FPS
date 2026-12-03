using UnityEngine;
using UnityEngine.Events;
using UnityEngine.Serialization;

namespace AZE.AdvancedFirstPerson.Studios.Main.Scripts.Shared
{
    public class Health : MonoBehaviour
    {
        [FormerlySerializedAs("MaxHealth")]
        [Tooltip("Maximum amount of health")] public float maxHealth = 100f;

        [FormerlySerializedAs("CriticalHealthRatio")]
        [Tooltip("Health ratio at which the critical health vignette starts appearing")]
        public float criticalHealthRatio = 0.3f;

        [Tooltip("Tick this on the player only so the health bar follows it")]
        public bool isPlayer;

        public UnityAction<float, GameObject> onDamaged;
        public UnityAction<float> OnHealed;
        public UnityAction OnDie;

        public float CurrentHealth { get; set; }
        public bool Invincible { get; set; }
        public bool CanPickup() => CurrentHealth < maxHealth;

        public float GetRatio() => CurrentHealth / maxHealth;
        public bool IsCritical() => GetRatio() <= criticalHealthRatio;

        bool mIsDead;

        void Start()
        {
            CurrentHealth = maxHealth;
        }

        public void Heal(float healAmount)
        {
            float healthBefore = CurrentHealth;
            CurrentHealth += healAmount;
            CurrentHealth = Mathf.Clamp(CurrentHealth, 0f, maxHealth);

            if (isPlayer && MainManager.Instance != null)
            {
                MainManager.Instance.SetHealth(CurrentHealth);
            }

            float trueHealAmount = CurrentHealth - healthBefore;
            if (trueHealAmount > 0f)
            {
                OnHealed?.Invoke(trueHealAmount);
            }
        }

        public void TakeDamage(float damage, GameObject damageSource)
        {
            if (Invincible)
                return;

            float healthBefore = CurrentHealth;
            CurrentHealth -= damage;
            CurrentHealth = Mathf.Clamp(CurrentHealth, 0f, maxHealth);

            if (isPlayer && MainManager.Instance != null)
            {
                MainManager.Instance.SetHealth(CurrentHealth);
            }

            float trueDamageAmount = healthBefore - CurrentHealth;
            if (trueDamageAmount > 0f)
            {
                onDamaged?.Invoke(trueDamageAmount, damageSource);
            }

            HandleDeath();
        }

        public void Kill()
        {
            CurrentHealth = 0f;

            if (isPlayer && MainManager.Instance != null)
            {
                MainManager.Instance.SetHealth(CurrentHealth);
            }

            onDamaged?.Invoke(maxHealth, null);

            HandleDeath();
        }

        void HandleDeath()
        {
            if (mIsDead)
                return;

            if (CurrentHealth <= 0f)
            {
                mIsDead = true;
                OnDie?.Invoke();
            }
        }

        // right click the Health component in play mode to test
        [ContextMenu("Test Damage")]
        void TestDamage()
        {
            TakeDamage(10f, null);
        }
    }
}

