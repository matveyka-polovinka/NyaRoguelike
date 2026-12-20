using Assets.Game.Scripts.UI;
using MeowECS;
using UnityEngine.InputSystem;

namespace Assets.Game.Scripts.Movement
{
    [System.Serializable]
    public sealed class PlayerRunInputSystem : SystemBase
    {
        public PlayerInput Actions;
        public SliderIndicator Indicator;

        private Entity _player;

        public override void OnAwake()
        {
            _player = World.Filter
                .With<PlayerRunInput>()
                .With<PlayerRunValue>()
                .Build()
                .Entities[0];
        }

        public override void OnUpdate(float deltaTime)
        {
            ref var toggle = ref _player.GetComponent<PlayerRunInput>();
            ref var value = ref _player.GetComponent<PlayerRunValue>();

            if (Actions.actions["Sprint"].ReadValue<float>()!=0f)
            {
                toggle.Value = true;
            }
            else
            {
                toggle.Value = false;
            }

            Indicator?.SetValue(value.Value);
        }
    }
}