using System;
using UnityEngine;

namespace Vexora.Combat
{
    public sealed class Health : MonoBehaviour
    {
        [SerializeField, Min(1)] private float maxHealth = 100f;

        public float Current { get; private set; }
        public float Max => maxHealth;
        public bool IsAlive => Current > 0f;

        public event Action<float, float> Changed;
        public event Action Depleted;

        private void Awake() => Current = maxHealth;

        public void ApplyDamage(float amount)
        {
            if (!IsAlive || amount <= 0f) return;
            Current = Mathf.Max(0f, Current - amount);
            Changed?.Invoke(Current, maxHealth);
            if (Current <= 0f) Depleted?.Invoke();
        }

        public void Restore(float amount)
        {
            if (!IsAlive || amount <= 0f) return;
            Current = Mathf.Min(maxHealth, Current + amount);
            Changed?.Invoke(Current, maxHealth);
        }

        public void ResetHealth()
        {
            Current = maxHealth;
            Changed?.Invoke(Current, maxHealth);
        }
    }
}
