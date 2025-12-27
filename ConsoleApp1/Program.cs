using System;
using System.Collections.ObjectModel;
using System.Threading.Tasks;
using System.Threading;


namespace Test_1
{
    internal class Program
    {
        int HeavyCalculate()
        {
            Console.WriteLine("Начаинаю сложные задачи");
            Thread.Sleep(5000); // Симуляция долгих вычислений
            Console.WriteLine("Сложные задачи завершены");
            return 42; // Возвращаемое значение для примера
        }

        int Timer()
        {
            for (int i = 0; i < 100; i++)
            {
                Console.WriteLine($"Таймер: {i}");
                Thread.Sleep(90);
            }
            return 0; // Возвращаемое значение для примера
        }

        public async Task DoWork()
        {
            Console.WriteLine("Начинаю работу");
            Task<int> calkTask = Task.Run(() => HeavyCalculate());
            Console.WriteLine("Делаю задачи");
            Timer(); // Запускаем таймер в основном потоке
            int result = await calkTask; // Ожидаем завершения задачи
            Console.WriteLine($"Результат: {result}");
        }

        static async Task Main(string[] args)
        {
            Program program = new Program();
            await program.DoWork();
        }
    }
}



    /*public class Program
    {
        public static void Main()
        {
            object sync = new object();
            var thread = new Thread(() =>
            {
                try
                {
                    Work();
                }
                finally
                {
                    lock (sync)
                    {
                        Monitor.PulseAll(sync);
                    }
                }
            });
            thread.Start();
            lock (sync)
            {
                Monitor.Wait(sync);
            }

            Console.WriteLine("Test");
        }

        private static void Work()
        {
            Thread.Sleep(500);
        }
    }*/

    /* class Program
     {
         public static Func<int> CreateCounter()
         {
             int count = 0; // Внешняя переменная

             // Лямбда-выражение захватывает переменную count
             return () => ++count;
         }

         public static void Main()
         {
             var counter1 = CreateCounter();
             var counter2 = CreateCounter();

             Console.WriteLine(counter1()); // 1
             Console.WriteLine(counter1()); // 2
             Console.WriteLine(counter2()); // 1 (отдельное замыкание)
         }

     }*/


