using MeowECS;
using UnityEngine;

namespace Assets.Game.Scripts.Movement.Run
{
    [System.Serializable]
    public sealed class ApplyPlayerRunSystem : SystemBase
    {
        [SerializeField] private float _runMultiply;
        [SerializeField] private float _slowMultiply;

        private Entity _player;

        public override void OnAwake()
        {
            _player = World.Filter
                .With<MovementVelocity>()
                .With<PlayerRunStateComponent>()
                .Build()
                .Entities[0];
        }

        public override void OnUpdate(float deltaTime)
        {
            ref var velocity = ref _player.GetComponent<MovementVelocity>();
            ref var state = ref _player.GetComponent<PlayerRunStateComponent>();

            velocity.Value *= state.Value switch
            {
                PlayerRunState.Run => _runMultiply,
                PlayerRunState.Slow => _slowMultiply,
                _ => 1f
            };
        }
    }
}