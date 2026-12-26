using Assets.Game.Scripts.Fire;
using UnityEngine;

namespace Assets.Game.Scripts.Pickup
{
    public sealed class WeaponPickup : MonoPickup
    {
        public string Value;

        protected override void TriggerMoment(GameObject player)
        {
            WeaponInventory.Instance.Weapons.Push(Value);
        }
    }
}