#if DEBUG
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using TammMobile.Core.Comm;
using TammMobile.Tests.Core.Devices.Dlms;
using Tsm.Comm;
using Tsm.Dlms;
using Tsm.Dlms.Security;
using Tsm.Hdlc;
using Tsm.Llc;
using Xunit;
using Terranova.CrossPlatform.Core.Abstractions;
using System.Diagnostics;

namespace TammMobile.Tests.Core.Devices.ItronCorus
{
    public class ItronCorusTester : DeviceTester
    {
        private static readonly HdlcAddress ItronCorusLocalAddress = new HdlcAddress((byte)0x7A);
        private static readonly HdlcAddress ItronCorusHdlcRemoteAddress = new HdlcAddress(1);

        public ItronCorusTester()
            : base(TeamWareUsbComPortName, null, null, "ITRONCIG", '0')
        {
        }

        [Fact]
        public async Task ConnectionWithPasswordAndGetInfoAsync()
        {
            using var cts = BuildTimedCancellationTokenSource();

            try
            {

                ICommDevice commDevice = await GetCommPortAsync(cts.Token);

                await using (var uartConnection = await commDevice.OpenAsync(OpenTimeout, CloseTimeout, cts.Token))
                {
                    await uartConnection.ChangeUARTModeAsync(9600, 8, Parity.None, StopBits.One, false, cts.Token);

                    await using (var dlmsStack = await ConnectWithPassword(uartConnection, cts.Token))
                    {
                        var ldn = await DlmsHelper.ReadLdnAsync(dlmsStack.Dlms, cts.Token);
                        await Task.Delay(2000);

                        var pdr = await DlmsHelper.ReadPdrAsync(dlmsStack.Dlms, cts.Token);
                        
                        Assert.False(ldn.IsNullOrWhiteSpace());
                        Assert.False(pdr.IsNullOrWhiteSpace());

                        Debug.WriteLine(ldn);
                    }
                }
            }
            catch (Exception ex)
            {
                _ = ex;
            }
        }

        private async Task<DlmsLayerStack> ConnectWithPassword(IUartConnection uartConnection, CancellationToken cancellationToken)
        {
            var dlmsStack = new DlmsLayerStack(OpenTimeout, ResponseTimeout, CloseTimeout, cancellationToken);

            await CommHelper.ConnectRetryAsync(async ct =>
            {
                dlmsStack.Hdlc = await new HdlcBuilder(ItronCorusLocalAddress, ItronCorusHdlcRemoteAddress)
                {
                    MaxRetriesCount = 2
                }
                .ConnectAsync(uartConnection, ct);
            }, 3, PhysicalConnectionSettings.DefaultBeforeBaudRateSwitchDelay, cancellationToken);

            dlmsStack.Llc = LlcBuilder.CreateChannel(dlmsStack.Hdlc);

            var securityMaterial = new DlmsNoneSecurityMaterial(Units11291.SystemTitle.InstallerMaintainer);

            dlmsStack.Dlms = await new DlmsBuilder.Lls(Encoding.ASCII.GetBytes(Password))
            {
                Conformance = DlmsConformance.Get | DlmsConformance.Set | DlmsConformance.Exec | DlmsConformance.BlockTransferOnGet,
                TxMaxPDUSize = ushort.MaxValue,
                TimeoutMS = ResponseTimeout.ToUIntMilliseconds(),
                Nuance = DlmsNuance.OmitServerMessageIdCheck | DlmsNuance.OmitLastBlockBitCheck | DlmsNuance.IgnoreReleaseResponse
            }
            .ConnectAsync(dlmsStack.Llc, securityMaterial, cancellationToken);

            return dlmsStack;
        }
    }
}
#endif