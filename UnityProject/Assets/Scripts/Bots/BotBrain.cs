using UnityEngine;
using Vexora.Combat;
using Vexora.Player;

namespace Vexora.Bots
{
    [RequireComponent(typeof(CharacterMotor))]
    public sealed class BotBrain : MonoBehaviour
    {
        [SerializeField] private float detectionRadius = 12f;
        [SerializeField] private float preferredRange = 5f;
        [SerializeField] private float retargetSeconds = 0.6f;
        [SerializeField] private WeaponController weapon;
        [SerializeField] private int teamId = 2;
        private CharacterMotor motor;
        private Transform target;
        private float nextRetarget;

        private void Awake() { motor = GetComponent<CharacterMotor>(); }

        private void Update()
        {
            if (Time.time >= nextRetarget) FindTarget();
            if (target == null) return;
            Vector3 delta = target.position - transform.position;
            Vector2 move = delta.magnitude > preferredRange
                ? new Vector2(delta.x, delta.z).normalized : Vector2.zero;
            motor.Move(move, Time.deltaTime);
            if (delta.magnitude <= detectionRadius && weapon != null)
            {
                transform.rotation = Quaternion.LookRotation(new Vector3(delta.x, 0f, delta.z));
                weapon.TryFire(teamId);
            }
        }

        private void FindTarget()
        {
            nextRetarget = Time.time + retargetSeconds;
            float best = detectionRadius * detectionRadius;
            target = null;
            foreach (Combatant candidate in FindObjectsByType<Combatant>(FindObjectsSortMode.None))
            {
                if (candidate == null || !candidate.Health.IsAlive || candidate.Team.TeamId == teamId) continue;
                float distance = (candidate.transform.position - transform.position).sqrMagnitude;
                if (distance < best) { best = distance; target = candidate.transform; }
            }
        }
    }
}