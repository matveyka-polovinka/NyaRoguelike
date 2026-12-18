using Assets.Game.Scripts.Movement;
using MeowECS;
using UnityEngine;

namespace Assets.Game.Scripts.EntryScripts
{
    public sealed class GameplayEntry : MonoBehaviour
    {
        [Header("Player")]

        [SerializeField] private Rigidbody2D _playerRb;
        [SerializeField] private float _playerSpeed;
        [SerializeField] private PlayerMoveInputSystem _playerMoveInput;

        private World _world;

        private void Awake()
        {
            _world = new World();

            Entity player = _world.CreateEntity();

            player.AddComponent(new RigidbodyComponent() { Value = _playerRb });
            player.AddComponent(new MovementSpeed() { Value = _playerSpeed });
            player.AddComponent(new MovementVelocity());

            SystemsGroup moveSystems = _world.CreateSystemsGroup();

            moveSystems.Add
            (
                _playerMoveInput,
                new ApplyMovementVelocitySystem()
            );

            _world.AddSystemsGroup(0, moveSystems);
        }

        private void Start() => _world.Initialize();
        private void Update() => _world.Update(Time.deltaTime);
        private void FixedUpdate() => _world.FixedUpdate(Time.fixedDeltaTime);
    }
}