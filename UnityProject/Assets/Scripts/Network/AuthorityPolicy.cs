namespace Vexora.Network
{
    // Контракт для будущего сетевого адаптера. Клиентский прототип не является сервером.
    public interface IMatchAuthority
    {
        bool IsServer { get; }
        void RequestMove(int actorId, float horizontal, float vertical);
        void RequestAttack(int actorId, float directionX, float directionZ);
        void RequestAbility(int actorId);
    }

    public static class AuthorityPolicy
    {
        public static bool CanApplyCombatResult(IMatchAuthority authority)
        {
            return authority != null && authority.IsServer;
        }
    }
}