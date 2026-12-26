using System.Collections.Generic;

namespace Assets.LimitedGenericFramework
{
    public sealed class LimitedList<T> : List<T>
    {
        public LimitedList(int capacity) : base(capacity) => _capacity = capacity;
        private readonly int _capacity;

        public new bool Add(T value)
        {
            if (Count < _capacity)
            {
                base.Add(value);
                return true;
            }

            return false;
        }
    }
}