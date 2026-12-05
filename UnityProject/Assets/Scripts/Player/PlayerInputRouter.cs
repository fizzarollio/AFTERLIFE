using UnityEngine;
using Vexora.Combat;
using Vexora.Characters;

namespace Vexora.Player
{
    public sealed class PlayerInputRouter : MonoBehaviour
    {
        [SerializeField] private CharacterMotor motor;
        [SerializeField] private TouchJoystick joystick;
        [SerializeField] private WeaponController weapon;
        [SerializeField] private AbilityController ability;
        [SerializeField] private int localTeamId;

        private void Update()
        {
            Vector2 move = joystick != null ? joystick.Value : Vector2.zero;
#if UNITY_EDITOR || UNITY_STANDALONE
            move = new Vector2(Input.GetAxisRaw("Horizontal"), Input.GetAxisRaw("Vertical"));
            if (Input.GetKeyDown(KeyCode.Space)) Fire();
            if (Input.GetKeyDown(KeyCode.E)) UseAbility();
#endif
            if (motor != null) motor.Move(move, Time.deltaTime);
        }

        public void Fire() { if (weapon != null) weapon.TryFire(localTeamId); }
        public void UseAbility() { if (ability != null) ability.TryActivate(); }
    }
}