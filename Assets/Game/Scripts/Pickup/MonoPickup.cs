using MeowECS;
using UnityEngine;

namespace Assets.Game.Scripts.Pickup
{
    public abstract class MonoPickup : MonoBehaviour
    {
        public World World;

        private const string c_PlayerTag = "Player";
        private void OnTriggerEnter2D(Collider2D collision)
        {
            if (collision.CompareTag(c_PlayerTag))
            {
                TriggerMoment(collision.gameObject);
            }
        }
        private void Start() => Initialize();

        protected virtual void Initialize() { }
        protected abstract void TriggerMoment(GameObject player);
    }
}