using System.Collections;
using UnityEngine;

namespace Assets.Game.Scripts.Pickup
{
    public class PickupFactoryCoroutine : MonoBehaviour
    {
        [SerializeField] private float _time = 5f;
        [SerializeField] private PickupFactory _factory;

        private const int c_TypeCount = 1;

        public void Initialize()
        {
            StartCoroutine(EndlessCoroutine());
        }
        private IEnumerator EndlessCoroutine()
        {
            while (true)
            {
                yield return new WaitForSeconds(_time);

                switch (Random.Range(0, c_TypeCount))
                {
                    // case 0: ...
                    // case 1: ...

                    default: _factory.CreatePickup<EmptyPickup>(); break;
                }
            }
        }
    }
}