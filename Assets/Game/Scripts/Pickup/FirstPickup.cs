using UnityEngine;

namespace Assets.Game.Scripts.Pickup
{
    public sealed class FirstPickup : MonoPickup
    {
        protected override void TriggerMoment(GameObject player)
        {
            Debug.Log("TEST");
            Destroy(this.gameObject);
        }
    }
}