using UnityEngine;

namespace Vexora.Combat
{
    public sealed class WeaponController : MonoBehaviour
    {
        [SerializeField] private Projectile projectilePrefab;
        [SerializeField] private Transform muzzle;
        [SerializeField, Min(0.05f)] private float fireCooldown = 0.45f;
        [SerializeField, Min(0f)] private float damage = 18f;

        private float nextShotTime;

        // Call from the input layer. Online implementation must request fire from the server.
        public bool TryFire(int teamId)
        {
            if (Time.time < nextShotTime || projectilePrefab == null || muzzle == null)
                return false;

            nextShotTime = Time.time + fireCooldown;
            Projectile projectile = Instantiate(
                projectilePrefab, muzzle.position, muzzle.rotation);
            projectile.Initialize(teamId, damage);
            return true;
        }
    }
}
