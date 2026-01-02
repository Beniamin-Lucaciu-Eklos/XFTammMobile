using Foundation;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Tsm;
using Tsm.Comm;
using Tsm.Dlms;
using Tsm.Dlms.Security;
using Tsm.Dlms.Type;
using Tsm.Hdlc;
using Tsm.Llc;
using UIKit;
using Xunit;

namespace Test.Functional
{
    public class BleTest
    {
        private static readonly HdlcAddress SsmUsaHdlcRemoteAddress = new HdlcAddress(1);

        public struct DLMSRemoteHLSData
        {
            public byte[] Ldn;
            public uint ImFC;
            public uint MgFC;
        }

        private static readonly DlmsAttributeDescriptor DlmsAttribLdn = new DlmsAttributeDescriptor(1, 2, 0, 0, 42, 0, 0, 255);
        private static readonly DlmsAttributeDescriptor DlmsAttrIMFC = new DlmsAttributeDescriptor(1, 2, 0, 0, 43, 1, 3, 255);
        private static readonly DlmsAttributeDescriptor DlmsAttrMgmtFCOffline = new DlmsAttributeDescriptor(1, 2, 0, 1, 43, 1, 1, 255);
        private static readonly DlmsAttributeDescriptor DlmsRedeliveryPoint = new DlmsAttributeDescriptor(1, 2, 0, 0, 96, 1, 10, 255);
        private static readonly DlmsAttributeDescriptor DlmsClock = new DlmsAttributeDescriptor(8, 2, 0, 0, 1, 0, 0, 255);
        private static readonly DlmsAttributeDescriptor DlmsClockDaylightSavingsEnabled = new DlmsAttributeDescriptor(8, 8, 0, 0, 1, 0, 0, 255);
        private static readonly DlmsAttributeDescriptor DlmsGlobalScriptEnableIMAssoc = new DlmsAttributeDescriptor(9, 1, 0, 0, 10, 0, 0, 255);
        private static readonly DlmsAttributeDescriptor DlmsImageBlockSize = new DlmsAttributeDescriptor(18, 2, 0, 0, 44, 0, 0, 255);
        private static readonly DlmsAttributeDescriptor DlmsImageFirstNotTransferredBlock = new DlmsAttributeDescriptor(18, 4, 0, 0, 44, 0, 0, 255);
        private static readonly DlmsAttributeDescriptor DlmsImageTransferEnabled = new DlmsAttributeDescriptor(18, 5, 0, 0, 44, 0, 0, 255);
        private static readonly DlmsAttributeDescriptor DlmsImageTransferStatus = new DlmsAttributeDescriptor(18, 6, 0, 0, 44, 0, 0, 255);
        private static readonly DlmsAttributeDescriptor DlmsImageImageToActivateInfo = new DlmsAttributeDescriptor(18, 7, 0, 0, 44, 0, 0, 255);
        private static readonly DlmsAttributeDescriptor DlmsImageTransferInitiate = new DlmsAttributeDescriptor(18, 1, 0, 0, 44, 0, 0, 255);
        private static readonly DlmsAttributeDescriptor DlmsImageBlockTransfer = new DlmsAttributeDescriptor(18, 2, 0, 0, 44, 0, 0, 255);
        private static readonly DlmsAttributeDescriptor DlmsBufferDailyEvent = new DlmsAttributeDescriptor(7, 2, 7, 0, 99, 99, 3, 255);
        private static readonly DlmsAttributeDescriptor DlmsMetrologicalFWVersion = new DlmsAttributeDescriptor(1, 2, 7, 0, 0, 2, 1, 255);
        private static readonly DlmsAttributeDescriptor DlmsNonMetrologicalFWVersion = new DlmsAttributeDescriptor(1, 2, 7, 1, 0, 2, 1, 255);

        public static async Task<ICommDevice> ObtainCommDeviceAsync(string portName = "SSM",
                                                            CommInterface? commInterface = null,
                                                            TimeSpan? timeout = null,
                                                            CancellationToken cancellationToken = default(CancellationToken))
        {
            for (int i = 1; i <= 10; i++)
            {
                try
                {
                    using (CancellationTokenSource cts = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken, new CancellationTokenSource(timeout ?? TimeSpan.FromSeconds(60)).Token))
                    {
                        TaskCompletionSource<ICommDevice> tcsDevice = new TaskCompletionSource<ICommDevice>();

                        cts.Token.Register(() => tcsDevice.TrySetCanceled());

                        var deviceDiscover = new CommDevicesDiscover();

                        await using (deviceDiscover)
                        {
                            deviceDiscover.Changed += (sender, deviceDiscoverEvent) =>
                            {
                                IEnumerable<ICommDevice> deviceList = deviceDiscoverEvent.Devices.Where((device) => device.Name.StartsWith(portName));
                                if (deviceList.Count() > 0)
                                    tcsDevice.TrySetResult(deviceList.First());

                            };
                            await deviceDiscover.StartAsync();

                            ICommDevice device = deviceDiscover.GetDiscoveredDevices().Where((device) => device.Name.StartsWith(portName)).FirstOrDefault();

                            if (device == null)
                                device = await tcsDevice.Task;

                            return device;
                        }
                    }
                }
                catch (Exception ex)
                {
                    TsmFactory.Logger.Debug("Device not found: {0} try", i);
                }
            }
            throw new TsmFixupException();
        }

        [Fact]
        public async Task ConnectionTest()
        {
            Tsm.Ios.TsmFactory.Create(true);
            Tsm.Tsm.SaveActivationData(Tsm.Tsm.ActivationMode.HandheldTerminalClient, new byte[16]);
            TsmFactory.Logger = new TestLogger();
            //await Task.Delay(2000);


//            var bleDevice1 = await ObtainCommDeviceAsync("SSM",null,TimeSpan.FromSeconds(2));
  //          return;

            CommDevicesDiscover commDevicesDiscover = new CommDevicesDiscover();
            TaskCompletionSource<ICommDevice> taskCompletionSource = new TaskCompletionSource<ICommDevice>();

            await using (commDevicesDiscover)
            {
                commDevicesDiscover.Changed += (sender, e) =>
                {
                    int i = 1;
                    foreach (var dev in e.Devices)
                    {

                        TsmFactory.Logger.Debug($"{i++} device discovered " + dev.Name);
                    }
                    var deviceList = e.Devices.Where((device) => device.Name.StartsWith("SSM-USA"));
                    if (deviceList.Count() > 0)
                        taskCompletionSource.TrySetResult(deviceList.First());
                };

              //  await Task.Delay(2000);

                await commDevicesDiscover.StartAsync();

                await Task.Delay(2000);

                ICommDevice bleDevice = await taskCompletionSource.Task;
                




                IUartConnection bleConnection = await bleDevice.OpenAsync(TimeSpan.FromHours(10), TimeSpan.FromHours(10), CancellationToken.None);

                await using (bleConnection)
                {
                    await bleConnection.ChangeUARTModeAsync(9600, 8, Parity.None, StopBits.One, false, CancellationToken.None);

                    HdlcChannel hdlc;
                    HdlcBuilder hdlcBuilder = new HdlcBuilder(new HdlcAddress((byte)ClientId.Public), SsmUsaHdlcRemoteAddress)
                    {
                        MaxRetriesCount = 2,
                        WaitForCloseDuringDispose = true
                    };
                    while (true)
                    {
                        try
                        {
                            hdlc = await hdlcBuilder.ConnectAsync(bleConnection, CancellationToken.None);
                            break;
                        }
                        catch (Exception ex)
                        {
                            /* Retry because the meter couldn't be ready. */
                            TsmFactory.Logger.Debug("HDLC Builder: the meter couldn't be ready, retry...");
                            TsmFactory.Logger.Debug(ex);
                            Thread.Sleep(500);
                        }
                    }
                    LlcChannel llc = null;
                    if (hdlc != null)
                        llc = LlcBuilder.CreateChannel(hdlc);
                    else
                        throw new TsmFixupException("HDLC connection failed!");

                    var dlmsChannel = await new DlmsBuilder.NoSecurity()
                    {
                        Conformance = DlmsConformance.Get | DlmsConformance.Select | DlmsConformance.MultipleReferences,
                        TxMaxPDUSize = ushort.MaxValue,
                        TimeoutMS = 5000,
                        WaitForCloseDuringDispose = true
                    }
                    .ConnectAsync(llc, null, CancellationToken.None);

                    //3.
                    DlmsData ldn = await dlmsChannel.GetAsync(DlmsAttribLdn, CancellationToken.None);
                    DlmsData fc = await dlmsChannel.GetAsync(DlmsAttrIMFC, CancellationToken.None);
                }
            }
        }
#if false
        [Fact]
        public async Task XmlSerializeTestAsync()
        {
            ICommDevice device = await ObtainCommDeviceAsync("SSM-USA");

            string serializedDevice = CommHelper.SerializeICommDevice(device);

            TsmFactory.Logger.Info(serializedDevice);

            Assert.NotNull(serializedDevice);
        }

        [Fact]
        public async Task XmlDeserializeTestAsync()
        {
            string serializedDevice = "<z:anyType i:type=\"a:BleCommDevice\" xmlns:z=\"http://schemas.microsoft.com/2003/10/Serialization/\" xmlns:i=\"http://www.w3.org/2001/XMLSchema-instance\" xmlns:a=\"http://schemas.datacontract.org/2004/07/Tsm.Ios.Comm.Bt.Le\"><a:Id>660F93AC-CF86-01D4-9FD7-1EBE8C8B5EA9</a:Id><a:Name>SSM-USA24000001</a:Name></z:anyType>";
            ICommDevice device = CommHelper.DeserializeICommDevice(serializedDevice);

            await device.OpenAsync(DefaultOpenTimeout, DefaultCloseTimeout, CancellationToken.None);

            Assert.Equal(CommInterface.BlueTooth, device.Interface);
            Assert.StartsWith("SSM-USA", device.Name);
        }

        [Fact]
        public async Task TammMobileDLMSFlowTestAsync()
        {
            int maxRetries = 5;
            int milliSecondsBetweenConnections = 500;
            int N = 10;
            IUartConnection comm = null;
            HdlcChannel hdlcChannel = null;
            DlmsChannel dlmsChannel = null;
            bool exceptionThrown = false;

            for (int n = 1; n <= N; n++)
            {
                try
                {
                    using (var cts = BuildTimedCancellationTokenSource())
                    {
                        /* Prima connessione Pubblica */
                        TsmFactory.Logger.Debug("PRIMA CONNESSIONE PUBBLICA");
                        //1.
                        ICommDevice cd = await ObtainCommDeviceAsync(ComPortName, null, TimeSpan.FromSeconds(2), cts.Token);
                        comm = await cd.OpenAsync(DefaultOpenTimeout, DefaultCloseTimeout, cts.Token);
                        await comm.ChangeUARTModeAsync(9600, 8, Parity.None, StopBits.One, false, cts.Token);

                        //2.
                        hdlcChannel = null;
                        HdlcBuilder hdlcBuilder = new HdlcBuilder(new HdlcAddress((byte)ClientId.Public), SsmUsaHdlcRemoteAddress)
                        {
                            MaxRetriesCount = 2
                        };
                        for (int i = 1; i <= maxRetries; i++)
                        {
                            hdlcChannel = null;

                            try
                            {
                                TsmFactory.Logger.Debug("i: {0}", i.ToString());
                                hdlcChannel = await hdlcBuilder.ConnectAsync(comm, cts.Token);
                                break;
                            }
                            catch (Exception ex)
                            {
                                /* Retry because the meter couldn't be ready. */
                                TsmFactory.Logger.Debug("HDLC Builder: the meter couldn't be ready, retry...");
                                TsmFactory.Logger.Debug(ex);
                                Thread.Sleep(milliSecondsBetweenConnections);
                            }
                        }

                        LlcChannel llc = null;
                        if (hdlcChannel != null)
                            llc = LlcBuilder.CreateChannel(hdlcChannel);
                        else
                            throw new TsmFixupException("HDLC connection failed!");

                        dlmsChannel = await new DlmsBuilder.NoSecurity()
                        {
                            Conformance = DlmsConformance.Get | DlmsConformance.Select | DlmsConformance.MultipleReferences,
                            TxMaxPDUSize = ushort.MaxValue,
                            TimeoutMS = 5000
                        }
                        .ConnectAsync(llc, null, cts.Token);

                        //3.
                        DlmsData ldn = await dlmsChannel.GetAsync(DlmsAttribLdn, cts.Token);
                        DlmsData imfc = await dlmsChannel.GetAsync(DlmsAttrIMFC, cts.Token);
                        DlmsData mgfc = await dlmsChannel.GetAsync(DlmsAttrMgmtFCOffline, cts.Token);
                        var data = new DLMSRemoteHLSData
                        {
                            Ldn = (byte[])ldn.Value,
                            ImFC = (uint)imfc.Value,
                            MgFC = (uint)mgfc.Value
                        };
                        Assert.NotNull(data.Ldn);
                        Debug.Assert(data.ImFC >= 0);
                        Debug.Assert(data.MgFC >= 0);
                        TsmFactory.Logger.Debug("LDN: {0}", Encoding.ASCII.GetString(data.Ldn));
                        TsmFactory.Logger.Debug("IM FC: {0}", data.ImFC.ToString());
                        TsmFactory.Logger.Debug("MG FC: {0}", data.MgFC.ToString());

                        //4.
                        await dlmsChannel.CloseAsync(DefaultCloseTimeout, cts.Token);
                        await hdlcChannel.CloseAsync(DefaultCloseTimeout, cts.Token);

                        //5.
                        //await comm.CloseAsync(Timeout.InfiniteTimeSpan, cts.Token);
                        await comm.CloseAsync(DefaultCloseTimeout, cts.Token);

                        /* Prima Connessione IM */
                        TsmFactory.Logger.Debug("PRIMA CONNESSIONE IM");
                        //6.
                        cd = await ObtainCommDeviceAsync(ComPortName, null, TimeSpan.FromSeconds(2), cts.Token);
                        comm = await cd.OpenAsync(DefaultOpenTimeout, DefaultCloseTimeout, cts.Token);
                        await comm.ChangeUARTModeAsync(9600, 8, Parity.None, StopBits.One, false, cts.Token);

                        //7.
                        byte[] imCryptoKey = Encoding.ASCII.GetBytes("MYDUMMYGLOBALKEY");
                        hdlcChannel = null;
                        hdlcBuilder = new HdlcBuilder(new HdlcAddress((byte)Units11291.ClientId.InstallerMaintainer), SsmUsaHdlcRemoteAddress)
                        {
                            MaxRetriesCount = 2
                        };
                        for (int i = 1; i <= maxRetries; i++)
                        {
                            hdlcChannel = null;

                            try
                            {
                                TsmFactory.Logger.Debug("i: {0}", i.ToString());
                                hdlcChannel = await hdlcBuilder.ConnectAsync(comm, cts.Token);
                                break;
                            }
                            catch (Exception ex)
                            {
                                /* Retry because the meter couldn't be ready. */
                                TsmFactory.Logger.Debug("HDLC Builder: the meter couldn't be ready, retry...");
                                TsmFactory.Logger.Debug(ex);
                                Thread.Sleep(milliSecondsBetweenConnections);
                            }
                        }

                        llc = null;
                        if (hdlcChannel != null)
                            llc = LlcBuilder.CreateChannel(hdlcChannel);
                        else
                            throw new TsmFixupException("HDLC connection failed!");

                        DlmsAesGcm128SecurityMaterial secMat = new DlmsAesGcm128SecurityMaterial(imCryptoKey,
                                                                                                 imCryptoKey,
                                                                                                 DlmsSecurityMaterialFlags.ShowKeyType |
                                                                                                 DlmsSecurityMaterialFlags.ShowServiceType,
                                                                                                 Units11291.SystemTitle.InstallerMaintainer,
                                                                                                 Units11291.SystemTitleFromLDN(data.Ldn),
                                                                                                 data.ImFC,
                                                                                                 data.ImFC,
                                                                                                 0,
                                                                                                 DlmsSecuritySuiteFeatures.Encryption |
                                                                                                 DlmsSecuritySuiteFeatures.Authentication);

                        dlmsChannel = await new DlmsBuilder.Hls()
                        {
                            Conformance = DlmsConformance.Get | DlmsConformance.Set | DlmsConformance.Exec |
                                          DlmsConformance.Select | DlmsConformance.MultipleReferences |
                                          DlmsConformance.GenericProtection,
                            TxMaxPDUSize = ushort.MaxValue,
                            TimeoutMS = 5000,
                            ClientId = (ClientId)Units11291.ClientId.InstallerMaintainer,
                            UserId = 100
                        }
                        .ConnectAsync(llc, secMat, cts.Token);

                        //8.
                        ldn = await dlmsChannel.GetAsync(DlmsAttribLdn, cts.Token);
                        imfc = await dlmsChannel.GetAsync(DlmsAttrIMFC, cts.Token);

                        data.Ldn = (byte[])ldn.Value;
                        data.ImFC = (uint)imfc.Value;

                        var FwVer = await dlmsChannel.GetAsync(DlmsMetrologicalFWVersion, cts.Token);
                        var NmFwVer = await dlmsChannel.GetAsync(DlmsNonMetrologicalFWVersion, cts.Token);
                        Assert.NotNull(FwVer);
                        Assert.NotNull(NmFwVer);
                        byte[] bytes = (byte[])FwVer.Value;
                        var sFwVer = string.Format("{0:00}{1:00}", bytes[0], bytes[1]);
                        TsmFactory.Logger.Debug("Metrological FW version: {0}", sFwVer);
                        bytes = (byte[])NmFwVer.Value;
                        var sNmFwVer = string.Format("{0:00}{1:00}", bytes[0], bytes[1]);
                        TsmFactory.Logger.Debug("Non Metrological FW version: {0}", sNmFwVer);

                        //9.
                        await dlmsChannel.CloseAsync(DefaultCloseTimeout, cts.Token);
                        await hdlcChannel.CloseAsync(DefaultCloseTimeout, cts.Token);

                        //10.
                        await comm.CloseAsync(DefaultCloseTimeout, cts.Token);

                        /* Seconda connessione Pubblica */
                        TsmFactory.Logger.Debug("SECONDA CONNESSIONE PUBBLICA");
                        //11.
                        cd = await ObtainCommDeviceAsync(ComPortName, null, TimeSpan.FromSeconds(2), cts.Token);
                        comm = await cd.OpenAsync(DefaultOpenTimeout, DefaultCloseTimeout, cts.Token);
                        await comm.ChangeUARTModeAsync(9600, 8, Parity.None, StopBits.One, false, cts.Token);


                        //12.
                        hdlcChannel = null;
                        hdlcBuilder = new HdlcBuilder(new HdlcAddress((byte)ClientId.Public), SsmUsaHdlcRemoteAddress)
                        {
                            MaxRetriesCount = 2
                        };
                        for (int i = 1; i <= maxRetries; i++)
                        {
                            hdlcChannel = null;

                            try
                            {
                                TsmFactory.Logger.Debug("i: {0}", i.ToString());
                                hdlcChannel = await hdlcBuilder.ConnectAsync(comm, cts.Token);
                                break;
                            }
                            catch (Exception ex)
                            {
                                /* Retry because the meter couldn't be ready. */
                                TsmFactory.Logger.Debug("HDLC Builder: the meter couldn't be ready, retry...");
                                TsmFactory.Logger.Debug(ex);
                                Thread.Sleep(milliSecondsBetweenConnections);
                            }
                        }

                        llc = null;
                        if (hdlcChannel != null)
                            llc = LlcBuilder.CreateChannel(hdlcChannel);
                        else
                            throw new TsmFixupException("HDLC connection failed!");

                        dlmsChannel = await new DlmsBuilder.NoSecurity()
                        {
                            Conformance = DlmsConformance.Get | DlmsConformance.Select | DlmsConformance.MultipleReferences,
                            TxMaxPDUSize = ushort.MaxValue,
                            TimeoutMS = 5000
                        }
                        .ConnectAsync(llc, null, cts.Token);

                        //13.
                        ldn = await dlmsChannel.GetAsync(DlmsAttribLdn, cts.Token);
                        imfc = await dlmsChannel.GetAsync(DlmsAttrIMFC, cts.Token);
                        mgfc = await dlmsChannel.GetAsync(DlmsAttrMgmtFCOffline, cts.Token);
                        data = new DLMSRemoteHLSData
                        {
                            Ldn = (byte[])ldn.Value,
                            ImFC = (uint)imfc.Value,
                            MgFC = (uint)mgfc.Value
                        };
                        Assert.NotNull(data.Ldn);
                        Debug.Assert(data.ImFC >= 0);
                        Debug.Assert(data.MgFC >= 0);
                        TsmFactory.Logger.Debug("LDN: {0}", Encoding.ASCII.GetString(data.Ldn));
                        TsmFactory.Logger.Debug("IM FC: {0}", data.ImFC.ToString());
                        TsmFactory.Logger.Debug("MG FC: {0}", data.MgFC.ToString());

                        //14.
                        await dlmsChannel.CloseAsync(DefaultCloseTimeout, cts.Token);
                        await hdlcChannel.CloseAsync(DefaultCloseTimeout, cts.Token);

                        //15.
                        await comm.CloseAsync(DefaultCloseTimeout, cts.Token);

                        /* Seconda Connessione IM */
                        TsmFactory.Logger.Debug("SECONDA CONNESSIONE IM");
                        //16.
                        cd = await ObtainCommDeviceAsync(ComPortName, null, TimeSpan.FromSeconds(2), cts.Token);
                        comm = await cd.OpenAsync(DefaultOpenTimeout, DefaultCloseTimeout, cts.Token);
                        await comm.ChangeUARTModeAsync(9600, 8, Parity.None, StopBits.One, false, cts.Token);


                        //17.
                        imCryptoKey = Encoding.ASCII.GetBytes("MYDUMMYGLOBALKEY");
                        hdlcChannel = null;
                        hdlcBuilder = new HdlcBuilder(new HdlcAddress((byte)Units11291.ClientId.InstallerMaintainer), SsmUsaHdlcRemoteAddress)
                        {
                            MaxRetriesCount = 2
                        };
                        for (int i = 1; i <= maxRetries; i++)
                        {
                            hdlcChannel = null;

                            try
                            {
                                TsmFactory.Logger.Debug("i: {0}", i.ToString());
                                hdlcChannel = await hdlcBuilder.ConnectAsync(comm, cts.Token);
                                break;
                            }
                            catch (Exception ex)
                            {
                                /* Retry because the meter couldn't be ready. */
                                TsmFactory.Logger.Debug("HDLC Builder: the meter couldn't be ready, retry...");
                                TsmFactory.Logger.Debug(ex);
                                Thread.Sleep(milliSecondsBetweenConnections);
                            }
                        }

                        llc = null;
                        if (hdlcChannel != null)
                            llc = LlcBuilder.CreateChannel(hdlcChannel);
                        else
                            throw new TsmFixupException("HDLC connection failed!");

                        secMat = new DlmsAesGcm128SecurityMaterial(imCryptoKey,
                                                                   imCryptoKey,
                                                                   DlmsSecurityMaterialFlags.ShowKeyType |
                                                                   DlmsSecurityMaterialFlags.ShowServiceType,
                                                                   Units11291.SystemTitle.InstallerMaintainer,
                                                                   Units11291.SystemTitleFromLDN(data.Ldn),
                                                                   data.ImFC,
                                                                   data.ImFC,
                                                                   0,
                                                                   DlmsSecuritySuiteFeatures.Encryption |
                                                                   DlmsSecuritySuiteFeatures.Authentication);

                        dlmsChannel = await new DlmsBuilder.Hls()
                        {
                            Conformance = DlmsConformance.Get | DlmsConformance.Set | DlmsConformance.Exec |
                                          DlmsConformance.Select | DlmsConformance.MultipleReferences |
                                          DlmsConformance.GenericProtection,
                            TxMaxPDUSize = ushort.MaxValue,
                            TimeoutMS = 5000,
                            ClientId = (ClientId)Units11291.ClientId.InstallerMaintainer,
                            UserId = 100
                        }
                        .ConnectAsync(llc, secMat, cts.Token);

                        //18 e 19
                        ldn = await dlmsChannel.GetAsync(DlmsAttribLdn, cts.Token);
                        imfc = await dlmsChannel.GetAsync(DlmsAttrIMFC, cts.Token);

                        data.Ldn = (byte[])ldn.Value;
                        data.ImFC = (uint)imfc.Value;

                        DlmsData res = await dlmsChannel.GetAsync(DlmsClock, cts.Token);
                        DlmsOctetString clockOctStrGet = new DlmsOctetString((byte[])res.Value);
                        DlmsData meterPointId = await dlmsChannel.GetAsync(DlmsRedeliveryPoint, cts.Token);
                        Assert.NotNull(clockOctStrGet);
                        Assert.NotNull(meterPointId);
                        TsmFactory.Logger.Debug("Clock: {0}", clockOctStrGet.Value.ToString()); //TODO...
                        TsmFactory.Logger.Debug("PDR: {0}", meterPointId.Value);

                        //20.
                        await dlmsChannel.CloseAsync(DefaultCloseTimeout, cts.Token);
                        await hdlcChannel.CloseAsync(DefaultCloseTimeout, cts.Token);

                        //21.
                        await comm.CloseAsync(DefaultCloseTimeout, cts.Token);
                    }

                    TsmFactory.Logger.Debug("Full connection test number {0}/{1} SUCCESS!", n, N);

                    Thread.Sleep(2000);
                }
                catch (Exception ex)
                {
                    TsmFactory.Logger.Debug(ex);
                    exceptionThrown = true;
                    throw;
                }
                finally
                {
                    if (exceptionThrown)
                    {
                        await dlmsChannel?.CloseAsync(DefaultCloseTimeout, CancellationToken.None);
                        await hdlcChannel?.CloseAsync(DefaultCloseTimeout, CancellationToken.None);
                        await comm?.CloseAsync(DefaultCloseTimeout, CancellationToken.None);
                    }
                }
            }
        }
#endif
    }
}