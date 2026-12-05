using UnityEngine;

namespace Vexora.Combat
{
    public sealed class Projectile : MonoBehaviour
    {
        [SerializeField] private float speed = 16f;
        [SerializeField] private float lifetime = 2.5f;
        [SerializeField] private float damage = 18f;

        private int ownerTeam;
        private float age;

        public void Initialize(int team, float projectileDamage)
        {
            ownerTeam = team;
            damage = Mathf.Max(0f, projectileDamage);
        }

        private void Update()
        {
            float step = speed * Time.deltaTime;
            transform.position += transform.forward * step;
            age += Time.deltaTime;
            if (age >= lifetime) Destroy(gameObject);
        }

        private void OnTriggerEnter(Collider other)
        {
            Health target = other.GetComponentInParent<Health>();
            TeamIdentity team = other.GetComponentInParent<TeamIdentity>();

            if (target == null || team == null || team.TeamId == ownerTeam)
                return;

            target.ApplyDamage(damage);
            Destroy(gameObject);
        }
    }

    // Lightweight team marker. In online play, the server owns this value.
    public sealed class TeamIdentity : MonoBehaviour
    {
        [SerializeField] private int teamId;
        public int TeamId => teamId;
        public void SetTeam(int value) => teamId = value;
    }
}
