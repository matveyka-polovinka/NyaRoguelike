using System;

namespace MeowECS
{
    public interface IStash
    {
        Type ComponentType { get; }
        int Count { get; }
        int Version { get; }
        bool Has(int entityId);
        bool Remove(int entityId);
        Entity GetEntityAt(int index);
    }

    public sealed class Stash<T> : IStash where T : struct, IComponent
    {
        private const int InitialCapacity = 64;

        private readonly World _world;
        private int[] _sparse;
        private int[] _dense;
        private T[] _components;
        private int _count;
        private int _version;

        internal Stash(World world)
        {
            _world = world;
            _sparse = new int[InitialCapacity];
            for (int i = 0; i < _sparse.Length; i++) _sparse[i] = -1;
            _dense = new int[InitialCapacity];
            _components = new T[InitialCapacity];
        }

        public Type ComponentType => typeof(T);

        public int Count => _count;

        public int Version => _version;

        public bool Has(int id) => (uint)id < (uint)_sparse.Length && _sparse[id] >= 0;

        public bool Has(Entity entity) => entity.World == _world && Has(entity.Id);

        public ref T GetRef(int id)
        {
            if (!Has(id)) throw new InvalidOperationException($"Entity {id} has no component {typeof(T).Name}.");
            return ref _components[_sparse[id]];
        }

        public ref T GetRef(Entity entity) => ref GetRef(entity.Id);

        public void Set(Entity entity, in T component)
        {
            ThrowIfNotAlive(entity);
            Set(entity.Id, component);
        }

        public void Set(int id, in T component)
        {
            if (id < 0) throw new ArgumentOutOfRangeException(nameof(id));
            if (id >= _sparse.Length) GrowSparse(id);

            int index = _sparse[id];
            if (index >= 0)
            {
                _components[index] = component;
                return;
            }

            if (_count == _components.Length) GrowDense();

            _components[_count] = component;
            _dense[_count] = id;
            _sparse[id] = _count;
            _count++;
            _version++;
        }

        public void Add(Entity entity)
        {
            ThrowIfNotAlive(entity);
            Set(entity.Id, default);
        }

        public bool Remove(int id)
        {
            if (!Has(id)) return false;

            int index = _sparse[id];
            _count--;
            if (index != _count)
            {
                _components[index] = _components[_count];
                int moved = _dense[_count];
                _dense[index] = moved;
                _sparse[moved] = index;
            }

            _components[_count] = default;
            _sparse[id] = -1;
            _version++;
            return true;
        }

        public bool Remove(Entity entity) => entity.World == _world && Remove(entity.Id);

        public Entity GetEntityAt(int index) => _world.GetEntity(_dense[index]);

        public int GetEntityIdAt(int index) => _dense[index];

        public ref T GetComponentAt(int index) => ref _components[index];

        private void ThrowIfNotAlive(Entity entity)
        {
            if (entity.World != _world) throw new InvalidOperationException("Entity belongs to another _world.");
            if (!_world.IsAlive(entity.Id, entity.Generation)) throw new InvalidOperationException($"Entity {entity} is not alive.");
        }

        private void GrowSparse(int id)
        {
            int size = _sparse.Length;
            while (size <= id) size <<= 1;
            var old = _sparse;
            _sparse = new int[size];
            Array.Copy(old, _sparse, old.Length);
            for (int i = old.Length; i < size; i++) _sparse[i] = -1;
        }

        private void GrowDense()
        {
            int size = _components.Length << 1;
            Array.Resize(ref _components, size);
            Array.Resize(ref _dense, size);
        }
    }
}
