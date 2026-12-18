using MeowECS;
using UnityEngine;

namespace Assets.Game.Scripts.EntryScripts
{
    public sealed class GameplayEntry : MonoBehaviour
    {
        private World _world;

        private void Awake()
        {
            _world = new World();
        }
    }
}