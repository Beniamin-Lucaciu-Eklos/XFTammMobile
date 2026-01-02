using Terranova.Tamm.Abstractions;
using Terranova.Tamm.SharedLibraries.Test;
using Xunit;


namespace Terranova.Tamm.SharedLibraries.Test.Abstractions
{
    public class NormalizeDeviceRawInfoExtensionsTest : TslTester
    {
        private class TestClass : IDeviceRawInfo
        {
            public string DeviceSerialNumber { get; set; }
            public string RemoteReadingId { get; set; }
        };

        [Fact]
        public void NormalizeDeviceRawInfoTest()
        {
            TestClass info = null;
            info.NormalizeDeviceRawInfo();

            Assert.True(info is null);

            info = new TestClass();
            info.NormalizeDeviceRawInfo();

            Assert.True(info.DeviceSerialNumber == NormalizeDeviceRawInfoExtensions.NotSetDeviceInfo);
            Assert.True(info.RemoteReadingId == NormalizeDeviceRawInfoExtensions.NotSetDeviceInfo);

            info = new TestClass();
            info.DeviceSerialNumber = string.Empty;
            info.RemoteReadingId = string.Empty;
            info.NormalizeDeviceRawInfo();

            Assert.True(info.DeviceSerialNumber == NormalizeDeviceRawInfoExtensions.NotSetDeviceInfo);
            Assert.True(info.RemoteReadingId == NormalizeDeviceRawInfoExtensions.NotSetDeviceInfo);

            info = new TestClass();
            info.DeviceSerialNumber = "Value";
            info.NormalizeDeviceRawInfo();

            Assert.True(info.DeviceSerialNumber == "Value");
            Assert.True(info.RemoteReadingId == NormalizeDeviceRawInfoExtensions.NotSetDeviceInfo);

            info = new TestClass();
            info.RemoteReadingId = "Value";
            info.NormalizeDeviceRawInfo();

            Assert.True(info.DeviceSerialNumber == NormalizeDeviceRawInfoExtensions.NotSetDeviceInfo);
            Assert.True(info.RemoteReadingId == "Value");

            info = new TestClass();
            info.DeviceSerialNumber = "Value1";
            info.RemoteReadingId = "Value2";
            info.NormalizeDeviceRawInfo();

            Assert.True(info.DeviceSerialNumber == "Value1");
            Assert.True(info.RemoteReadingId == "Value2");
        }
    }
}
