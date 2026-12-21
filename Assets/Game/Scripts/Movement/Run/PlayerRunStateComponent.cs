using MeowECS;

namespace Assets.Game.Scripts.Movement.Run
{
    public struct PlayerRunStateComponent : IComponent
    {
        public PlayerRunState Value;
    }
    public enum PlayerRunState
    {
        Walk,
        Run,
        Slow,
    }
}