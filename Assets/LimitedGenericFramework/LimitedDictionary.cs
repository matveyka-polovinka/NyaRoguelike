using System.Collections.Generic;

namespace Assets.LimitedGenericFramework
{
    public sealed class LimitedDictionary<TKey, TValue> : Dictionary<TKey, TValue>
    {
        public LimitedDictionary(int capacity) : base(capacity) => _capacity = capacity;
        private readonly int _capacity;

        public new bool Add(TKey key, TValue value)
        {
            if (Count < _capacity)
            {
                base.Add(key, value);
                return true;
            }

            return false;
        }
    }
}