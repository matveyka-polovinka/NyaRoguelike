using System;
using System.Collections.Generic;

namespace MeowECS
{
    public interface ISystem
    {
        void OnAwake();
        void OnUpdate(float deltaTime);
        void OnDispose();
    }

    public interface IFixedSystem
    {
        void OnFixedUpdate(float fixedDeltaTime);
    }

    public interface ILateSystem
    {
        void OnLateUpdate(float deltaTime);
    }

    public abstract class SystemBase : ISystem
    {
        public World World { get; internal set; }

        protected Stash<T> GetStash<T>() where T : struct, IComponent => World.GetStash<T>();

        public virtual void OnAwake() { }

        public virtual void OnUpdate(float deltaTime) { }

        public virtual void OnDispose() { }
    }

    public sealed class SystemsGroup : IDisposable
    {
        private readonly List<ISystem> _systems = new List<ISystem>(8);
        private readonly List<SystemsGroup> _children = new List<SystemsGroup>(2);
        private bool _initialized;
        private bool _disposed;

        public SystemsGroup(World world) => World = world ?? throw new ArgumentNullException(nameof(world));

        public World World { get; }

        public SystemsGroup AddSystem(ISystem system)
        {
            if (system == null) throw new ArgumentNullException(nameof(system));

            if (system is SystemBase systemBase)
            {
                if (systemBase.World != null && systemBase.World != World)
                    throw new InvalidOperationException("System already belongs to another _world.");
                systemBase.World = World;
            }

            _systems.Add(system);
            if (_initialized) system.OnAwake();
            return this;
        }

        public SystemsGroup Add(params ISystem[] systems)
        {
            if (systems == null) throw new ArgumentNullException(nameof(systems));
            for (int i = 0; i < systems.Length; i++) AddSystem(systems[i]);
            return this;
        }

        public SystemsGroup CreateGroup()
        {
            var group = new SystemsGroup(World);
            _children.Add(group);
            if (_initialized) group.Initialize();
            return group;
        }

        public SystemsGroup AddGroup(SystemsGroup group)
        {
            if (group == null) throw new ArgumentNullException(nameof(group));
            if (group.World != World) throw new InvalidOperationException("Systems group belongs to another _world.");
            _children.Add(group);
            if (_initialized) group.Initialize();
            return this;
        }

        public void Initialize()
        {
            if (_initialized) return;
            _initialized = true;
            for (int i = 0; i < _systems.Count; i++) _systems[i].OnAwake();
            for (int i = 0; i < _children.Count; i++) _children[i].Initialize();
        }

        public void Update(float deltaTime)
        {
            for (int i = 0; i < _systems.Count; i++) _systems[i].OnUpdate(deltaTime);
            for (int i = 0; i < _children.Count; i++) _children[i].Update(deltaTime);
        }

        public void FixedUpdate(float fixedDeltaTime)
        {
            for (int i = 0; i < _systems.Count; i++) if (_systems[i] is IFixedSystem system) system.OnFixedUpdate(fixedDeltaTime);
            for (int i = 0; i < _children.Count; i++) _children[i].FixedUpdate(fixedDeltaTime);
        }

        public void LateUpdate(float deltaTime)
        {
            for (int i = 0; i < _systems.Count; i++) if (_systems[i] is ILateSystem system) system.OnLateUpdate(deltaTime);
            for (int i = 0; i < _children.Count; i++) _children[i].LateUpdate(deltaTime);
        }

        public void Dispose()
        {
            if (_disposed) return;
            _disposed = true;

            for (int i = 0; i < _systems.Count; i++) _systems[i].OnDispose();
            for (int i = 0; i < _children.Count; i++) _children[i].Dispose();

            _systems.Clear();
            _children.Clear();
        }
    }
}
