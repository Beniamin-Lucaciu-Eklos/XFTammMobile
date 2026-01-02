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

namespace TammMobile.Tests.Core.Devices.Siconia
{
    public class SiconiaNBIoTMeteritaliaTester : DeviceTester
    {
        private static readonly HdlcAddress SiconiaNBIoTMeterItaliaRemoteAddress = new HdlcAddress(logicalAddress: 1, physicalAddress: 16);

        public SiconiaNBIoTMeteritaliaTester()
            : base(KMKComPortName,
                    KnownDeviceModels.SiconiaMIT0032014281217TestKeyT.ParseHexStringAsByteArray(),
                    KnownDeviceModels.SiconiaMIT0032014281217TestKeyC.ParseHexStringAsByteArray(),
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
                await uartConnection.ChangeUARTModeAsync(19200, 8, Parity.None, StopBits.One, false, cts.Token);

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
        public async Task InstallerMaintainerConnectionAndGetInfoAsync()
        {
            using var cts = BuildTimedCancellationTokenSource();

            ICommDevice commDevice = await GetCommPortAsync(cts.Token);

            DlmsInfo info;

            await using (var uartConnection = await commDevice.OpenAsync(OpenTimeout, CloseTimeout, cts.Token))
            {
                await uartConnection.ChangeUARTModeAsync(19200, 8, Parity.None, StopBits.One, false, cts.Token);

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
                await uartConnection.ChangeUARTModeAsync(19200, 8, Parity.None, StopBits.One, false, cts.Token);

                await using (var dlmsStack = new DlmsLayerStack(OpenTimeout, ResponseTimeout, CloseTimeout, cts.Token))
                {
                    await CommHelper.ConnectRetryAsync(async ct =>
                    {
                        dlmsStack.Hdlc = await new HdlcBuilder(new HdlcAddress((byte)Units11291.ClientId.InstallerMaintainer), SiconiaNBIoTMeterItaliaRemoteAddress)
                                                .ConnectAsync(uartConnection, ct);
                    }, 3, PhysicalConnectionSettings.DefaultBeforeBaudRateSwitchDelay, cts.Token);

                    dlmsStack.Llc = LlcBuilder.CreateChannel(dlmsStack.Hdlc);

                    var securityMaterial = new DlmsAesGcm128SecurityMaterial(KeyT, KeyT,
                                                                                DlmsSecurityMaterialFlags.ShowKeyType | DlmsSecurityMaterialFlags.ShowServiceType,
                                                                                Units11291.SystemTitle.InstallerMaintainer,
                                                                                Units11291.SystemTitleFromLDN(info.Ldn),
                                                                                info.MgFrameCounter, info.MgFrameCounter, 0,
                                                                                DlmsSecuritySuiteFeatures.Authentication | DlmsSecuritySuiteFeatures.Encryption);
                    dlmsStack.Dlms = new DlmsBuilder.Hls()
                    {
                        Conformance = DlmsConformance.Get | DlmsConformance.Set | DlmsConformance.Exec
                                        | DlmsConformance.Select | DlmsConformance.MultipleReferences
                                        | DlmsConformance.GenericProtection,
                        ClientId = (ClientId)Units11291.ClientId.InstallerMaintainer,
                        UserId = 100,
                        Nuance = DlmsNuance.OmitHlsServerAuth | DlmsNuance.PadInitiateRequestTo31Bytes,
                        TxMaxPDUSize = ushort.MaxValue,
                        TimeoutMS = ResponseTimeout.ToUIntMilliseconds(),
                    }.CreateChannel(dlmsStack.Llc, securityMaterial, true);

                    DlmsData clock = await dlmsStack.Dlms.GetAsync(DlmsHelper.ClockAttribute, cts.Token);

                    Assert.NotNull(clock);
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
                await uartConnection.ChangeUARTModeAsync(19200, 8, Parity.None, StopBits.One, false, cts.Token);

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
                await uartConnection.ChangeUARTModeAsync(19200, 8, Parity.None, StopBits.One, false, cts.Token);

                await using (var dlmsStack = new DlmsLayerStack(OpenTimeout, ResponseTimeout, CloseTimeout, cts.Token))
                {
                    await CommHelper.ConnectRetryAsync(async ct =>
                    {
                        dlmsStack.Hdlc = await new HdlcBuilder(new HdlcAddress((byte)Units11291.ClientId.Management), SiconiaNBIoTMeterItaliaRemoteAddress)
                                                .ConnectAsync(uartConnection, ct);
                    }, 3, PhysicalConnectionSettings.DefaultBeforeBaudRateSwitchDelay, cts.Token);

                    dlmsStack.Llc = LlcBuilder.CreateChannel(dlmsStack.Hdlc);

                    var securityMaterial = new DlmsAesGcm128SecurityMaterial(KeyC, KeyC,
                                                                                DlmsSecurityMaterialFlags.ShowKeyType | DlmsSecurityMaterialFlags.ShowServiceType,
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

        [Fact]
        public async Task ManagementConnectionAndWriteInfoAsync()
        {
            using var cts = BuildTimedCancellationTokenSource();

            ICommDevice commDevice = await GetCommPortAsync(cts.Token);

            DlmsInfo info;

            await using (var uartConnection = await commDevice.OpenAsync(OpenTimeout, CloseTimeout, cts.Token))
            {
                await uartConnection.ChangeUARTModeAsync(19200, 8, Parity.None, StopBits.One, false, cts.Token);

                await using (var dlmsStack = await ConnectInPublicProfile(uartConnection, cts.Token))
                {
                    info = await DlmsHelper.ReadInfoAsync(dlmsStack.Dlms, cts.Token);

                    Assert.False(info.Ldn.IsNullOrWhiteSpace());
                    Assert.False(info.ImFrameCounter == 0);
                    Assert.False(info.MgFrameCounter == 0);
                    Assert.False(string.IsNullOrEmpty(info.Pdr));

                    Debug.WriteLine(info);
                }
            }

            await using (var uartConnection = await commDevice.OpenAsync(OpenTimeout, CloseTimeout, cts.Token))
            {
                await uartConnection.ChangeUARTModeAsync(19200, 8, Parity.None, StopBits.One, false, cts.Token);

                await using (var dlmsStack = new DlmsLayerStack(OpenTimeout, ResponseTimeout, CloseTimeout, cts.Token))
                {
                    await CommHelper.ConnectRetryAsync(async ct =>
                    {
                        dlmsStack.Hdlc = await new HdlcBuilder(new HdlcAddress((byte)Units11291.ClientId.Management), SiconiaNBIoTMeterItaliaRemoteAddress)
                                                .ConnectAsync(uartConnection, ct);
                    }, 3, PhysicalConnectionSettings.DefaultBeforeBaudRateSwitchDelay, cts.Token);

                    dlmsStack.Llc = LlcBuilder.CreateChannel(dlmsStack.Hdlc);

                    var securityMaterial = new DlmsAesGcm128SecurityMaterial(KeyC, KeyC,
                                                                                DlmsSecurityMaterialFlags.ShowKeyType | DlmsSecurityMaterialFlags.ShowServiceType,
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

                    var expectedPdr = "00000000651226";

                    await dlmsStack.Dlms.SetAsync(DlmsHelper.PdrAttribute, new DlmsVisibleString(expectedPdr), cts.Token);

                    var pdrActual = await DlmsHelper.ReadPdrAsync(dlmsStack.Dlms, cts.Token);

                    Assert.Equal(expectedPdr, pdrActual);
                }
            }
        }

        private async Task<DlmsLayerStack> ConnectInPublicProfile(IUartConnection uartConnection, CancellationToken cancellationToken)
        {
            var dlmsStack = new DlmsLayerStack(OpenTimeout, ResponseTimeout, CloseTimeout, cancellationToken);

            await CommHelper.ConnectRetryAsync(async ct =>
            {
                dlmsStack.Hdlc = await new HdlcBuilder(new HdlcAddress((byte)Units11291.ClientId.Public), SiconiaNBIoTMeterItaliaRemoteAddress)
                                        .ConnectAsync(uartConnection, ct);
            }, 3, PhysicalConnectionSettings.DefaultBeforeBaudRateSwitchDelay, cancellationToken);

            dlmsStack.Llc = LlcBuilder.CreateChannel(dlmsStack.Hdlc);

            var securityMaterial = new DlmsNoneSecurityMaterial(Units11291.SystemTitle.InstallerMaintainer);

            dlmsStack.Dlms = await new DlmsBuilder.NoSecurity()
            {
                Conformance = DlmsConformance.Get,
                Nuance = DlmsNuance.OmitHlsServerAuth,
                TxMaxPDUSize = ushort.MaxValue,
                TimeoutMS = ResponseTimeout.ToUIntMilliseconds()
            }
            .ConnectAsync(dlmsStack.Llc, securityMaterial, cancellationToken);

            return dlmsStack;
        }
    }
}
#endif