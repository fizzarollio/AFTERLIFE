using UnityEngine;
using Vexora.Combat;

namespace Vexora.Characters
{
    [RequireComponent(typeof(AbilityCooldown))]
    public sealed class AbilityController : MonoBehaviour
    {
        [SerializeField] private AbilityCooldown cooldown;
        [SerializeField] private Health ownHealth;
        [SerializeField] private float selfHeal = 25f;
        [SerializeField] private float shieldDuration = 2f;
        private float shieldUntil;
        public bool IsShielded => Time.time < shieldUntil;

        private void Awake()
        {
            if (cooldown == null) cooldown = GetComponent<AbilityCooldown>();
            if (ownHealth == null) ownHealth = GetComponent<Health>();
        }

        public bool TryActivate()
        {
            if (cooldown == null || !cooldown.TryBegin()) return false;
            if (ownHealth != null) ownHealth.Restore(selfHeal);
            shieldUntil = Time.time + shieldDuration;
            return true;
        }
    }
}