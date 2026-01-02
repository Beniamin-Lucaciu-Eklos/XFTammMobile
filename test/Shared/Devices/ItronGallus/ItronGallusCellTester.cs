#if DEBUG_TEST_FEATURES
using System.Diagnostics;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using TammMobile.Comm.Dlms.Helpers;
using TammMobile.Core.Comm;
using TammMobile.Core.Devices;
using TammMobile.Tests.Core.Devices.Dlms;
using Terranova.CrossPlatform.Core.Abstractions;
using Tsm.Comm;
using Tsm.Dlms;
using Tsm.Dlms.Security;
using Tsm.Dlms.Type;
using Tsm.Hdlc;
using Tsm.Llc;
using Xunit;

namespace TammMobile.Tests.Core.Devices.ItronGallus
{
    public class ItronGallusCellTester : DeviceTester
    {
        private static readonly HdlcAddress ItronGallusCellHdlcRemoteAddress = new HdlcAddress(1);

        public ItronGallusCellTester()
            : base(USBKMK216ComPortName,
                    null,
                    Encoding.ASCII.GetBytes(KnownDeviceModels.ItronGallusCellITGG034200160270TestKeyC),
                    null, '0')
        {
        }

        [Fact]
        public async Task PublicConnectionAndGetInfoAsync()
        {
            using var cts = BuildTimedCancellationTokenSource();

            ICommDevice commDevice = await GetCommPortAsync(cts.Token);

            await using (var uartConnection = await commDevice.OpenAsync(OpenTimeout, CloseTimeout, cts.Token))
            {
                await uartConnection.ChangeUARTModeAsync(9600, 8, Parity.None, StopBits.One, false, cts.Token);

                await using (var dlmsStack = await ConnectInPublicProfile(uartConnection, cts.Token))
                {
                    DlmsInfo info = await DlmsHelper.ReadInfoAsync(dlmsStack.Dlms, cts.Token);

                    Assert.False(info.Ldn.IsNullOrWhiteSpace());
                    Assert.False(info.ImFrameCounter == 0);
                    Assert.False(info.MgFrameCounter == 0);

                    Debug.WriteLine(info);
                }
            }
        }

        [Fact]
        public async Task ManagementConnectionAndGetInfoAsync()
        {
            using var cts = BuildTimedCancellationTokenSource();

            ICommDevice commDevice = await GetCommPortAsync(cts.Token);

            DlmsInfo info;

            await using (var uartConnection = await commDevice.OpenAsync(OpenTimeout, CloseTimeout, cts.Token))
            {
                await uartConnection.ChangeUARTModeAsync(9600, 8, Parity.None, StopBits.One, false, cts.Token);

                await using (var dlmsStack = await ConnectInPublicProfile(uartConnection, cts.Token))
                {
                    info = await DlmsHelper.ReadInfoAsync(dlmsStack.Dlms, cts.Token);

                    Assert.False(info.Ldn.IsNullOrWhiteSpace());
                    //Assert.False(info.ImFrameCounter == 0);
                    //Assert.False(info.MgFrameCounter == 0);

                    Debug.WriteLine(info);
                }
            }

            await using (var uartConnection = await commDevice.OpenAsync(OpenTimeout, CloseTimeout, cts.Token))
            {
                await uartConnection.ChangeUARTModeAsync(9600, 8, Parity.None, StopBits.One, false, cts.Token);

                await using (var dlmsStack = new DlmsLayerStack(OpenTimeout, ResponseTimeout, CloseTimeout, cts.Token))
                {
                    await CommHelper.ConnectRetryAsync((System.Func<CancellationToken, Task>)(async ct =>
                    {
                        HdlcBuilder hdlcBuilder = new HdlcBuilder(new HdlcAddress((byte)ClientId.Management), ItronGallusCellHdlcRemoteAddress)
                        {
                            MaxRetriesCount = 2,
                            WaitForCloseDuringDispose = true
                        };

                        dlmsStack.Hdlc = await hdlcBuilder.ConnectAsync(uartConnection, ct);
                    }),
                    Retries, PhysicalConnectionSettings.DefaultBeforeBaudRateSwitchDelay, cts.Token);

                    dlmsStack.Llc = LlcBuilder.CreateChannel(dlmsStack.Hdlc);

                    byte[] systemTitle = Units11291.SystemTitleFromLDN(info.Ldn);
                    byte[] swappedSystemTitle = DLMSHelper.SwapItronGallusNetHSystemTitle(systemTitle);

                    string noHexPassword = "nbXfsa0u";
                    string hexPassword = Encoding.ASCII.GetBytes(noHexPassword).ToHexString();


                    dlmsStack.Dlms = await new DlmsBuilder.Lls(hexPassword.ParseHexStringAsByteArray())
                    {
                        Conformance = DlmsConformance.Get | DlmsConformance.Set | DlmsConformance.Exec,
                        TxMaxPDUSize = ushort.MaxValue,
                        WaitForCloseDuringDispose = true,
                        TimeoutMS = ResponseTimeout.ToUIntMilliseconds()
                    }.ConnectAsync(dlmsStack.Llc, new DlmsNoneSecurityMaterial(Units11291.SystemTitle.InstallerMaintainer), cts.Token);

                    DlmsData ldn = await dlmsStack.Dlms.GetAsync(DlmsHelper.LdnAttribute, cts.Token);
                    string ldnValue = (string)ldn.Value;

                    Assert.Equal(info.Ldn, ldnValue);
                }
            }
        }

        private async Task<DlmsLayerStack> ConnectInPublicProfile(IUartConnection uartConnection, CancellationToken cancellationToken)
        {
            var dlmsStack = new DlmsLayerStack(OpenTimeout, ResponseTimeout, CloseTimeout, cancellationToken);

            await CommHelper.ConnectRetryAsync((System.Func<CancellationToken, Task>)(async ct =>
            {
                HdlcBuilder hdlcBuilder = new HdlcBuilder(new HdlcAddress((byte)ClientId.Public), ItronGallusCellHdlcRemoteAddress)
                {
                    MaxRetriesCount = 2,
                    WaitForCloseDuringDispose = true
                };

                dlmsStack.Hdlc = await hdlcBuilder.ConnectAsync(uartConnection, ct);
            }),
            Retries, PhysicalConnectionSettings.DefaultBeforeBaudRateSwitchDelay, cancellationToken);

            dlmsStack.Llc = LlcBuilder.CreateChannel(dlmsStack.Hdlc);

            var securityMaterial = new DlmsNoneSecurityMaterial(Units11291.SystemTitle.InstallerMaintainer);

            dlmsStack.Dlms = await new DlmsBuilder.NoSecurity()
            {
                Conformance = DlmsConformance.Get,
                TxMaxPDUSize = ushort.MaxValue,
                TimeoutMS = ResponseTimeout.ToUIntMilliseconds(),
                WaitForCloseDuringDispose = true
            }
            .ConnectAsync(dlmsStack.Llc, securityMaterial, cancellationToken);

            return dlmsStack;
        }
    }
}
#endif