using System;
using System.Collections.Generic;

namespace MeowECS
{
    public sealed class World : IDisposable
    {
        private const int DefaultCapacity = 64;

        private readonly List<IStash> _stashList = new List<IStash>(16);
        private readonly List<Filter> _filters = new List<Filter>(8);
        private readonly SortedDictionary<int, List<SystemsGroup>> _groups = new SortedDictionary<int, List<SystemsGroup>>();

        private IStash[] _stashes = new IStash[16];
        private int[] _generations;
        private bool[] _alive;
        private int[] _free;
        private int _freeCount;
        private int _nextId;
        private int _aliveCount;
        private int _entityVersion;
        private bool _disposed;

        public World()
        {
            _generations = new int[DefaultCapacity];
            _alive = new bool[DefaultCapacity];
            _free = new int[DefaultCapacity];
        }

        public static World Create() => new World();

        public int EntityCount => _aliveCount;

        public FilterBuilder Filter => new FilterBuilder(this);

        internal int EntityVersion => _entityVersion;

        internal int Capacity => _alive.Length;

        public Entity CreateEntity()
        {
            ThrowIfDisposed();

            int id;
            if (_freeCount > 0)
            {
                id = _free[--_freeCount];
            }
            else
            {
                id = _nextId++;
                if (id >= _alive.Length) GrowEntities(id);
                _generations[id] = 1;
            }

            _alive[id] = true;
            _aliveCount++;
            _entityVersion++;
            return new Entity(this, id, _generations[id]);
        }

        public bool RemoveEntity(Entity entity) => entity.World == this && RemoveEntity(entity.Id, entity.Generation);

        public bool RemoveEntity(int id, int generation)
        {
            if (!IsAlive(id, generation)) return false;

            for (int i = 0; i < _stashList.Count; i++) _stashList[i].Remove(id);

            _alive[id] = false;
            _aliveCount--;
            _generations[id]++;
            _entityVersion++;
            _free[_freeCount++] = id;
            return true;
        }

        public bool IsAlive(Entity entity) => entity.World == this && IsAlive(entity.Id, entity.Generation);

        public bool IsAlive(int id, int generation) =>
            (uint)id < (uint)_alive.Length && _alive[id] && _generations[id] == generation;

        internal bool IsAliveId(int id) => (uint)id < (uint)_alive.Length && _alive[id];

        public Entity GetEntity(int id)
        {
            if ((uint)id >= (uint)_alive.Length) throw new ArgumentOutOfRangeException(nameof(id));
            return new Entity(this, id, _generations[id]);
        }

        public Stash<T> GetStash<T>() where T : struct, IComponent
        {
            int index = StashIndex<T>.Value;
            if (index < _stashes.Length)
            {
                var existing = _stashes[index];
                if (existing != null) return (Stash<T>)existing;
            }
            else
            {
                GrowStashes(index);
            }

            var stash = new Stash<T>(this);
            _stashes[index] = stash;
            _stashList.Add(stash);
            return stash;
        }

        internal Filter GetOrCreateFilter(List<IStash> included, List<IStash> excluded)
        {
            for (int i = 0; i < _filters.Count; i++)
            {
                if (_filters[i].HasSameComposition(included, excluded)) return _filters[i];
            }

            var filter = new Filter(this, included.ToArray(), excluded.ToArray());
            _filters.Add(filter);
            return filter;
        }

        public SystemsGroup CreateSystemsGroup() => new SystemsGroup(this);

        public SystemsGroup CreateSystemsGroup(int order)
        {
            var group = new SystemsGroup(this);
            AddSystemsGroup(order, group);
            return group;
        }

        public SystemsGroup AddSystemsGroup(int order, SystemsGroup group)
        {
            if (group == null) throw new ArgumentNullException(nameof(group));
            if (group.World != this) throw new InvalidOperationException("Systems group belongs to another world.");

            if (!_groups.TryGetValue(order, out var list))
            {
                list = new List<SystemsGroup>(1);
                _groups.Add(order, list);
            }

            list.Add(group);
            return group;
        }

        public void RemoveSystemsGroup(int order, SystemsGroup group)
        {
            if (_groups.TryGetValue(order, out var list)) list.Remove(group);
        }

        public void Initialize()
        {
            ThrowIfDisposed();
            foreach (var pair in _groups)
            {
                for (int i = 0; i < pair.Value.Count; i++) pair.Value[i].Initialize();
            }
        }

        public void Update(float deltaTime)
        {
            foreach (var pair in _groups)
            {
                for (int i = 0; i < pair.Value.Count; i++) pair.Value[i].Update(deltaTime);
            }
        }

        public void FixedUpdate(float fixedDeltaTime)
        {
            foreach (var pair in _groups)
            {
                for (int i = 0; i < pair.Value.Count; i++) pair.Value[i].FixedUpdate(fixedDeltaTime);
            }
        }

        public void LateUpdate(float deltaTime)
        {
            foreach (var pair in _groups)
            {
                for (int i = 0; i < pair.Value.Count; i++) pair.Value[i].LateUpdate(deltaTime);
            }
        }

        public void Dispose()
        {
            if (_disposed) return;
            _disposed = true;

            foreach (var pair in _groups)
            {
                for (int i = 0; i < pair.Value.Count; i++) pair.Value[i].Dispose();
            }

            _groups.Clear();
            _filters.Clear();
            _stashList.Clear();
            Array.Clear(_stashes, 0, _stashes.Length);
        }

        private void GrowEntities(int id)
        {
            int size = _alive.Length;
            while (size <= id) size <<= 1;
            Array.Resize(ref _alive, size);
            Array.Resize(ref _generations, size);
            Array.Resize(ref _free, size);
        }

        private void GrowStashes(int index)
        {
            int size = _stashes.Length;
            while (size <= index) size <<= 1;
            Array.Resize(ref _stashes, size);
        }

        private void ThrowIfDisposed()
        {
            if (_disposed) throw new ObjectDisposedException(nameof(World));
        }
    }

    internal static class StashIndex<T> where T : struct, IComponent
    {
        public static readonly int Value = StashRegistry.Register(typeof(T));
    }

    internal static class StashRegistry
    {
        private static readonly Dictionary<Type, int> Indices = new Dictionary<Type, int>();
        private static int _next;

        public static int Register(Type type)
        {
            if (Indices.TryGetValue(type, out var index)) return index;
            index = _next++;
            Indices.Add(type, index);
            return index;
        }
    }
}
