using System;
using Terranova.CrossPlatform.Core.Abstractions;
using TUFramework.TerranovaORM;
using Xunit;

namespace Terranova.CrossPlatform.Core.Tests.Model
{
    public class DbDateTimeTester
    {
        [Fact]
        public void TestParseDbValueAsDateTime()
        {
            DateTime? dt = "20191112".ParseDbValue(StringDateMode.yyyyMMdd);
            Assert.Equal(new DateTime(2019, 11, 12), dt);

            DateTime? dtNull = ((string)null).TryParseDbValue(StringDateMode.yyyyMMdd);
            Assert.Null(dtNull);
        }
    }
}
