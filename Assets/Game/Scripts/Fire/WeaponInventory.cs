using Assets.LimitedGenericFramework;

namespace Assets.Game.Scripts.Fire
{
    public sealed class WeaponInventory
    {
        public static WeaponInventory Instance = new WeaponInventory();

        public LimitedStack<string> Weapons { get; private set; } = new LimitedStack<string>(3);
    }
}