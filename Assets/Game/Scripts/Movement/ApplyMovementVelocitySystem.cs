using MeowECS;

namespace Assets.Game.Scripts.Movement
{
    public class ApplyMovementVelocitySystem : SystemBase, IFixedSystem
    {
        public void OnFixedUpdate(float deltaTime)
        {
            // Фильтруем сущности
            Filter entities = World.Filter
                .With<MovementVelocity>()
                .With<RigidbodyComponent>()
                .With<MovementSpeed>()
                .Build();

            // Получаем списки компонентов
            Stash<MovementVelocity> stashVelocity = World.GetStash<MovementVelocity>();
            Stash<RigidbodyComponent> stashRb = World.GetStash<RigidbodyComponent>();
            Stash<MovementSpeed> stashSpeed = World.GetStash<MovementSpeed>();

            // И проходим по каждой сущости
            foreach (var entity in entities)
            {
                ref MovementVelocity velocity = ref stashVelocity.GetRef(entity);
                ref RigidbodyComponent rb = ref stashRb.GetRef(entity);
                ref MovementSpeed speed = ref stashSpeed.GetRef(entity);

                rb.Value.linearVelocity = speed.Value * deltaTime * velocity.Value;
            }
        }
    }
}