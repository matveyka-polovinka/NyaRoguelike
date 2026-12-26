using MeowECS;
using UnityEngine;

namespace Assets.Game.Scripts.Pickup
{
    public sealed class PickupFactory : MonoBehaviour
    {
        [Header("Prefab")]
        [SerializeField] private GameObject _pickupPrefab;

        [Space]

        [Header("Settings for pickup")]
        [SerializeField] private AddDataToPickup _addData;
        [SerializeField] private Transform[] _spawnPositions;

        public void Initialize(World world) 
        { 
            _world = world;
        }
        private World _world;

        public T CreatePickup<T>() where T : MonoPickup
        {
            GameObject sample = Instantiate(_pickupPrefab);
            T pickup = sample.AddComponent<T>();

            pickup.World = _world;
            _addData.AddData(pickup);

            sample.transform.position = _spawnPositions[Random.Range(0, _spawnPositions.Length)].position;

            return pickup;
        }
    }
}