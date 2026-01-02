using System;
using Terranova.CrossPlatform.Core.Abstractions;
using Xunit;

namespace Terranova.CrossPlatform.Core.Tests.Data
{
    public class RandomTester
    {
        [Fact]
        public void UniqueRandomNumbers()
        {
            var firstValueWithDateTimeSeed = new Random().Next();
            var secondValueWithDateTimeSeed = new Random().Next();
            Assert.Equal(firstValueWithDateTimeSeed, secondValueWithDateTimeSeed);

            var firstValueWithUniqueSeed = TrnRandom.Next();
            var secondValueWithUniqueSeed = TrnRandom.Next();
            Assert.NotEqual(firstValueWithUniqueSeed, secondValueWithUniqueSeed);
        }
    }
}
