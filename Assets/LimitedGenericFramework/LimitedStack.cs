using System.Collections.Generic;

namespace Assets.LimitedGenericFramework
{
    public sealed class LimitedStack<T> : Stack<T>
    {
        public LimitedStack(int capacity) : base(capacity) => _capacity = capacity;
        private readonly int _capacity;

        public new bool Push(T value)
        {
            if (Count < _capacity)
            {
                base.Push(value);
                return true;
            }

            return false;
        }
    }
}