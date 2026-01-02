using System;

namespace SACObjects.Abstractions
{
    public static class RandomGenerator
    {
        static readonly Random random_generator = new Random();
        public static int Next()
        {
            lock (random_generator)
                return random_generator.Next();
        }
        public static int Next(int n)
        {
            lock (random_generator)
                return random_generator.Next(n);
        }
        public static int Next(int b, int e)
        {
            lock (random_generator)
                return random_generator.Next(b, e);
        }
    }
}