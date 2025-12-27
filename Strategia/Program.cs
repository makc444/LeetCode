namespace Prog // паттерн Стратегия
{
    class Program
    {
        private static void Main(string[] args)
        {
            bool needFly = true;

            IMoveStrategy moveStrategy = needFly
                ? new FlyStrategy()
                : new RideStrategy();

            WorldEntity entity = new WorldEntity(needFly
                    ? 700
                    : 200,
                moveStrategy);

            var controller = new WorldEntityController(entity);
            Console.WriteLine($"Размер сущности: {controller.GetSize()}");

            controller.Move();
            
        }

        private class WorldEntityController
        {
            private readonly WorldEntity _entity;

            public WorldEntityController(WorldEntity entity)
            {
                _entity = entity ?? throw new ArgumentNullException(nameof(entity));
            }

            public int GetSize() => _entity.Size;

            public void Move() => _entity.Move();
        }

        private interface IMoveStrategy
        {
            void Move();
        }

        private class RideStrategy : IMoveStrategy
        {
            public void Move() => Console.WriteLine("edem");
        }

        private class FlyStrategy : IMoveStrategy
        {
            public void Move() => Console.WriteLine("letim");
        }

        private class WorldEntity
        {
            public WorldEntity(int size, IMoveStrategy moveStrategy)
            {
                if (size < 0) throw new ArgumentOutOfRangeException(nameof(size));

                Size = size;
                MoveStrategy = moveStrategy ?? throw new ArgumentNullException(nameof(moveStrategy));
            }

            public int Size { get; }
            public IMoveStrategy MoveStrategy { get; private set; }

            public void Move() => MoveStrategy.Move();
        }
        // private static async Task<int> Foo()
        // {
        //     Console.WriteLine("First");
        //     await Task.Delay(1000);
        //
        //     Console.WriteLine("Second");
        //     await Task.Delay(2000);
        //
        //     Console.WriteLine("Third");
        //     await Task.Delay(3000);
        //
        //     return 42;
        // }
    }
}