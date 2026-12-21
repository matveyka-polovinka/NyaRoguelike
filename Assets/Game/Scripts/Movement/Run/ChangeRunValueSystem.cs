using Assets.Game.Scripts.UI;
using MeowECS;
using UnityEngine;

namespace Assets.Game.Scripts.Movement.Run
{
    [System.Serializable]
    public sealed class ChangeRunValueSystem : SystemBase
    {
        [SerializeField] private float _timeLimit;
        [SerializeField] private float _slowLimit;
        [SerializeField] private SliderIndicator _indicator;

        private Entity _player;

        public override void OnAwake()
        {
            // Получаем игрока
            _player = World.Filter
                .With<PlayerRunStateComponent>()
                .With<PlayerRunValue>()
                .With<PlayerRunInput>()
                .With<MovementVelocity>()
                .Build()
                .Entities[0];

            ref var time = ref _player.GetComponent<PlayerRunValue>();
            time.Value = _timeLimit;
        }

        public override void OnUpdate(float deltaTime)
        {
            // Получаем компоненты
            ref var state = ref _player.GetComponent<PlayerRunStateComponent>();
            ref var time = ref _player.GetComponent<PlayerRunValue>();
            ref var input = ref _player.GetComponent<PlayerRunInput>();

            if (input.Value && _player.GetComponent<MovementVelocity>().Value != Vector2.zero) // Если мы зажимаем SHIFT и игрок ходит
            {
                if (state.Value != PlayerRunState.Slow) // Если игрок не устал
                {
                    time.Value -= deltaTime;
                    state.Value = PlayerRunState.Run;

                    if (time.Value <= 0f) // Но если он устал
                    {
                        time.Value = 0f;
                        state.Value = PlayerRunState.Slow;
                    }
                }
            }
            else // Иначе игрок восстанавливается
            {
                if (time.Value < _slowLimit) // Если игрок устал, то он пока что медленный
                {
                    state.Value = PlayerRunState.Slow;
                }
                else // Иначе он может бегать
                {
                    state.Value = PlayerRunState.Walk;
                }

                if (time.Value < _timeLimit) // Если игрок ещё может восполнить силы
                {
                    time.Value += deltaTime;
                }
                else // Иначе если игрок уже достаточно отдохнул
                {
                    time.Value = _timeLimit;
                }
            }

            _indicator?.SetValue(time.Value / _timeLimit);
        }
    }
}