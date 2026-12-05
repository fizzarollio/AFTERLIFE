using System.Collections.Generic;
using UnityEngine;
using Vexora.Combat;

namespace Vexora.Match
{
    // Локальный вертикальный срез. Это не сетевая реализация.
    public sealed class ArenaRuntimeController : MonoBehaviour
    {
        [SerializeField] private float matchLength = 150f;
        [SerializeField] private float moveSpeed = 5.2f;
        [SerializeField] private float fireRange = 13f;
        [SerializeField] private float fireCooldown = 0.35f;
        private readonly List<Health> blue = new List<Health>();
        private readonly List<Health> red = new List<Health>();
        private CharacterController player;
        private Health playerHealth;
        private float timeLeft;
        private float nextShot;
        private string status = "БОЙ НАЧИНАЕТСЯ";
        private bool finished;

        public void Setup(CharacterController playerController, Health hp, List<Health> blueTeam, List<Health> redTeam)
        {
            player = playerController; playerHealth = hp;
            blue.AddRange(blueTeam); red.AddRange(redTeam); timeLeft = matchLength;
        }

        private void Update()
        {
            if (finished || player == null) return;
            timeLeft = Mathf.Max(0, timeLeft - Time.deltaTime);
            Vector2 input = new Vector2(Input.GetAxisRaw("Horizontal"), Input.GetAxisRaw("Vertical"));
            if (Input.touchCount > 0)
            {
                Touch t = Input.GetTouch(0);
                if (t.position.x < Screen.width * 0.55f)
                {
                    Vector2 delta = t.position - new Vector2(Screen.width * 0.22f, Screen.height * 0.22f);
                    input = Vector2.ClampMagnitude(delta / (Screen.height * 0.16f), 1f);
                }
            }
            Vector3 direction = new Vector3(input.x, 0, input.y);
            player.Move(direction.normalized * moveSpeed * Time.deltaTime);
            if (direction.sqrMagnitude > 0.01f) player.transform.forward = direction.normalized;
            if (Input.GetKeyDown(KeyCode.Space)) Fire();
            if (timeLeft <= 0 || Alive(blue) == 0 || Alive(red) == 0)
            {
                finished = true;
                status = Alive(blue) == Alive(red) ? "НИЧЬЯ" : Alive(blue) > Alive(red) ? "ПОБЕДА" : "ПОРАЖЕНИЕ";
            }
        }

        public void Fire()
        {
            if (finished || Time.time < nextShot || player == null) return;
            nextShot = Time.time + fireCooldown;
            Health target = null; float best = fireRange * fireRange;
            foreach (Health enemy in red)
            {
                if (enemy == null || !enemy.IsAlive) continue;
                float d = (enemy.transform.position - player.transform.position).sqrMagnitude;
                if (d < best) { best = d; target = enemy; }
            }
            if (target != null) target.ApplyDamage(25f);
        }

        private int Alive(List<Health> team)
        {
            int count = 0;
            foreach (Health hp in team) if (hp != null && hp.IsAlive) count++;
            return count;
        }

        private void OnGUI()
        {
            GUI.Box(new Rect(12, 12, 270, 84), "VEXORA  •  НЕОНОВЫЙ РАЙОН");
            GUI.Label(new Rect(26, 40, 240, 22), "СИНИЕ  " + Alive(blue) + "     КРАСНЫЕ  " + Alive(red));
            GUI.Label(new Rect(26, 63, 240, 22), "ВРЕМЯ  " + Mathf.CeilToInt(timeLeft) + " сек.");
            if (playerHealth != null) GUI.Label(new Rect(14, 105, 240, 26),
                "ЗДОРОВЬЕ  " + Mathf.CeilToInt(playerHealth.Current) + " / " + Mathf.CeilToInt(playerHealth.Max));
            if (GUI.Button(new Rect(Screen.width - 150, Screen.height - 105, 130, 82), "АТАКА")) Fire();
            if (finished) GUI.Box(new Rect(Screen.width / 2 - 120, Screen.height / 2 - 45, 240, 90), status + "\nМАТЧ ЗАВЕРШЁН");
            else GUI.Label(new Rect(14, Screen.height - 34, 400, 24), "WASD / левый нижний угол — движение • ПРОБЕЛ / АТАКА — выстрел");
        }
    }
}