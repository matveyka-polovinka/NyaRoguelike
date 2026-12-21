using MeowECS;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Assets.Game.Scripts.Movement.MovementInput
{
    [System.Serializable]
    public sealed class PlayerMoveInputSystem : SystemBase
    {
        public PlayerInput Actions;

        private Entity _player;

        public override void OnAwake()
        {
            _player = World.Filter
                .With<MovementVelocity>()
                .Build()
                .Entities[0];
        }

        public override void OnUpdate(float deltaTime)
        {
            ref var input = ref _player.GetComponent<MovementVelocity>();
            input.Value = Actions.actions["Move"].ReadValue<Vector2>();
        }
    }
}