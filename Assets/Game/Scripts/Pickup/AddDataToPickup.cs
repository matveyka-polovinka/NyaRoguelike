namespace Assets.Game.Scripts.Pickup
{
    [System.Serializable]
    public sealed class AddDataToPickup
    {
        // [Header("...")]
        // [SerializeField] private ...;
        
        // Каждый блок в инспекторе с настройками для каждого типа

        public void AddData<T>(T data) where T : MonoPickup
        {
            // if (T is ...)
            // {
            //     ...
            // }
            
            // Применение настроек пикапа по его типу
        }
    }
}