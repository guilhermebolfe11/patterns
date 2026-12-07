using System;
using System.Linq;
using System.Threading.Tasks;

namespace SingletonPattern
{
    class Program
    {
        static void Main(string[] args)
        {
            var singleton1 = Singleton.Instance;
            var singleton2 = Singleton.Instance;
            Console.WriteLine($"singleton1 == singleton2: {singleton1 == singleton2}");

            var concurrentInstances = new Singleton[100];
            Parallel.For(0, concurrentInstances.Length, i =>
            {
                concurrentInstances[i] = Singleton.Instance;
            });
            var oneInstanceForAllThreads = concurrentInstances
                .All(instance => ReferenceEquals(instance, singleton1));
            Console.WriteLine($"All threads share one instance: {oneInstanceForAllThreads}");
            if (!oneInstanceForAllThreads)
                throw new InvalidOperationException("Singleton created multiple instances.");

            singleton1.SomeBusinessLogic();
        }
    }
}

