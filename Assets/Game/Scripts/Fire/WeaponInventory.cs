using System.Collections.Generic;

namespace Assets.Game.Scripts.Fire
{
    public sealed class WeaponInventory
    {
        public static WeaponInventory Instance = new WeaponInventory();

        private const int c_WeaponCount = 2;

        private Stack<string> _weapons = new(c_WeaponCount);
        public Stack<string> Weapons 
        { 
            get => _weapons;
            set
            {
                if (value.Count <= c_WeaponCount) _weapons = value;
            }
        }
    }
}