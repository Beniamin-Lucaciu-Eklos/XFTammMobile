using System;
using Terranova.Tamm.Protocols.Dlms.Events;
using Terranova.Tamm.SharedLibraries.Test;
using Xunit;

namespace Terranova.Tamm.SharedLibraries.Test.Protocols.Dlms.Events
{
    public class MeterEventDmlsParserTester : TslTester
    {
        [Fact]
        public void TestParse()
        {
            Assert.Throws<NotImplementedException>(() => new MeterEventDlmsParser().Parse(null, null));
        }
    }
}
