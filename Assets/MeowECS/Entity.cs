using System;

namespace MeowECS
{
    public interface IComponent
    {
    }

    public readonly struct Entity : IEquatable<Entity>
    {
        public readonly int Id;
        public readonly int Generation;
        public readonly World World;

        internal Entity(World world, int id, int generation)
        {
            World = world;
            Id = id;
            Generation = generation;
        }

        public bool IsDisposed() => World == null || !World.IsAlive(Id, Generation);

        public Stash<T> GetStash<T>() where T : struct, IComponent => World.GetStash<T>();

        public bool HasComponent<T>() where T : struct, IComponent => World.GetStash<T>().Has(Id);

        public ref T GetComponent<T>() where T : struct, IComponent => ref World.GetStash<T>().GetRef(Id);

        public bool TryGetComponent<T>(out T component) where T : struct, IComponent
        {
            var stash = World.GetStash<T>();
            if (!stash.Has(Id))
            {
                component = default;
                return false;
            }

            component = stash.GetRef(Id);
            return true;
        }

        public ref T AddComponent<T>() where T : struct, IComponent
        {
            var stash = World.GetStash<T>();
            stash.Set(this, default);
            return ref stash.GetRef(Id);
        }

        public ref T AddComponent<T>(in T component) where T : struct, IComponent
        {
            var stash = World.GetStash<T>();
            stash.Set(this, component);
            return ref stash.GetRef(Id);
        }

        public void SetComponent<T>(in T component) where T : struct, IComponent => World.GetStash<T>().Set(this, component);

        public bool RemoveComponent<T>() where T : struct, IComponent => World.GetStash<T>().Remove(this);

        public void Dispose() => World?.RemoveEntity(this);

        public bool Equals(Entity other) => Id == other.Id && Generation == other.Generation && ReferenceEquals(World, other.World);

        public override bool Equals(object obj) => obj is Entity other && Equals(other);

        public override int GetHashCode()
        {
            unchecked
            {
                int hash = Id * 397 ^ Generation;
                return World != null ? hash ^ World.GetHashCode() : hash;
            }
        }

        public static bool operator ==(Entity left, Entity right) => left.Equals(right);

        public static bool operator !=(Entity left, Entity right) => !left.Equals(right);

        public override string ToString() => $"Entity[{Id}:{Generation}]";
    }
}
