#if DEBUG_TEST_FEATURES
using System.Diagnostics;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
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

namespace TammMobile.Tests.Core.Devices.WaterTech
{
    public class WaterTechTester : DeviceTester
    {
        private static readonly HdlcAddress WaterTechHdlcRemoteAddress = new HdlcAddress(1);

        public WaterTechTester()
            : base(TeamWareUsbComPortName,
                    string.Empty.ParseHexStringAsByteArray(),
                    KnownDeviceModels.WaterTechWTTS034220007687TestKeyC.ParseHexStringAsByteArray(),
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
                    Assert.False(info.ImFrameCounter == 0);
                    Assert.False(info.MgFrameCounter == 0);

                    Debug.WriteLine(info);
                }
            }

            await using (var uartConnection = await commDevice.OpenAsync(OpenTimeout, CloseTimeout, cts.Token))
            {
                await uartConnection.ChangeUARTModeAsync(9600, 8, Parity.None, StopBits.One, false, cts.Token);

                await using (var dlmsStack = new DlmsLayerStack(OpenTimeout, ResponseTimeout, CloseTimeout, cts.Token))
                {
                    await CommHelper.ConnectRetryAsync(async ct =>
                    {
                        dlmsStack.Hdlc = await new HdlcBuilder(new HdlcAddress((byte)Units11291.ClientId.Management), WaterTechHdlcRemoteAddress)
                        {
                            TxMaxPDUSize = 1000,
                            RxMaxPDUSize = 1000,
                            WinSizeRx = 1,
                            WinSizeTx = 1,
                            SendConnectOptions = true,
                            MaxRetriesCount = 2
                        }
                        .ConnectAsync(uartConnection, ct);
                    }, 3, PhysicalConnectionSettings.DefaultBeforeBaudRateSwitchDelay, cts.Token);

                    dlmsStack.Llc = LlcBuilder.CreateChannel(dlmsStack.Hdlc);

                    var securityMaterial = new DlmsAesGcm128SecurityMaterial(KeyC, KeyC,
                                                                                DlmsSecurityMaterialFlags.ShowKeyType,
                                                                                Units11291.SystemTitle.Management,
                                                                                Units11291.SystemTitleFromLDN(info.Ldn),
                                                                                info.MgFrameCounter, info.MgFrameCounter, 0,
                                                                                DlmsSecuritySuiteFeatures.Authentication | DlmsSecuritySuiteFeatures.Encryption);
                    dlmsStack.Dlms = new DlmsBuilder.Hls()
                    {
                        Conformance = DlmsConformance.Get | DlmsConformance.Set | DlmsConformance.Exec
                                        | DlmsConformance.Select | DlmsConformance.MultipleReferences
                                        | DlmsConformance.GenericProtection,
                        TxMaxPDUSize = ushort.MaxValue,
                        TimeoutMS = ResponseTimeout.ToUIntMilliseconds(),
                    }.CreateChannel(dlmsStack.Llc, securityMaterial, true);

                    DlmsData ldn = await dlmsStack.Dlms.GetAsync(DlmsHelper.LdnAttribute, cts.Token);
                    string ldnValue = Encoding.ASCII.GetString((byte[])ldn.Value);

                    Assert.Equal(info.Ldn, ldnValue);
                }
            }
        }

        private async Task<DlmsLayerStack> ConnectInPublicProfile(IUartConnection uartConnection, CancellationToken cancellationToken)
        {
            var dlmsStack = new DlmsLayerStack(OpenTimeout, ResponseTimeout, CloseTimeout, cancellationToken);

            await CommHelper.ConnectRetryAsync(async ct =>
            {
                dlmsStack.Hdlc = await new HdlcBuilder(new HdlcAddress((byte)Units11291.ClientId.Public), WaterTechHdlcRemoteAddress)
                {
                    TxMaxPDUSize = 1000,
                    RxMaxPDUSize = 1000,
                    WinSizeRx = 1,
                    WinSizeTx = 1,
                    SendConnectOptions = true,
                    MaxRetriesCount = 2
                }
                .ConnectAsync(uartConnection, ct);
            }, 3, PhysicalConnectionSettings.DefaultBeforeBaudRateSwitchDelay, cancellationToken);

            dlmsStack.Llc = LlcBuilder.CreateChannel(dlmsStack.Hdlc);

            var securityMaterial = new DlmsNoneSecurityMaterial(Units11291.SystemTitle.InstallerMaintainer);

            dlmsStack.Dlms = await new DlmsBuilder.NoSecurity()
            {
                Conformance = DlmsConformance.Get | DlmsConformance.Select | DlmsConformance.MultipleReferences,
                TxMaxPDUSize = ushort.MaxValue,
                TimeoutMS = ResponseTimeout.ToUIntMilliseconds()
            }
            .ConnectAsync(dlmsStack.Llc, securityMaterial, cancellationToken);

            return dlmsStack;
        }
    }
}
#endif