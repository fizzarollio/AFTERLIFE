using UnityEngine;
using Vexora.Combat;

namespace Vexora.Bots
{
    // Простое поведение тренировочного противника для локального прототипа.
    public sealed class ArenaBot : MonoBehaviour
    {
        [SerializeField] private Transform target;
        [SerializeField] private float speed = 2.2f;
        [SerializeField] private float attackDistance = 1.65f;
        [SerializeField] private float attackCooldown = 1.1f;
        private Health targetHealth;
        private Health ownHealth;
        private float nextAttack;

        public void Initialize(Transform player)
        {
            target = player;
            targetHealth = player.GetComponent<Health>();
            ownHealth = GetComponent<Health>();
        }

        private void Update()
        {
            if (target == null || targetHealth == null || ownHealth == null || !ownHealth.IsAlive || !targetHealth.IsAlive) return;
            Vector3 delta = target.position - transform.position; delta.y = 0;
            float distance = delta.magnitude;
            if (distance > attackDistance)
            {
                Vector3 step = delta.normalized;
                transform.position += step * speed * Time.deltaTime;
                if (step.sqrMagnitude > 0.01f) transform.forward = step;
            }
            else if (Time.time >= nextAttack)
            {
                nextAttack = Time.time + attackCooldown;
                targetHealth.ApplyDamage(8f);
            }
        }
    }
}