using System;
using System.Diagnostics;
using System.Threading.Tasks;
using Tsm.Comm;
using Tsm.Hdlc;
using Tsm.Iec;
using Tsm.Iec.Mode;
using Tsm.Iec.ModeProtocol;
using Xunit;

namespace TammMobile.Tests.Core.Devices.Metersit
{
    public class IECMetersitNBIoTTester : DeviceTester
    {
        public IECMetersitNBIoTTester()
            : base(portName: AltTeamWareComPortName,
                   keyT: null,
                   keyC: null,
                   password: "0000",
                   passwordTypeId: '1',
                   openTimeout: TimeSpan.FromSeconds(60),
                   responseTimeout: TimeSpan.FromSeconds(60),
                   closeTimeout: TimeSpan.FromSeconds(60))
        {
        }


        [Fact]
        public async Task IecReadTestAsync()
        {
            using (var cts = BuildTimedCancellationTokenSource())
            {
                IProgrammingMode modeC = await IecSwitchCTestAsync();

                string result = await modeC.ReadAsync("3002()", '1', cts.Token);
                string result1 = await modeC.ReadAsync("4000()", '1', cts.Token);
                string result2 = await modeC.ReadAsync("7001()", '1', cts.Token);
                string result3 = await modeC.ReadAsync("3001()", '1', cts.Token);
                string result4 = await modeC.ReadAsync("6()", '1', cts.Token);
                string result5 = await modeC.ReadAsync("7()", '1', cts.Token);
                string result6 = await modeC.ReadAsync("2000()", '1', cts.Token);
                string result7 = await modeC.ReadAsync("2005()", '1', cts.Token);
                string result8 = await modeC.ReadAsync("4()", '1', cts.Token);

                foreach (var layer in ((ModeCProgrammingProtocol)modeC).ProtocolStack)
                    await layer.DisposeAsync();
            }
        }

        [Fact]
        public async Task IecWriteTestAsync()
        {
            using (var cts = BuildTimedCancellationTokenSource())
            {
                IProgrammingMode modeC = await IecSwitchCTestAsync();

                await modeC.WriteAsync("3001(01234567890123)", '1', cts.Token);
                string res = await modeC.ReadAsync("3001()", '1', cts.Token);

                foreach (var layer in ((ModeCProgrammingProtocol)modeC).ProtocolStack)
                    await layer.DisposeAsync();

                Assert.Equal("01234567890123", res.Substring(5, "01234567890123".Length));
            }
        }

        private async Task<IecChannel> IecIdentificationTestAsync()
        {
            using (var cts = BuildTimedCancellationTokenSource())
            {
                ICommDevice cd = await GetCommPortAsync(cts.Token).ConfigureAwait(false); ;

                try
                {
                    IUartConnection uc = await cd.OpenAsync(OpenTimeout, CloseTimeout, cts.Token).ConfigureAwait(false); ;

                    await uc.ChangeUARTModeAsync(9600, 8, Parity.None, StopBits.One, false, cts.Token).ConfigureAwait(false); ;

                    IecChannel Iec = await new IecBuilder()
                    {
                        RxMaxPDUSize = uint.MaxValue,
                        ResponseTimeout = TimeSpan.FromSeconds(10),
                        WakeupTimeout = TimeSpan.FromSeconds(10),
                        InterCharacterTimeout = TimeSpan.Zero,
                        SendBreakOnDisconnect = true, //if break is sent at the end of communication, the meter closes the
                                                      //optical port so for the next communication it is needed to re-open the optical port through the button
                        ConnectPrologue = IecConnectPrologue.BreakCommand,
                        UseBreakCommandWithSTX = true
                    }
                    .ConnectAsync(uc, cts.Token)
                    .ConfigureAwait(false);

                    return Iec;
                }
                catch (Exception ex)
                {
                    Debug.WriteLine(ex);

                    throw;
                }
            }
        }

        private async Task<IProgrammingMode> IecSwitchCTestAsync()
        {
            using (var cts = BuildTimedCancellationTokenSource())
            {
                IecChannel Iec = null;
                try
                {
                    Iec = await IecIdentificationTestAsync().ConfigureAwait(false); 

                    ModeCProgrammingBuilder ModC = new ModeCProgrammingBuilder()
                    {
                        SendSwitch = false,
                        SendAuthentication = false
                    };

                    IProgrammingMode c = await ModC.EnterModeAsync(Iec, cts.Token).ConfigureAwait(false);

                    return c;
                }
                catch (Exception ex)
                {
                    Debug.WriteLine(ex);

                    throw;
                }
            }
        }
    }
}
