using UnityEngine;

namespace Assets.Game.Scripts.Pickup
{
    public sealed class EmptyPickup : MonoPickup
    {
        protected override void TriggerMoment(GameObject player) { }
    }
}