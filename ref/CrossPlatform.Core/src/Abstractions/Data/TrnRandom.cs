using System;
using System.Collections.Generic;
using System.Linq;

namespace Terranova.CrossPlatform.Core.Abstractions
{
    public static class TrnRandom
    {
        private static readonly Random GlobalSeedGenerator = new Random();

        [ThreadStatic]
        private static Random _localRandom;
        private static Random LocalRandom
        {
            get
            {
                if (_localRandom is null)
                {
                    int seed;

                    lock (GlobalSeedGenerator)
                    {
                        seed = GlobalSeedGenerator.Next();
                    }

                    _localRandom = new Random(seed);
                }

                return _localRandom;
            }
        }

        public static int Next() => LocalRandom.Next();

        public static int Next(int minValue, int maxValue) => LocalRandom.Next(minValue, maxValue);

        public static int Next(int maxValue) => LocalRandom.Next(maxValue);

        public static void NextBytes(byte[] buffer) => LocalRandom.NextBytes(buffer);

        public static double NextDouble() => LocalRandom.NextDouble();

        /// <summary>
        /// Gets a collection of unique random numbers within a range
        /// </summary>
        /// <param name="obj"></param>
        /// <param name="minValue"></param>
        /// <param name="maxValue"></param>
        /// <param name="countToTake"></param>
        /// <returns></returns>
        public static List<int> NextRange(int minValue, int maxValue, int countToTake = int.MaxValue)
        {
            int count = maxValue - minValue;

            if (count <= 0)
                throw new ArgumentOutOfRangeException($"Min:{minValue} Max:{maxValue}");

            var randomNumbers = Enumerable.Range(minValue, count)
                                    .OrderBy(x => Next())
                                    .Take(countToTake)
                                    .ToList();

            return randomNumbers;
        }
    }
}