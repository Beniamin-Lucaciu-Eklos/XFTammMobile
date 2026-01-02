//using System;
//using System.Collections.Generic;
//using System.Linq;
//using System.Text;
//using System.Threading.Tasks;
//using Tsm.Iec.Authentication;
//using Tsm.Iec.Mode;
//using Tsm.Iec;
//using Xunit;
//using Tsm.Comm;
//using Tsm.Iec.ModeProtocol;

//namespace Test.Functional.Metersit
//{
//    public class MetersitIecTest : BaseTest
//    {
//        [Fact]
//        public async Task<IecChannel> IecIdentificationTestAsync()
//        {
//            using (var cts = BuildTimedCancellationTokenSource())
//            {
//                ICommDevice cd = await ObtainCommDeviceAsync(cts.Token);

//                try
//                {
//                    IUartConnection uc = await cd.OpenAsync(DefaultOpenTimeout, DefaultCloseTimeout, cts.Token);

//                    await uc.ChangeUARTModeAsync(9600, 8, Parity.None, StopBits.One, false, cts.Token);

//                    IecChannel Iec = await new IecBuilder()
//                    {
//                        RxMaxPDUSize = uint.MaxValue,
//                        ResponseTimeout = TimeSpan.FromSeconds(10),
//                        WakeupTimeout = TimeSpan.FromSeconds(10),
//                        InterCharacterTimeout = TimeSpan.Zero,
//                        SendBreakOnDisconnect = true, //if break is sent at the end of communication, the meter closes the
//                                                      //optical port so for the next communication it is needed to re-open the optical port through the button
//                        ConnectPrologue = IecConnectPrologue.BreakCommand,
//                        UseBreakCommandWithSTX = true
//                    }.ConnectAsync(uc, cts.Token);

//                    Assert.NotNull(Iec);

//                    return Iec;
//                }
//                catch (Exception ex)
//                {
//                    _ = ex;
//                    throw;
//                }
//            }
//        }

//        [Fact]
//        public async Task<IProgrammingMode> IecSwitchCTestAsync()
//        {
//            using (var cts = BuildTimedCancellationTokenSource())
//            {
//                IecChannel Iec = null;
//                try
//                {
//                    Iec = await IecIdentificationTestAsync();

//                    ModeCProgrammingBuilder ModC = new ModeCProgrammingBuilder()
//                    {
//                        SendSwitch = false,
//                        SendAuthentication = false,
//                        InterCommandDelay = TimeSpan.FromMilliseconds(500)
//                    };

//                    IProgrammingMode c = await ModC.EnterModeAsync(Iec, cts.Token);

//                    Assert.NotNull(c);

//                    return c;
//                }
//                catch (Exception ex)
//                {
//                    _ = ex;
//                    throw;
//                }
//            }
//        }

//        [Fact]
//        public async Task IecReadTestAsync()
//        {
//            using (var cts = BuildTimedCancellationTokenSource())
//            {
//                IProgrammingMode modeC = await IecSwitchCTestAsync();

//                string result = await modeC.ReadAsync("3002()", '1', cts.Token);
//                string result1 = await modeC.ReadAsync("4000()", '1', cts.Token);
//                string result2 = await modeC.ReadAsync("7001()", '1', cts.Token);
//                string result3 = await modeC.ReadAsync("3001()", '1', cts.Token);
//                string result4 = await modeC.ReadAsync("6()", '1', cts.Token);
//                string result5 = await modeC.ReadAsync("7()", '1', cts.Token);
//                string result6 = await modeC.ReadAsync("2000()", '1', cts.Token);
//                string result7 = await modeC.ReadAsync("2005()", '1', cts.Token);
//                string result8 = await modeC.ReadAsync("4()", '1', cts.Token);

//                foreach (var layer in ((ModeCProgrammingProtocol)modeC).ProtocolStack)
//                    await layer.DisposeAsync();
//            }
//        }

//        [Fact]
//        public async Task IecMultipleReadTestAsync()
//        {
//            using (var cts = BuildTimedCancellationTokenSource())
//            {
//                IProgrammingMode modeC = await IecSwitchCTestAsync();

//                string CIAO = await modeC.ReadAsync("4200()", '1', cts.Token);
//                string CIAO2 = await modeC.ReadAsync("4201()", '1', cts.Token);
//                string CIAO3 = await modeC.ReadAsync("4202()", '1', cts.Token);
//                string CIAO4 = await modeC.ReadAsync("4203()", '1', cts.Token);
//                string CIAO5 = await modeC.ReadAsync("4204()", '1', cts.Token);
//                string CIAO6 = await modeC.ReadAsync("4205()", '1', cts.Token);
//                string CIAO7 = await modeC.ReadAsync("4206()", '1', cts.Token);
//                string CIAO8 = await modeC.ReadAsync("4207()", '1', cts.Token);
//                string CIAO9 = await modeC.ReadAsync("4208()", '1', cts.Token);
//                string CIAO10 = await modeC.ReadAsync("4209()", '1', cts.Token);

//                string pippo = await modeC.ReadAsync("7602()", '1', cts.Token);
//                string pippo1 = await modeC.ReadAsync("7603()", '1', cts.Token);
//                string pippo2 = await modeC.ReadAsync("7604()", '1', cts.Token);
//                string pippo3 = await modeC.ReadAsync("7605()", '1', cts.Token);

//                string pippo4 = await modeC.ReadAsync("7702()", '1', cts.Token);
//                string pippo5 = await modeC.ReadAsync("7703()", '1', cts.Token);
//                string pippo6 = await modeC.ReadAsync("7704()", '1', cts.Token);
//                string pippo7 = await modeC.ReadAsync("7705()", '1', cts.Token);

//                string pippo8 = await modeC.ReadAsync("7802()", '1', cts.Token);
//                string pippo9 = await modeC.ReadAsync("7803()", '1', cts.Token);
//                string pippo10 = await modeC.ReadAsync("7804()", '1', cts.Token);
//                string pippo11 = await modeC.ReadAsync("7805()", '1', cts.Token);

//                string pippo12 = await modeC.ReadAsync("7902()", '1', cts.Token);
//                string pippo13 = await modeC.ReadAsync("7903()", '1', cts.Token);
//                string pippo14 = await modeC.ReadAsync("7904()", '1', cts.Token);
//                string pippo15 = await modeC.ReadAsync("7905()", '1', cts.Token);

//                string pippo16 = await modeC.ReadAsync("7613()", '1', cts.Token);

//                string pippo17 = await modeC.ReadAsync("7713()", '1', cts.Token);

//                string pippo18 = await modeC.ReadAsync("7913()", '1', cts.Token);

//                string pippo19 = await modeC.ReadAsync("7813()", '1', cts.Token);

//                string pippo20 = await modeC.ReadAsync("6()", '1', cts.Token);
//                string pippo21 = await modeC.ReadAsync("7()", '1', cts.Token);

//                string pippo22 = await modeC.ReadAsync("9001()", '1', cts.Token);

//                string pippo23 = await modeC.ReadAsync("4002()", '1', cts.Token);

//                string pippo24 = await modeC.ReadAsync("4240()", '1', cts.Token);

//                string pippo25 = await modeC.ReadAsync("4210()", '1', cts.Token);
//                string pippo26 = await modeC.ReadAsync("4211()", '1', cts.Token);

//                string pippo27 = await modeC.ReadAsync("4220()", '1', cts.Token);
//                string pippo28 = await modeC.ReadAsync("4221()", '1', cts.Token);

//                string result = await modeC.ReadAsync("4230()", '1', cts.Token);
//                string result1 = await modeC.ReadAsync("4231()", '1', cts.Token);
//                string result2 = await modeC.ReadAsync("4232()", '1', cts.Token);
//                string result3 = await modeC.ReadAsync("4233()", '1', cts.Token);
//                string result4 = await modeC.ReadAsync("4234()", '1', cts.Token);
//                string result5 = await modeC.ReadAsync("4235()", '1', cts.Token);
//                string result6 = await modeC.ReadAsync("4236()", '1', cts.Token);
//                string result7 = await modeC.ReadAsync("4237()", '1', cts.Token);
//                string result8 = await modeC.ReadAsync("4238()", '1', cts.Token);
//                string result9 = await modeC.ReadAsync("4239()", '1', cts.Token);

//                foreach (var layer in ((ModeCProgrammingProtocol)modeC).ProtocolStack)
//                    await layer.DisposeAsync();
//            }
//        }

//        [Fact]
//        public async Task IecMultipleWriteTestAsync()
//        {
//            using (var cts = BuildTimedCancellationTokenSource())
//            {
//                IProgrammingMode modeC = await IecSwitchCTestAsync();

//                await modeC.WriteAsync("4200(nbiot.estracom.d)", '1', cts.Token);
//                await modeC.WriteAsync("4201(ynamic)", '1', cts.Token);

//                await modeC.WriteAsync("4210()", '1', cts.Token);

//                await modeC.WriteAsync("4220()", '1', cts.Token);

//                await modeC.WriteAsync("4230(192.168.1.5)", '1', cts.Token);

//                await modeC.WriteAsync("4250(5011)", '1', cts.Token);

//                await modeC.WriteAsync("4240()", '1', cts.Token);

//                await modeC.WriteAsync("4260(3600)", '1', cts.Token);

//                DateTime dt2010 = new DateTime(2010, 1, 1);
//                TimeSpan daysSince2010 = DateTime.Now - dt2010;
//                int totalDays = (int)daysSince2010.TotalDays;

//                TimeSpan sinceMidnight = DateTime.Now - DateTime.Today;
//                int secs = (int)sinceMidnight.TotalSeconds;

//                await modeC.WriteAsync($"7({totalDays})", '1', cts.Token);
//                await modeC.WriteAsync($"6({secs})", '1', cts.Token);

//                foreach (var layer in ((ModeCProgrammingProtocol)modeC).ProtocolStack)
//                    await layer.DisposeAsync();
//            }
//        }

//        [Fact]
//        public async Task IecWriteTestAsync()
//        {
//            using (var cts = BuildTimedCancellationTokenSource())
//            {
//                IProgrammingMode modeC = await IecSwitchCTestAsync();

//                await modeC.WriteAsync("3001(01234567890123)", '1', cts.Token);
//                string res = await modeC.ReadAsync("3001()", '1', cts.Token);

//                foreach (var layer in ((ModeCProgrammingProtocol)modeC).ProtocolStack)
//                    await layer.DisposeAsync();

//                Assert.Equal("01234567890123", res.Substring(5, "01234567890123".Length));
//            }
//        }
//    }
//}