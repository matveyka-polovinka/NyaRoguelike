using MeowECS;
using UnityEngine;

namespace Assets.Game.Scripts.Pickup
{
    public abstract class MonoPickup : MonoBehaviour
    {
        public World World;

        protected const string c_PlayerTag = "Player";
        private void OnTriggerEnter2D(Collider2D collision)
        {
            if (collision.CompareTag(c_PlayerTag))
            {
                TriggerMoment(collision.gameObject);
            }
        }
        protected abstract void TriggerMoment(GameObject player);
    }
}