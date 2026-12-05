using System;
using UnityEngine;

namespace Vexora.Characters
{
    public sealed class AbilityCooldown : MonoBehaviour
    {
        [SerializeField, Min(0.1f)] private float cooldownSeconds = 8f;

        public float Remaining { get; private set; }
        public float NormalizedRemaining =>
            cooldownSeconds <= 0f ? 0f : Mathf.Clamp01(Remaining / cooldownSeconds);
        public bool IsReady => Remaining <= 0f;

        public event Action<float> CooldownChanged;

        private void Update()
        {
            if (Remaining <= 0f) return;
            Remaining = Mathf.Max(0f, Remaining - Time.deltaTime);
            CooldownChanged?.Invoke(NormalizedRemaining);
        }

        // The ability effect is supplied by the character-specific ability component.
        public bool TryBegin()
        {
            if (!IsReady) return false;
            Remaining = cooldownSeconds;
            CooldownChanged?.Invoke(NormalizedRemaining);
            return true;
        }

        public void ResetCooldown()
        {
            Remaining = 0f;
            CooldownChanged?.Invoke(0f);
        }
    }
}
