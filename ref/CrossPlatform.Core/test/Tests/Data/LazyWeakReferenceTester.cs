using System;
using System.Diagnostics;
using System.Threading;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Xunit;

namespace Terranova.CrossPlatform.Core.Tests.Data
{
    public class LazyWeakReferenceTester
    {
        [Fact]
        public void TestLazyWeakReference()
        {
            bool mustbeCached = false;

            TrnLazyWeakReference<int[]> values = new TrnLazyWeakReference<int[]>(() =>
            {
                Assert.False(mustbeCached);

                int[] array = new int[10];

                for (int i = 0; i < 10; i++)
                {
                    array[i] = i * i;
                    Thread.Sleep(1000);
                    Debug.Write(".");
                }

                Debug.WriteLine("");

                return array;
            });

            ShowData(values.Value);
            ShowData(values.Value);

            mustbeCached = false;

            GC.Collect();

            ShowData(values.Value);
        }

        private static void ShowData(int[] array)
        {
            Debug.Write("Data: ");

            for (int i = 0; i < array.Length; i++)
            {
                Debug.Write($" {array[i]}");
            }

            Debug.WriteLine("");
        }
    }
}
