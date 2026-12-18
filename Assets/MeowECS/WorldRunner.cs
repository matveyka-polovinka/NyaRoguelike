#if UNITY_5_3_OR_NEWER
using UnityEngine;

namespace MeowECS.Unity
{
    public class WorldRunner : MonoBehaviour
    {
        private bool _initialized;

        public World World { get; private set; }

        private void Awake()
        {
            World = new World();
            Configure(World);
            World.Initialize();
            _initialized = true;
        }

        protected virtual void Configure(World world) { }

        private void Update()
        {
            if (_initialized) World.Update(Time.deltaTime);
        }

        private void FixedUpdate()
        {
            if (_initialized) World.FixedUpdate(Time.fixedDeltaTime);
        }

        private void LateUpdate()
        {
            if (_initialized) World.LateUpdate(Time.deltaTime);
        }

        private void OnDestroy()
        {
            if (_initialized) World.Dispose();
        }
    }
}
#endif
