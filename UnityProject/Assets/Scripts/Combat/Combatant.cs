using UnityEngine;

namespace Vexora.Combat
{
    [RequireComponent(typeof(Health))]
    [RequireComponent(typeof(TeamIdentity))]
    public sealed class Combatant : MonoBehaviour
    {
        [SerializeField] private string fighterId;
        [SerializeField] private string playerDisplayName;
        [SerializeField] private bool isBot;
        public string FighterId => fighterId;
        public string PlayerDisplayName => playerDisplayName;
        public bool IsBot => isBot;
        public Health Health { get; private set; }
        public TeamIdentity Team { get; private set; }

        private void Awake()
        {
            Health = GetComponent<Health>();
            Team = GetComponent<TeamIdentity>();
        }

        public void Configure(string id, string displayName, int teamId, bool bot)
        {
            fighterId = id;
            playerDisplayName = displayName;
            isBot = bot;
            if (Team == null) Team = GetComponent<TeamIdentity>();
            Team.SetTeam(teamId);
        }
    }
}