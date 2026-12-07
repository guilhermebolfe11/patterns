using System;

namespace SingletonPattern
{
    public sealed class Singleton
    {
        private static readonly Lazy<Singleton> _instance =
            new Lazy<Singleton>(() => new Singleton());

        private Singleton() { }

        public static Singleton Instance => _instance.Value;

        public void SomeBusinessLogic()
        {
            Console.WriteLine("Executando lógica de negócio do Singleton!");
        }
    }
}
