using UnityEngine;

namespace Vexora.Characters
{
    [CreateAssetMenu(menuName = "VEXORA/Боец", fileName = "Боец_")]
    public sealed class FighterDefinition : ScriptableObject
    {
        [SerializeField] private string fighterId;
        [SerializeField] private string displayName;
        [TextArea, SerializeField] private string description;
        [SerializeField] private FighterRole role;
        [SerializeField, Min(1)] private float maxHealth = 100f;
        [SerializeField, Min(0.1f)] private float moveSpeed = 5f;
        [SerializeField, Min(0f)] private float attackDamage = 18f;
        [SerializeField, Min(0.05f)] private float attackCooldown = 0.5f;
        [SerializeField, Min(0f)] private float abilityCooldown = 8f;

        public string Id => fighterId;
        public string DisplayName => displayName;
        public string Description => description;
        public FighterRole Role => role;
        public float MaxHealth => maxHealth;
        public float MoveSpeed => moveSpeed;
        public float AttackDamage => attackDamage;
        public float AttackCooldown => attackCooldown;
        public float AbilityCooldown => abilityCooldown;
    }

    public enum FighterRole { Дуэлянт, Защитник, Стрелок, Контроль, Штурмовик, Поддержка }
}