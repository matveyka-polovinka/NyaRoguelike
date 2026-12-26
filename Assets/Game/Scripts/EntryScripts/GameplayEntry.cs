using Assets.Game.Scripts.Movement;
using Assets.Game.Scripts.Movement.MovementInput;
using Assets.Game.Scripts.Movement.Run;
using Assets.Game.Scripts.Pickup;
using MeowECS;
using UnityEngine;

namespace Assets.Game.Scripts.EntryScripts
{
    public sealed class GameplayEntry : MonoBehaviour
    {
        [Header("Player settings")]

        [SerializeField] private Rigidbody2D _playerRb;
        [SerializeField] private float _playerSpeed;
        [SerializeField] private PlayerMoveInputSystem _playerMoveInput;
        [SerializeField] private PlayerRunInputSystem _playerRunInput;
        [SerializeField] private ChangeRunValueSystem _changeRunValue;
        [SerializeField] private ApplyPlayerRunSystem _applyPlayerRun;

        [Space]

        [Header("Pickup")]

        [SerializeField] private PickupFactory _pickupFactory;

        private World _world;

        private void Awake()
        {
            _world = new World();

            // С У Щ Н О С Т Ь _ И Г Р О К А

            Entity player = _world.CreateEntity();

            player.AddComponent(new RigidbodyComponent() { Value = _playerRb });
            player.AddComponent(new MovementSpeed() { Value = _playerSpeed });

            player.AddComponent(new MovementVelocity());
            player.AddComponent(new PlayerRunValue());
            player.AddComponent(new PlayerRunStateComponent() { Value = PlayerRunState.Walk });
            player.AddComponent(new PlayerRunInput() { Value = false });

            //    С И С Т Е М Ы

            SystemsGroup moveSystems = _world.CreateSystemsGroup();

            moveSystems.Add
            (
                _playerMoveInput,
                _playerRunInput,
                _changeRunValue,

                _applyPlayerRun,

                new ApplyMovementVelocitySystem()
            );

            _world.AddSystemsGroup(0, moveSystems);

            //    С С Ы Л К А _ Н А _ М И Р

            _pickupFactory.Initialize(_world);
            _pickupFactory.CreatePickup<EmptyPickup>();
        }

        private void Start() => _world.Initialize();
        private void Update() => _world.Update(Time.deltaTime);
        private void FixedUpdate() => _world.FixedUpdate(Time.fixedDeltaTime);
    }
}