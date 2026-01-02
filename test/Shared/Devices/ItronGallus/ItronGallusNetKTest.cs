using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using TammMobile.Comm.Dlms;
using Tsm;
using Tsm.Comm;
using Tsm.Dlms;
using Tsm.Dlms.Security;
using Tsm.Dlms.Type;
using Tsm.Hdlc;
using Tsm.Llc;
using Xunit;

namespace Test.Functional.Itron
{
    //public class ItronGallusNetKTest : BaseTest
    //{
    //    private static readonly HdlcAddress ItronGallusNetKHdlcRemoteAddress = new HdlcAddress(1);

    //    public struct DLMSRemoteHLSData
    //    {
    //        public byte[] Ldn;
    //        public uint ImFC;
    //        public uint MgFC;
    //    }

    //    private static readonly DlmsAttributeDescriptor DlmsAttribLdn = new DlmsAttributeDescriptor(1, 2, 0, 0, 42, 0, 0, 255);
    //    private static readonly DlmsAttributeDescriptor DlmsAttrIMFC = new DlmsAttributeDescriptor(1, 2, 0, 0, 43, 1, 3, 255);
    //    private static readonly DlmsAttributeDescriptor DlmsAttrMgmtFCOffline = new DlmsAttributeDescriptor(1, 2, 0, 1, 43, 1, 1, 255);
    //    private static readonly DlmsAttributeDescriptor DlmsRedeliveryPoint = new DlmsAttributeDescriptor(1, 2, 0, 0, 96, 1, 10, 255);
    //    private static readonly DlmsAttributeDescriptor DlmsClock = new DlmsAttributeDescriptor(8, 2, 0, 0, 1, 0, 0, 255);
    //    private static readonly DlmsAttributeDescriptor DlmsClockDaylightSavingsEnabled = new DlmsAttributeDescriptor(8, 8, 0, 0, 1, 0, 0, 255);
    //    private static readonly DlmsAttributeDescriptor DlmsGlobalScriptEnableIMAssoc = new DlmsAttributeDescriptor(9, 1, 0, 0, 10, 0, 0, 255);
    //    private static readonly DlmsAttributeDescriptor DlmsImageBlockSize = new DlmsAttributeDescriptor(18, 2, 0, 0, 44, 0, 0, 255);
    //    private static readonly DlmsAttributeDescriptor DlmsImageFirstNotTransferredBlock = new DlmsAttributeDescriptor(18, 4, 0, 0, 44, 0, 0, 255);
    //    private static readonly DlmsAttributeDescriptor DlmsImageTransferEnabled = new DlmsAttributeDescriptor(18, 5, 0, 0, 44, 0, 0, 255);
    //    private static readonly DlmsAttributeDescriptor DlmsImageTransferStatus = new DlmsAttributeDescriptor(18, 6, 0, 0, 44, 0, 0, 255);
    //    private static readonly DlmsAttributeDescriptor DlmsImageImageToActivateInfo = new DlmsAttributeDescriptor(18, 7, 0, 0, 44, 0, 0, 255);
    //    private static readonly DlmsAttributeDescriptor DlmsImageTransferInitiate = new DlmsAttributeDescriptor(18, 1, 0, 0, 44, 0, 0, 255);
    //    private static readonly DlmsAttributeDescriptor DlmsImageBlockTransfer = new DlmsAttributeDescriptor(18, 2, 0, 0, 44, 0, 0, 255);
    //    private static readonly DlmsAttributeDescriptor DlmsBufferDailyEvent = new DlmsAttributeDescriptor(7, 2, 7, 0, 99, 99, 3, 255);
    //    private static readonly DlmsAttributeDescriptor DlmsMetrologicalFWVersion = new DlmsAttributeDescriptor(1, 2, 7, 0, 0, 2, 1, 255);
    //    private static readonly DlmsAttributeDescriptor DlmsNonMetrologicalFWVersion = new DlmsAttributeDescriptor(1, 2, 7, 1, 0, 2, 1, 255);
    //    private static readonly DlmsAttributeDescriptor DlmsPushSchedulerOnClosedValve = new DlmsAttributeDescriptor(22, 4, 0, 1, 15, 0, 4, 255);
    //    private static readonly DlmsAttributeDescriptor DlmsPushSchedulerOnOpenedAndClosedValve = new DlmsAttributeDescriptor(22, 4, 0, 2, 15, 0, 4, 255);
    //    private static readonly DlmsAttributeDescriptor DlmsPushSchedulerOnOrphanStataValve = new DlmsAttributeDescriptor(22, 4, 0, 4, 15, 0, 4, 255);

    //    //Test connessione in pubblica 
    //    [Fact]
    //    public async Task PublicConnectionTestAsync()
    //    {
    //        DlmsChannel dlms = null;
    //        try
    //        {
    //            using (var cts = BuildTimedCancellationTokenSource())
    //            {
    //                ICommDevice cd = await ObtainCommDeviceAsync(cts.Token);

    //                //_ = Task.Run(() => Task.Delay(10000).ContinueWith(antecedent => cts.Cancel()));

    //                var uc = await cd.OpenAsync(DefaultOpenTimeout, DefaultCloseTimeout, cts.Token);
    //                await using (uc)
    //                {
    //                    await uc.ChangeUARTModeAsync(9600, 8, Parity.None, StopBits.One, false, cts.Token);

    //                    HdlcChannel hdlc;
    //                    HdlcBuilder hdlcBuilder = new HdlcBuilder(new HdlcAddress((byte)ClientId.Public), ItronGallusNetKHdlcRemoteAddress);
    //                    while (true)
    //                    {
    //                        try
    //                        {
    //                            hdlc = await hdlcBuilder.ConnectAsync(uc, cts.Token);
    //                            break;
    //                        }
    //                        catch (Exception ex)
    //                        {
    //                            /* Retry because the meter couldn't be ready. */
    //                            TsmFactory.Logger.Debug("HDLC Builder: the meter couldn't be ready, retry...");
    //                            TsmFactory.Logger.Debug(ex);
    //                            Thread.Sleep(500);
    //                        }
    //                    }

    //                    TsmFactory.Logger.Debug("HDLC Builder: OK!");

    //                    await using (hdlc)
    //                    {
    //                        var llc = LlcBuilder.CreateChannel(hdlc);

    //                        DlmsNoneSecurityMaterial secMat = new DlmsNoneSecurityMaterial(Units11291.SystemTitle.InstallerMaintainer);
    //                        dlms = await new DlmsBuilder.NoSecurity()
    //                        {
    //                            Conformance = DlmsConformance.Get | DlmsConformance.Select | DlmsConformance.MultipleReferences,
    //                            TxMaxPDUSize = ushort.MaxValue,
    //                            TimeoutMS = (uint)DefaultOpenTimeout.TotalMilliseconds
    //                        }
    //                        .ConnectAsync(llc, secMat, cts.Token);

    //                        await using (dlms)
    //                        {
    //                        }
    //                    }
    //                }
    //            }
    //        }
    //        catch (Exception ex)
    //        {
    //            Assert.False(true, ex.Message);
    //        }

    //        TsmFactory.Logger.Debug("...Public Connection SUCCESS!");
    //    }

    //    public async Task<DLMSRemoteHLSData> PublicConnectionWithGetTestAsync()
    //    {
    //        using (var cts = BuildTimedCancellationTokenSource())
    //        {
    //            ICommDevice cd = await ObtainCommDeviceAsync(cts.Token);
    //            DLMSRemoteHLSData data;

    //            TsmFactory.Logger.Debug("Public Connection: Device Open Async IN");
    //            var uc = await cd.OpenAsync(DefaultOpenTimeout, DefaultCloseTimeout, cts.Token);
    //            TsmFactory.Logger.Debug("Public Connection: Device Open Async OUT");
    //            await using (uc)
    //            {
    //                await uc.ChangeUARTModeAsync(9600, 8, Parity.None, StopBits.One, false, cts.Token);
    //                HdlcChannel hdlc;
    //                HdlcBuilder hdlcBuilder = new HdlcBuilder(new HdlcAddress((byte)ClientId.Public), ItronGallusNetKHdlcRemoteAddress);
    //                while (true)
    //                {
    //                    try
    //                    {
    //                        hdlc = await hdlcBuilder.ConnectAsync(uc, cts.Token);
    //                        break;
    //                    }
    //                    catch (Exception ex)
    //                    {
    //                        /* Retry because the meter couldn't be ready. */
    //                        TsmFactory.Logger.Debug("HDLC Builder: the meter couldn't be ready, retry...");
    //                        TsmFactory.Logger.Debug(ex);
    //                        Thread.Sleep(500);
    //                    }
    //                }

    //                TsmFactory.Logger.Debug("HDLC Builder: OK!");

    //                await using (hdlc)
    //                {
    //                    var llc = LlcBuilder.CreateChannel(hdlc);

    //                    await using (llc)
    //                    {
    //                        var dlms = await new DlmsBuilder.NoSecurity()
    //                        {
    //                            Conformance = DlmsConformance.Get | DlmsConformance.Select | DlmsConformance.MultipleReferences,
    //                            TxMaxPDUSize = ushort.MaxValue,
    //                            TimeoutMS = (uint)DefaultOpenTimeout.TotalMilliseconds
    //                        }.ConnectAsync(llc, new DlmsNoneSecurityMaterial(Units11291.SystemTitle.InstallerMaintainer), cts.Token);

    //                        await using (dlms)
    //                        {
    //                            DlmsData ldn = await dlms.GetAsync(DlmsAttribLdn, cts.Token);
    //                            DlmsData imfc = await dlms.GetAsync(DlmsAttrIMFC, cts.Token);
    //                            DlmsData mgfc = await dlms.GetAsync(DlmsAttrMgmtFCOffline, cts.Token);

    //                            data = new DLMSRemoteHLSData
    //                            {
    //                                Ldn = (byte[])ldn.Value,
    //                                ImFC = (uint)imfc.Value,
    //                                MgFC = (uint)mgfc.Value,
    //                            };

    //                            Assert.NotNull(data.Ldn);

    //                            TsmFactory.Logger.Debug("LDN (byte []): {0}", BitConverter.ToString(data.Ldn));
    //                            TsmFactory.Logger.Debug("LDN (string): {0}", Encoding.ASCII.GetString(data.Ldn));
    //                            TsmFactory.Logger.Debug("Sys Title (byte []): {0}", BitConverter.ToString(Units11291.SystemTitleFromLDN(data.Ldn)));
    //                            TsmFactory.Logger.Debug("Sys Title (string): {0}", Encoding.ASCII.GetString(Units11291.SystemTitleFromLDN(data.Ldn)));
    //                            TsmFactory.Logger.Debug("IM FC: {0}", data.ImFC.ToString());
    //                            TsmFactory.Logger.Debug("MG FC: {0}", data.MgFC.ToString());
    //                        }
    //                    }
    //                }
    //            }

    //            TsmFactory.Logger.Debug("...Public Connection with get LDN SUCCESS!");

    //            return data;
    //        }
    //    }

    //    [Theory]
    //    [InlineData(true)]
    //    public async Task PublicConnectionWithGetTestAsyncNTimes(bool IM)
    //    {
    //        int nTimes = 50;

    //        for (int i = 1; i <= nTimes; i++)
    //        {
    //            try
    //            {
    //                using (var cts = BuildTimedCancellationTokenSource())
    //                {
    //                    ICommDevice cd = await ObtainCommDeviceAsync(cts.Token);
    //                    DLMSRemoteHLSData data;

    //                    TsmFactory.Logger.Debug("Public Connection IN");
    //                    var uc = await cd.OpenAsync(DefaultOpenTimeout, DefaultCloseTimeout, cts.Token);

    //                    await using (uc)
    //                    {
    //                        await uc.ChangeUARTModeAsync(9600, 8, Parity.None, StopBits.One, false, cts.Token);

    //                        HdlcChannel hdlc;
    //                        HdlcBuilder hdlcBuilder = new HdlcBuilder(new HdlcAddress((byte)ClientId.Public), ItronGallusNetKHdlcRemoteAddress);
    //                        while (true)
    //                        {
    //                            try
    //                            {
    //                                hdlc = await hdlcBuilder.ConnectAsync(uc, cts.Token);
    //                                break;
    //                            }
    //                            catch (Exception ex)
    //                            {
    //                                /* Retry because the meter couldn't be ready. */
    //                                TsmFactory.Logger.Debug("HDLC Builder: the meter couldn't be ready, retry...");
    //                                TsmFactory.Logger.Debug(ex);
    //                                Thread.Sleep(500);
    //                            }
    //                        }

    //                        await using (hdlc)
    //                        {
    //                            var llc = LlcBuilder.CreateChannel(hdlc);

    //                            await using (llc)
    //                            {
    //                                var dlms = await new DlmsBuilder.NoSecurity()
    //                                {
    //                                    Conformance = DlmsConformance.Get | DlmsConformance.Select | DlmsConformance.MultipleReferences,
    //                                    TxMaxPDUSize = ushort.MaxValue,
    //                                    TimeoutMS = (uint)DefaultOpenTimeout.TotalMilliseconds
    //                                }.ConnectAsync(llc, new DlmsNoneSecurityMaterial(Units11291.SystemTitle.InstallerMaintainer), cts.Token);

    //                                await using (dlms)
    //                                {
    //                                    DlmsData ldn = await dlms.GetAsync(DlmsAttribLdn, cts.Token);
    //                                    DlmsData imfc = await dlms.GetAsync(DlmsAttrIMFC, cts.Token);
    //                                    DlmsData mgfc = await dlms.GetAsync(DlmsAttrMgmtFCOffline, cts.Token);

    //                                    data = new DLMSRemoteHLSData
    //                                    {
    //                                        Ldn = (byte[])ldn.Value,
    //                                        ImFC = (uint)imfc.Value,
    //                                        MgFC = (uint)mgfc.Value
    //                                    };

    //                                    Assert.NotNull(data.Ldn);

    //                                    TsmFactory.Logger.Debug("LDN (byte []): {0}", BitConverter.ToString(data.Ldn));
    //                                    TsmFactory.Logger.Debug("LDN (string): {0}", Encoding.ASCII.GetString(data.Ldn));
    //                                    TsmFactory.Logger.Debug("Sys Title (byte []): {0}", BitConverter.ToString(Units11291.SystemTitleFromLDN(data.Ldn)));
    //                                    TsmFactory.Logger.Debug("Sys Title (string): {0}", Encoding.ASCII.GetString(Units11291.SystemTitleFromLDN(data.Ldn)));
    //                                }
    //                            }
    //                        }
    //                    }

    //                    TsmFactory.Logger.Debug("Public Connection OUT");
    //                }

    //                TsmFactory.Logger.Debug("...Public Connection number {0}/{1} SUCCESS!", i, nTimes);
    //            }
    //            catch (Exception ex)
    //            {
    //                TsmFactory.Logger.Debug("...Public Connection number {0}/{1} EXIT for ex: {2}", i, nTimes, ex.Message);
    //            }

    //            Thread.Sleep(2000);
    //        }

    //        TsmFactory.Logger.Debug("...Public connections {0} times SUCCESS!", nTimes);
    //    }

    //    public async Task<DlmsChannel> CreateMGConnectionAsync(CancellationToken cancellationToken)
    //    {
    //        ICommDevice cd = await ObtainCommDeviceAsync(cancellationToken);
    //        byte[] mgmtCryptoKey; //= new byte[] { 0x21, 0x3C, 0x70, 0xB3, 0xBA, 0x07, 0xE6, 0x49, 0x2C, 0x9A, 0x23, 0xD0, 0x4F, 0x9E, 0x84, 0x21 }; /* Management key for samgas SMGR034018033521*/
    //        DLMSRemoteHLSData data;
    //        DlmsChannel dlms;

    //        data = await PublicConnectionWithGetTestAsync();

    //        mgmtCryptoKey = await LookupMeterInfoAsync(data.Ldn, 2);

    //        var uc = await cd.OpenAsync(DefaultOpenTimeout, DefaultCloseTimeout, cancellationToken);
    //        await uc.ChangeUARTModeAsync(9600, 8, Parity.None, StopBits.One, false, cancellationToken);

    //        // Apre un canale MGMT
    //        HdlcChannel hdlc;
    //        HdlcBuilder hdlcBuilder = new HdlcBuilder(new HdlcAddress((byte)ClientId.Management), ItronGallusNetKHdlcRemoteAddress);
    //        while (true)
    //        {
    //            try
    //            {
    //                hdlc = await hdlcBuilder.ConnectAsync(uc, cancellationToken);
    //                break;
    //            }
    //            catch (Exception ex)
    //            {
    //                /* Retry because the meter couldn't be ready. */
    //                TsmFactory.Logger.Debug(ex);
    //                Thread.Sleep(500);
    //            }
    //        }

    //        var llc = LlcBuilder.CreateChannel(hdlc);

    //        TsmFactory.Logger.Debug("FC: " + data.MgFC.ToString());

    //        DlmsAesGcm128SecurityMaterial secMat = new DlmsAesGcm128SecurityMaterial(mgmtCryptoKey,
    //                                                                                 mgmtCryptoKey,
    //                                                                                 DlmsSecurityMaterialFlags.ShowKeyType,
    //                                                                                 Units11291.SystemTitle.Management,
    //                                                                                 Units11291.SystemTitleFromLDN(data.Ldn),
    //                                                                                 data.MgFC,
    //                                                                                 data.MgFC,
    //                                                                                 0,
    //                                                                                 DlmsSecuritySuiteFeatures.Authentication | DlmsSecuritySuiteFeatures.Encryption);

    //        TsmFactory.Logger.Debug("MG connection START");
    //        dlms = new DlmsBuilder.Hls()
    //        {
    //            Conformance = DlmsConformance.UNITsminimumRequirements,
    //            TxMaxPDUSize = ushort.MaxValue,
    //            TimeoutMS = (uint)DefaultOpenTimeout.TotalMilliseconds
    //        }
    //        .CreateChannel(llc, secMat, true);
    //        TsmFactory.Logger.Debug("MG connection END");

    //        //Reading test...
    //        DlmsData ldn = await dlms.GetAsync(DlmsAttribLdn, cancellationToken);
    //        DlmsData pdr = await dlms.GetAsync(DlmsRedeliveryPoint, cancellationToken);
    //        Assert.NotNull(ldn);
    //        Assert.NotNull(pdr);
    //        //End

    //        return dlms;
    //    }

    //    [Fact]
    //    public async Task MGConnectionAsync()
    //    {
    //        using (var cts = BuildTimedCancellationTokenSource())
    //        {
    //            var cnn = await CreateMGConnectionAsync(cts.Token);
    //            foreach (var layer in cnn.ProtocolStack)
    //            {
    //                await layer.DisposeAsync();
    //            }
    //        }
    //    }

    //    [Fact]
    //    public async Task MGConnectionAsyncNTimes()
    //    {
    //        uint nTimes = 50;

    //        for (int i = 1; i <= nTimes; i++)
    //        {
    //            using (var cts = BuildTimedCancellationTokenSource())
    //            {
    //                var cnn = await CreateMGConnectionAsync(cts.Token);
    //                foreach (var layer in cnn.ProtocolStack)
    //                {
    //                    await layer.DisposeAsync();
    //                }
    //            }

    //            TsmFactory.Logger.Debug("...MG connection number {0}/{1} SUCCESS!", i, nTimes);

    //            Thread.Sleep(2000);
    //        }

    //        TsmFactory.Logger.Debug("...MG {0} connections SUCCESS!", nTimes);
    //    }

    //    [Fact]
    //    public async Task TammMobileDLMSFlowTestAsync()
    //    {
    //        int maxRetries = 5;
    //        int milliSecondsBetweenConnections = 500;
    //        int N = 1;

    //        for (int n = 1; n <= N; n++)
    //        {
    //            try
    //            {
    //                using (var cts = BuildTimedCancellationTokenSource())
    //                {
    //                    /* Prima connessione Pubblica */
    //                    TsmFactory.Logger.Debug("PRIMA CONNESSIONE PUBBLICA");
    //                    //1.
    //                    ICommDevice cd = await ObtainCommDeviceAsync(ComPortName, null, TimeSpan.FromSeconds(2), cts.Token);
    //                    var comm = await cd.OpenAsync(DefaultOpenTimeout, DefaultCloseTimeout, cts.Token);
    //                    await comm.ChangeUARTModeAsync(9600, 8, Parity.None, StopBits.One, false, cts.Token);

    //                    //2.
    //                    HdlcChannel hdlcChannel = null;
    //                    HdlcBuilder hdlcBuilder = new HdlcBuilder(new HdlcAddress((byte)ClientId.Public), ItronGallusNetKHdlcRemoteAddress)
    //                    {
    //                        MaxRetriesCount = 2
    //                    };
    //                    for (int i = 1; i <= maxRetries; i++)
    //                    {
    //                        hdlcChannel = null;

    //                        try
    //                        {
    //                            TsmFactory.Logger.Debug("i: {0}", i.ToString());
    //                            hdlcChannel = await hdlcBuilder.ConnectAsync(comm, cts.Token);
    //                            break;
    //                        }
    //                        catch (Exception ex)
    //                        {
    //                            /* Retry because the meter couldn't be ready. */
    //                            TsmFactory.Logger.Debug("HDLC Builder: the meter couldn't be ready, retry...");
    //                            TsmFactory.Logger.Debug(ex);
    //                            Thread.Sleep(milliSecondsBetweenConnections);
    //                        }
    //                    }

    //                    LlcChannel llc = null;
    //                    if (hdlcChannel != null)
    //                        llc = LlcBuilder.CreateChannel(hdlcChannel);
    //                    else
    //                        throw new TsmFixupException("HDLC connection failed!");

    //                    var dlmsChannel = await new DlmsBuilder.NoSecurity()
    //                    {
    //                        Conformance = DlmsConformance.Get | DlmsConformance.Select | DlmsConformance.MultipleReferences,
    //                        TxMaxPDUSize = ushort.MaxValue
    //                    }
    //                    .ConnectAsync(llc, new DlmsNoneSecurityMaterial(Units11291.SystemTitle.InstallerMaintainer), cts.Token);

    //                    //3.
    //                    DlmsData ldn = await dlmsChannel.GetAsync(DlmsAttribLdn, cts.Token);
    //                    DlmsData imfc = await dlmsChannel.GetAsync(DlmsAttrIMFC, cts.Token);
    //                    DlmsData mgfc = await dlmsChannel.GetAsync(DlmsAttrMgmtFCOffline, cts.Token);
    //                    var data = new DLMSRemoteHLSData
    //                    {
    //                        Ldn = (byte[])ldn.Value,
    //                        ImFC = (uint)imfc.Value,
    //                        MgFC = (uint)mgfc.Value
    //                    };
    //                    Assert.NotNull(data.Ldn);
    //                    TsmFactory.Logger.Debug("LDN: {0}", Encoding.ASCII.GetString(data.Ldn));
    //                    TsmFactory.Logger.Debug("IM FC: {0}", data.ImFC.ToString());
    //                    TsmFactory.Logger.Debug("MG FC: {0}", data.MgFC.ToString());

    //                    //4.
    //                    await dlmsChannel.CloseAsync(DefaultCloseTimeout, cts.Token);
    //                    await hdlcChannel.CloseAsync(DefaultCloseTimeout, cts.Token);

    //                    //5.
    //                    //await comm.CloseAsync(Timeout.InfiniteTimeSpan, cts.Token);
    //                    await comm.CloseAsync(DefaultCloseTimeout, cts.Token);

    //                    /* Prima Connessione IM */
    //                    TsmFactory.Logger.Debug("PRIMA CONNESSIONE MG");
    //                    //6.
    //                    cd = await ObtainCommDeviceAsync(ComPortName, null, TimeSpan.FromSeconds(2), cts.Token);
    //                    comm = await cd.OpenAsync(DefaultOpenTimeout, DefaultCloseTimeout, cts.Token);
    //                    await comm.ChangeUARTModeAsync(9600, 8, Parity.None, StopBits.One, false, cts.Token);

    //                    //7.
    //                    byte[] mgmtKey = await LookupMeterInfoAsync(data.Ldn, 2);
    //                    hdlcChannel = null;
    //                    hdlcBuilder = new HdlcBuilder(new HdlcAddress((byte)Units11291.ClientId.Management), ItronGallusNetKHdlcRemoteAddress)
    //                    {
    //                        MaxRetriesCount = 2
    //                    };
    //                    for (int i = 1; i <= maxRetries; i++)
    //                    {
    //                        hdlcChannel = null;

    //                        try
    //                        {
    //                            TsmFactory.Logger.Debug("i: {0}", i.ToString());
    //                            hdlcChannel = await hdlcBuilder.ConnectAsync(comm, cts.Token);
    //                            break;
    //                        }
    //                        catch (Exception ex)
    //                        {
    //                            /* Retry because the meter couldn't be ready. */
    //                            TsmFactory.Logger.Debug("HDLC Builder: the meter couldn't be ready, retry...");
    //                            TsmFactory.Logger.Debug(ex);
    //                            Thread.Sleep(milliSecondsBetweenConnections);
    //                        }
    //                    }

    //                    llc = null;
    //                    if (hdlcChannel != null)
    //                        llc = LlcBuilder.CreateChannel(hdlcChannel);
    //                    else
    //                        throw new TsmFixupException("HDLC connection failed!");

    //                    DlmsAesGcm128SecurityMaterial secMat = new DlmsAesGcm128SecurityMaterial(mgmtKey,
    //                                                                                             mgmtKey,
    //                                                                                             DlmsSecurityMaterialFlags.ShowKeyType,
    //                                                                                             Units11291.SystemTitle.Management,
    //                                                                                             Units11291.SystemTitleFromLDN(data.Ldn),
    //                                                                                             data.MgFC,
    //                                                                                             data.MgFC,
    //                                                                                             0,
    //                                                                                             DlmsSecuritySuiteFeatures.Authentication | DlmsSecuritySuiteFeatures.Encryption);

    //                    dlmsChannel = new DlmsBuilder.Hls()
    //                    {
    //                        Conformance = DlmsConformance.UNITsminimumRequirements,
    //                        TxMaxPDUSize = ushort.MaxValue,
    //                        TimeoutMS = (uint)DefaultOpenTimeout.TotalMilliseconds
    //                    }
    //                    .CreateChannel(llc, secMat, true);

    //                    //8.
    //                    ldn = await dlmsChannel.GetAsync(DlmsAttribLdn, cts.Token);
    //                    mgfc = await dlmsChannel.GetAsync(DlmsAttrMgmtFCOffline, cts.Token);

    //                    data.Ldn = (byte[])ldn.Value;
    //                    data.MgFC = (uint)mgfc.Value;

    //                    var FwVer = await dlmsChannel.GetAsync(DlmsMetrologicalFWVersion, cts.Token);
    //                    var NmFwVer = await dlmsChannel.GetAsync(DlmsNonMetrologicalFWVersion, cts.Token);
    //                    Assert.NotNull(FwVer);
    //                    Assert.NotNull(NmFwVer);
    //                    byte[] bytes = (byte[])FwVer.Value;
    //                    var sFwVer = bytes[0];
    //                    TsmFactory.Logger.Debug("Metrological FW version: {0}", sFwVer);
    //                    bytes = (byte[])NmFwVer.Value;
    //                    var sNmFwVer = bytes[0];
    //                    TsmFactory.Logger.Debug("Non Metrological FW version: {0}", sNmFwVer);

    //                    //9.
    //                    await dlmsChannel.CloseAsync(DefaultCloseTimeout, cts.Token);
    //                    await hdlcChannel.CloseAsync(DefaultCloseTimeout, cts.Token);

    //                    //10.
    //                    await comm.CloseAsync(DefaultCloseTimeout, cts.Token);

    //                    /* Seconda connessione Pubblica */
    //                    TsmFactory.Logger.Debug("SECONDA CONNESSIONE PUBBLICA");
    //                    //11.
    //                    cd = await ObtainCommDeviceAsync(ComPortName, null, TimeSpan.FromSeconds(2), cts.Token);
    //                    comm = await cd.OpenAsync(DefaultOpenTimeout, DefaultCloseTimeout, cts.Token);
    //                    await comm.ChangeUARTModeAsync(9600, 8, Parity.None, StopBits.One, false, cts.Token);

    //                    //12.
    //                    hdlcChannel = null;
    //                    hdlcBuilder = new HdlcBuilder(new HdlcAddress((byte)ClientId.Public), ItronGallusNetKHdlcRemoteAddress)
    //                    {
    //                        MaxRetriesCount = 2
    //                    };
    //                    for (int i = 1; i <= maxRetries; i++)
    //                    {
    //                        hdlcChannel = null;

    //                        try
    //                        {
    //                            TsmFactory.Logger.Debug("i: {0}", i.ToString());
    //                            hdlcChannel = await hdlcBuilder.ConnectAsync(comm, cts.Token);
    //                            break;
    //                        }
    //                        catch (Exception ex)
    //                        {
    //                            /* Retry because the meter couldn't be ready. */
    //                            TsmFactory.Logger.Debug("HDLC Builder: the meter couldn't be ready, retry...");
    //                            TsmFactory.Logger.Debug(ex);
    //                            Thread.Sleep(milliSecondsBetweenConnections);
    //                        }
    //                    }

    //                    llc = null;
    //                    if (hdlcChannel != null)
    //                        llc = LlcBuilder.CreateChannel(hdlcChannel);
    //                    else
    //                        throw new TsmFixupException("HDLC connection failed!");

    //                    dlmsChannel = await new DlmsBuilder.NoSecurity()
    //                    {
    //                        Conformance = DlmsConformance.Get | DlmsConformance.Select | DlmsConformance.MultipleReferences,
    //                        TxMaxPDUSize = ushort.MaxValue
    //                    }
    //                    .ConnectAsync(llc, null, cts.Token);

    //                    //13.
    //                    ldn = await dlmsChannel.GetAsync(DlmsAttribLdn, cts.Token);
    //                    imfc = await dlmsChannel.GetAsync(DlmsAttrIMFC, cts.Token);
    //                    mgfc = await dlmsChannel.GetAsync(DlmsAttrMgmtFCOffline, cts.Token);
    //                    data = new DLMSRemoteHLSData
    //                    {
    //                        Ldn = (byte[])ldn.Value,
    //                        ImFC = (uint)imfc.Value,
    //                        MgFC = (uint)mgfc.Value
    //                    };
    //                    Assert.NotNull(data.Ldn);
    //                    TsmFactory.Logger.Debug("LDN: {0}", Encoding.ASCII.GetString(data.Ldn));
    //                    TsmFactory.Logger.Debug("IM FC: {0}", data.ImFC.ToString());
    //                    TsmFactory.Logger.Debug("MG FC: {0}", data.MgFC.ToString());

    //                    //14.
    //                    await dlmsChannel.CloseAsync(DefaultCloseTimeout, cts.Token);
    //                    await hdlcChannel.CloseAsync(DefaultCloseTimeout, cts.Token);

    //                    //15.
    //                    await comm.CloseAsync(DefaultCloseTimeout, cts.Token);

    //                    /* Seconda Connessione MG */
    //                    TsmFactory.Logger.Debug("SECONDA CONNESSIONE MG");
    //                    //16.
    //                    cd = await ObtainCommDeviceAsync(ComPortName, null, TimeSpan.FromSeconds(2), cts.Token);
    //                    comm = await cd.OpenAsync(DefaultOpenTimeout, DefaultCloseTimeout, cts.Token);
    //                    await comm.ChangeUARTModeAsync(9600, 8, Parity.None, StopBits.One, false, cts.Token);

    //                    //17.
    //                    mgmtKey = await LookupMeterInfoAsync(data.Ldn, 2);
    //                    hdlcChannel = null;
    //                    hdlcBuilder = new HdlcBuilder(new HdlcAddress((byte)Units11291.ClientId.Management), ItronGallusNetKHdlcRemoteAddress)
    //                    {
    //                        MaxRetriesCount = 2
    //                    };
    //                    for (int i = 1; i <= maxRetries; i++)
    //                    {
    //                        hdlcChannel = null;

    //                        try
    //                        {
    //                            TsmFactory.Logger.Debug("i: {0}", i.ToString());
    //                            hdlcChannel = await hdlcBuilder.ConnectAsync(comm, cts.Token);
    //                            break;
    //                        }
    //                        catch (Exception ex)
    //                        {
    //                            /* Retry because the meter couldn't be ready. */
    //                            TsmFactory.Logger.Debug("HDLC Builder: the meter couldn't be ready, retry...");
    //                            TsmFactory.Logger.Debug(ex);
    //                            Thread.Sleep(milliSecondsBetweenConnections);
    //                        }
    //                    }

    //                    llc = null;
    //                    if (hdlcChannel != null)
    //                        llc = LlcBuilder.CreateChannel(hdlcChannel);
    //                    else
    //                        throw new TsmFixupException("HDLC connection failed!");

    //                    secMat = new DlmsAesGcm128SecurityMaterial(mgmtKey,
    //                                                               mgmtKey,
    //                                                               DlmsSecurityMaterialFlags.ShowKeyType,
    //                                                               Units11291.SystemTitle.Management,
    //                                                               Units11291.SystemTitleFromLDN(data.Ldn),
    //                                                               data.MgFC,
    //                                                               data.MgFC,
    //                                                               0,
    //                                                               DlmsSecuritySuiteFeatures.Encryption |
    //                                                               DlmsSecuritySuiteFeatures.Authentication);

    //                    dlmsChannel = new DlmsBuilder.Hls()
    //                    {
    //                        Conformance = DlmsConformance.UNITsminimumRequirements,
    //                        TxMaxPDUSize = ushort.MaxValue,
    //                        TimeoutMS = (uint)DefaultOpenTimeout.TotalMilliseconds
    //                    }.CreateChannel(llc, secMat, true);

    //                    //18 e 19
    //                    ldn = await dlmsChannel.GetAsync(DlmsAttribLdn, cts.Token);
    //                    mgfc = await dlmsChannel.GetAsync(DlmsAttrMgmtFCOffline, cts.Token);

    //                    data.Ldn = (byte[])ldn.Value;
    //                    data.MgFC = (uint)mgfc.Value;

    //                    DlmsData res = await dlmsChannel.GetAsync(DlmsClock, cts.Token);
    //                    DlmsOctetString clockOctStrGet = new DlmsOctetString((byte[])res.Value);
    //                    DlmsData meterPointId = await dlmsChannel.GetAsync(DlmsRedeliveryPoint, cts.Token);
    //                    Assert.NotNull(clockOctStrGet);
    //                    Assert.NotNull(meterPointId);
    //                    TsmFactory.Logger.Debug("Clock: {0}", clockOctStrGet.Value.ToString());
    //                    TsmFactory.Logger.Debug("PDR: {0}", meterPointId.Value);

    //                    //20.
    //                    await dlmsChannel.CloseAsync(DefaultCloseTimeout, cts.Token);
    //                    await hdlcChannel.CloseAsync(DefaultCloseTimeout, cts.Token);

    //                    //21.
    //                    await comm.CloseAsync(DefaultCloseTimeout, cts.Token);
    //                }

    //                TsmFactory.Logger.Debug("Full connection test number {0}/{1} SUCCESS!", n, N);

    //                Thread.Sleep(2000);
    //            }
    //            catch (Exception ex)
    //            {
    //                _ = ex;
    //                throw;
    //            }
    //        }
    //    }

    //    [Fact]
    //    public async Task SetPDRTestAsync()
    //    {
    //        using (var cts = BuildTimedCancellationTokenSource())
    //        {
    //            DlmsChannel dlmsChannel = null;
    //            try
    //            {
    //                dlmsChannel = await CreateMGConnectionAsync(cts.Token);

    //                string pdr = "00000000000000";
    //                DlmsData inputData = new DlmsVisibleString(pdr);
    //                await dlmsChannel.SetAsync(DlmsRedeliveryPoint, inputData, cts.Token);

    //                DlmsData res = await dlmsChannel.GetAsync(DlmsRedeliveryPoint, cts.Token);

    //                TsmFactory.Logger.Debug((string)res.Value);

    //                Assert.Equal(pdr, res.Value);
    //            }
    //            catch (Exception ex)
    //            {
    //                _ = ex;
    //                throw;
    //            }
    //            finally
    //            {
    //                if (dlmsChannel != null)
    //                {
    //                    foreach (var layer in dlmsChannel.ProtocolStack)
    //                    {
    //                        await layer.DisposeAsync();
    //                    }
    //                }
    //            }
    //        }
    //    }

    //    [Fact]
    //    public async Task GetDailyEventTestAsync()
    //    {
    //        TsmFactory.Logger.Debug($"TEST ******** {nameof(GetDailyEventTestAsync)} started");

    //        using (var cts = BuildTimedCancellationTokenSource())
    //        {
    //            DlmsChannel dlmsChannel = null;
    //            try
    //            {
    //const int selector = (byte)DLMSSelectorMode.RANGE_DESCRIPTOR;

    //                DlmsData unixTimeDef = new DlmsStruct(new DlmsData[]{
    //                                             new DlmsLongUnsigned(1),
    //                                             new DlmsOctetString(new byte[] { (byte)0, (byte)0, (byte)1, (byte)1, (byte)0, (byte)255 }),
    //                                             new DlmsInteger(2),
    //                                             new DlmsLongUnsigned(0) });
    //                /* from 16 january 2024 to 16 february 2024 */
    //                DlmsData parameter = new DlmsStruct(new DlmsData[]{unixTimeDef,
    //                                           new DlmsDoubleLongUnsigned(1705392696), //date from
    //                                           new DlmsDoubleLongUnsigned(1708071096), //date to
    //                                           new DlmsArray() });

    //                DlmsSelectiveAccessDescriptor TSMSelector = new DlmsSelectiveAccessDescriptor(selector, parameter);

    //                dlmsChannel = await CreateMGConnectionAsync(cts.Token);
    //                DlmsAttributeDescriptor dailyEvent = new DlmsAttributeDescriptor(7, 2, 7, 0, 99, 99, 3, 255);
    //                DlmsData events = await dlmsChannel.GetAsync(dailyEvent, TSMSelector, cts.Token);

    //                Assert.NotNull(events);
    //            }
    //            catch (Exception ex)
    //            {
    //                _ = ex;
    //                throw;
    //            }
    //            finally
    //            {
    //                if (dlmsChannel != null)
    //                {
    //                    foreach (var layer in dlmsChannel.ProtocolStack)
    //                    {
    //                        TsmFactory.Logger.Debug($"TEST ******** disposing {layer.GetType().FullName}");

    //                        await layer.DisposeAsync();
    //                    }
    //                }
    //            }

    //            TsmFactory.Logger.Debug($"TEST ******** {nameof(GetDailyEventTestAsync)} end");
    //        }
    //    }
    //}
}