using SharedDataStore;
using Terranova.Tamm.Abstractions.Devices;
using Xunit;

namespace Terranova.Tamm.SharedLibraries.Test.Devices.FirmwareVersions;

public class DeviceFirmwareVersionsTests
{
    [Fact]
    public void OneFirmwareVersionWithSlash()
    {
        DeviceFirmwareVersion version = DeviceFirmwareVersionFactory.Create("/JGL40O702", Costruttore.METERSIT_NBIOT);
        Assert.False(version.IsUnknown);
        Assert.True(version.IsAtLeast('O', 0x202));
        Assert.False(version.IsAtLeast('A', 0x202));
        Assert.False(version.IsAtLeast('O', 0x803));
        Assert.True(version.IsAtMax('O', 0x703));
        Assert.False(version.IsAtMax('O', 0x701));
        Assert.True(version.IsConformTo('O', 0x702));
        Assert.False(version.IsConformTo('O', 0x802));
    }

    [Fact]
    public void OneFirmwareVersionNull()
    {
        DeviceFirmwareVersion version = DeviceFirmwareVersionFactory.Create(null, "JGL40O702", Costruttore.METERSIT_NBIOT);
        Assert.False(version.IsUnknown);
        Assert.True(version.IsAtLeast('O', 0x202));
        Assert.False(version.IsAtLeast('A', 0x202));
        Assert.False(version.IsAtLeast('O', 0x803));
        Assert.True(version.IsAtMax('O', 0x703));
        Assert.False(version.IsAtMax('O', 0x701));
        Assert.True(version.IsConformTo('O', 0x702));
        Assert.False(version.IsConformTo('O', 0x802));
    }

    [Fact]
    public void Elster_FirmwareVersion_Test()
    {
        string currentVF = "1.21.112/--";
        DeviceFirmwareVersion FirmVersion = new DeviceFirmwareVersion(0, currentVF);

        Assert.True(FirmVersion.IsAtLeast(1, 21, 87));
    }

    [Fact]
    public void VersionHelperGallus_Test()
    {
        ItronGallusFirmwareVersion Vh = new ItronGallusFirmwareVersion("024-116/0.000");
        Vh.Renew("024-116/0.001");
        Assert.False(Vh.IsUnknown);
    }

    [Fact]
    public void Metersit169VersionHelper_Test()
    {
        Metersit169FirmwareVersion Vh = new Metersit169FirmwareVersion("--/U308");

        bool renewed = Vh.Renew("GL01/U308");

        Assert.False(Vh.IsUnknown);
        Assert.True(renewed);
    }

    [Fact]
    public void TestMeteritalia()
    {
        DeviceFirmwareVersion dv = new MeteritaliaFirmwareVersion("0.1.01.01/2.3.04.05");

        Assert.False(dv.IsUnknown);
        Assert.True(dv.IsAtLeast(2, 2));
        Assert.False(dv.IsAtLeast(3, 2));
        Assert.True(dv.IsAtMax(3, 1));
        Assert.False(dv.IsAtMax(2, 1));
        Assert.True(dv.IsConformTo(2, 3));
        Assert.False(dv.IsConformTo(2, 2));

        dv = new MeteritaliaFirmwareVersion("010101/230405");
        Assert.False(dv.IsUnknown);
        Assert.True(dv.IsAtLeast(2, 2));
        Assert.False(dv.IsAtLeast(3, 2));
        Assert.True(dv.IsAtMax(3, 1));
        Assert.False(dv.IsAtMax(2, 1));
        Assert.True(dv.IsConformTo(2, 3));
        Assert.False(dv.IsConformTo(2, 2));

        dv = new MeteritaliaFirmwareVersion("303130313031/323330343035");
        Assert.False(dv.IsUnknown);
        Assert.True(dv.IsAtLeast(2, 2));
        Assert.False(dv.IsAtLeast(3, 2));
        Assert.True(dv.IsAtMax(3, 1));
        Assert.False(dv.IsAtMax(2, 1));
        Assert.True(dv.IsConformTo(2, 3));
        Assert.False(dv.IsConformTo(2, 2));

        dv = new MeteritaliaFirmwareVersion(null);
        Assert.True(dv.IsUnknown);
        Assert.False(dv.IsAtLeast(2, 2));
        Assert.False(dv.IsAtMax(2, 1));
        Assert.False(dv.IsConformTo(2, 3));

        dv = new MeteritaliaFirmwareVersion("4.9.20.00/--");
        Assert.True(dv.IsUnknown);
        Assert.False(dv.IsAtLeast(2, 2));
        Assert.False(dv.IsAtMax(2, 1));
        Assert.False(dv.IsConformTo(2, 3));
    }

    [Fact]
    public void TestUrmet()
    {
        DeviceFirmwareVersion dv = new UrmetFirmwareVersion("6.5.2");
        Assert.False(dv.IsUnknown);
        Assert.True(dv.IsAtLeast(6, 5, 2));
        Assert.False(dv.IsAtLeast(6, 5, 3));
        Assert.True(dv.IsAtMax(6, 5, 3));
        Assert.False(dv.IsAtMax(6, 5, 1));
        Assert.True(dv.IsConformTo(6, 5, 2));
        Assert.False(dv.IsConformTo(6, 1));

        dv = new UrmetFirmwareVersion("6.5.2S");
        Assert.False(dv.IsUnknown);
        Assert.True(dv.IsAtLeast(6, 5, 2));
        Assert.False(dv.IsAtLeast(6, 5, 3));
        Assert.True(dv.IsAtMax(6, 5, 3));
        Assert.False(dv.IsAtMax(6, 5, 1));
        Assert.True(dv.IsConformTo(6, 5, 2));
        Assert.False(dv.IsConformTo(6, 1));

        dv = new UrmetFirmwareVersion("363532");
        Assert.False(dv.IsUnknown);
        Assert.True(dv.IsAtLeast(6, 5, 2));
        Assert.False(dv.IsConformTo(6, 5, 2));

        dv = new UrmetFirmwareVersion("");
        Assert.True(dv.IsUnknown);

        dv = new UrmetFirmwareVersion("6.5.2/--");
        Assert.False(dv.IsUnknown);
        Assert.True(dv.IsAtLeast(6, 5, 2));
        Assert.False(dv.IsAtMax(6, 5, 1));
        Assert.True(dv.IsConformTo(6, 5, 2));

        dv = new UrmetFirmwareVersion("362E352E32");
        Assert.False(dv.IsUnknown);
        Assert.True(dv.IsAtLeast(6, 5, 2));
        Assert.False(dv.IsAtLeast(6, 5, 3));
        Assert.True(dv.IsAtMax(6, 5, 3));
        Assert.False(dv.IsAtMax(6, 5, 1));
        Assert.True(dv.IsConformTo(6, 5, 2));
        Assert.False(dv.IsConformTo(6, 1));
    }
    [Fact]
    public void TestMetersit()
    {
        DeviceFirmwareVersion vf = new MetersitNbiotFirmwareVersion("--/JGL40O702");
        Assert.False(vf.IsUnknown);
        Assert.True(vf.IsAtLeast('O', 0x202));
        Assert.False(vf.IsAtLeast('A', 0x202));
        Assert.False(vf.IsAtLeast('O', 0x803));
        Assert.True(vf.IsAtMax('O', 0x703));
        Assert.False(vf.IsAtMax('O', 0x701));
        Assert.True(vf.IsConformTo('O', 0x702));
        Assert.False(vf.IsConformTo('O', 0x802));

        vf = new MetersitNbiotFirmwareVersion("474C3430/4F373032");
        Assert.False(vf.IsUnknown);
        Assert.True(vf.IsAtLeast('O', 0x202));
        Assert.False(vf.IsAtLeast('A', 0x202));
        Assert.False(vf.IsAtLeast('O', 0x803));
        Assert.True(vf.IsAtMax('O', 0x703));
        Assert.False(vf.IsAtMax('O', 0x701));
        Assert.True(vf.IsConformTo('O', 0x702));
        Assert.False(vf.IsConformTo('O', 0x802));

        vf = new MetersitNbiotFirmwareVersion("GL20/O702");
        Assert.False(vf.IsUnknown);
        Assert.True(vf.IsAtLeast('O', 0x202));
        Assert.False(vf.IsAtLeast('A', 0x202));
        Assert.False(vf.IsAtLeast('O', 0x803));
        Assert.True(vf.IsAtMax('O', 0x703));
        Assert.False(vf.IsAtMax('O', 0x701));
        Assert.True(vf.IsConformTo('O', 0x702));
        Assert.False(vf.IsConformTo('O', 0x802));
    }
}
