using System;
using System.Collections.Generic;

namespace MeowECS
{
    public sealed class Filter
    {
        private readonly World _world;
        private readonly IStash[] _included;
        private readonly IStash[] _excluded;
        private readonly int[] _versions;
        private readonly List<Entity> _entities;
        private int _entityVersion;
        private bool _built;

        internal Filter(World world, IStash[] included, IStash[] excluded)
        {
            _world = world;
            _included = included;
            _excluded = excluded;
            _versions = new int[included.Length + excluded.Length];
            _entities = new List<Entity>(32);
        }

        public int Length
        {
            get
            {
                Refresh();
                return _entities.Count;
            }
        }

        public bool IsEmpty => Length == 0;

        public Entity this[int index] => GetEntity(index);

        public IReadOnlyList<Entity> Entities
        {
            get
            {
                Refresh();
                return _entities;
            }
        }

        public Entity GetEntity(int index)
        {
            Refresh();
            return _entities[index];
        }

        public bool Has(Entity entity)
        {
            if (entity.World != _world || !_world.IsAlive(entity.Id, entity.Generation)) return false;
            for (int i = 0; i < _included.Length; i++) if (!_included[i].Has(entity.Id)) return false;
            for (int i = 0; i < _excluded.Length; i++) if (_excluded[i].Has(entity.Id)) return false;
            return true;
        }

        public Enumerator GetEnumerator()
        {
            Refresh();
            return new Enumerator(_entities);
        }

        internal bool HasSameComposition(List<IStash> included, List<IStash> excluded)
        {
            if (included.Count != _included.Length || excluded.Count != _excluded.Length) return false;
            for (int i = 0; i < _included.Length; i++) if (!included.Contains(_included[i])) return false;
            for (int i = 0; i < _excluded.Length; i++) if (!excluded.Contains(_excluded[i])) return false;
            return true;
        }

        private void Refresh()
        {
            if (_built && !IsInvalidated()) return;
            Rebuild();
        }

        private bool IsInvalidated()
        {
            if (_included.Length == 0 && _entityVersion != _world.EntityVersion) return true;
            for (int i = 0; i < _included.Length; i++) if (_versions[i] != _included[i].Version) return true;
            for (int i = 0; i < _excluded.Length; i++) if (_versions[_included.Length + i] != _excluded[i].Version) return true;
            return false;
        }

        private void Rebuild()
        {
            _entities.Clear();

            IStash source = null;
            for (int i = 0; i < _included.Length; i++)
            {
                if (source == null || _included[i].Count < source.Count) source = _included[i];
            }

            if (source == null)
            {
                int capacity = _world.Capacity;
                for (int id = 0; id < capacity; id++)
                {
                    if (!_world.IsAliveId(id) || !Matches(id)) continue;
                    _entities.Add(_world.GetEntity(id));
                }
            }
            else
            {
                int count = source.Count;
                for (int i = 0; i < count; i++)
                {
                    var entity = source.GetEntityAt(i);
                    if (Matches(entity.Id)) _entities.Add(entity);
                }
            }

            _built = true;
            _entityVersion = _world.EntityVersion;
            for (int i = 0; i < _included.Length; i++) _versions[i] = _included[i].Version;
            for (int i = 0; i < _excluded.Length; i++) _versions[_included.Length + i] = _excluded[i].Version;
        }

        private bool Matches(int id)
        {
            for (int i = 0; i < _included.Length; i++) if (!_included[i].Has(id)) return false;
            for (int i = 0; i < _excluded.Length; i++) if (_excluded[i].Has(id)) return false;
            return true;
        }

        public struct Enumerator
        {
            private List<Entity>.Enumerator _inner;

            internal Enumerator(List<Entity> list)
            {
                _inner = list.GetEnumerator();
            }

            public Entity Current => _inner.Current;

            public bool MoveNext() => _inner.MoveNext();
        }
    }

    public sealed class FilterBuilder
    {
        private readonly World _world;
        private readonly List<IStash> _included = new List<IStash>(4);
        private readonly List<IStash> _excluded = new List<IStash>(2);

        internal FilterBuilder(World world)
        {
            _world = world;
        }

        public FilterBuilder With<T>() where T : struct, IComponent
        {
            var stash = _world.GetStash<T>();
            if (!_included.Contains(stash)) _included.Add(stash);
            return this;
        }

        public FilterBuilder Without<T>() where T : struct, IComponent
        {
            var stash = _world.GetStash<T>();
            if (!_excluded.Contains(stash)) _excluded.Add(stash);
            return this;
        }

        public Filter Build() => _world.GetOrCreateFilter(_included, _excluded);

        public FilterBuilder Clear()
        {
            _included.Clear();
            _excluded.Clear();
            return this;
        }
    }
}
