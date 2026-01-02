//using System;
//using System.Collections.Generic;
//using System.Diagnostics;
//using System.Threading;
//using System.Threading.Tasks;
//using TammMobile.Comm.Dlms;
//using TammMobile.Comm.Dlms.Attributes.UniTS.Firmware;
//using TammMobile.Comm.Dlms.Attributes.UniTS.General;
//using TammMobile.Comm.Dlms.Layers;
//using TammMobile.Core.Devices;
//using TammMobile.Core.Devices.Models.Samgas;
//using Terranova.CrossPlatform.Core.Abstractions;
//using Terranova.CrossPlatform.Core.Abstractions.Tap;
//using Tsm.Comm;
//using Tsm.Dlms;
//using Tsm.Dlms.Security;
//using Tsm.Hdlc;
//using Tsm.Llc;
//using Xunit;

//namespace TammMobile.Tests.Core.Devices.Comm
//{
//    public class DLMSTester : TMTest
//    {
//        private const string CommPort = "KMK";
//        private const CommInterface CommInterfaceKind = CommInterface.Usb;

//        //private const string CommPort = "BIRD";
//        //private const CommInterface CommInterfaceKind = CommInterface.BlueTooth;

//        //private const string Ldn = "FIOR034418000084";

//        private static readonly HdlcAddress SamgasHdlcRemoteAddress = new HdlcAddress(1);

//        //[Theory]
//        //[InlineData(4000)]
//        //public async Task TestPortAsync(TimeSpan timeout)
//        //{
//        //    try
//        //    {
//        //        var cancellationToken = CancellationToken.None;

//        //        ICommDevice commDevice = await GetCommDeviceAsync(cancellationToken);

//        //        Assert.True(false);
//        //    }
//        //    catch (Exception ex)
//        //    {
//        //        Debug.WriteLine(ex.Message);
//        //    }
//        //}

//        [Theory]
//        [InlineData(4000)]
//        public async Task TestPublicConnectionAsync(int timeoutMsecs)
//        {
//            var cancellationToken = CancellationToken.None;

//            TimeSpan timeout = TimeSpan.FromMilliseconds(timeoutMsecs);
//            ICommDevice commDevice = await GetCommDeviceAsync(DefaultOpenTimeout, cancellationToken);

//            var uartConnection = await commDevice.OpenAsync(DefaultOpenTimeout, DefaultCloseTimeout, cancellationToken);

//            await using (uartConnection)
//            {
//                await uartConnection.ChangeUARTModeAsync(9600, 8, Parity.None, StopBits.One, false, cancellationToken);

//                var device = new TMDevice(new SamgasRseNBIoTDeviceModel());

//                DLMSIdentityData identityData = await GetPublicIdentityDataAsync(device, uartConnection, cancellationToken, timeout);

//                Assert.Null(identityData.Ldn.ValueException);

//                if (identityData.IsIMFrameCounterSupported)
//                {
//                    Assert.Null(identityData.IMFrameCounter.ValueException);
//                }

//                if (identityData.IsMgoFrameCounterSupported)
//                {
//                    Assert.Null(identityData.MgoFrameCounter.ValueException);
//                }

//                if (identityData.IsSupplyPointCodeSupported)
//                {
//                    Assert.Null(identityData.SupplyPointCode.ValueException);
//                }

//                if (identityData.IsDeviceIdSupported)
//                {
//                    Assert.Null(identityData.DeviceId.ValueException);
//                }
//            }
//        }

//        [Theory]
//        [InlineData(40000)]
//        public async Task TestGetDeviceInfoAsync(int timeoutMsecs)
//        {
//            try
//            {
//                await TestGetDeviceInfoCoreAsync(TimeSpan.FromMilliseconds(timeoutMsecs));
//                //await Task.Factory.StartNew(async () => await TestGetPDRCoreAsync(timeout), TaskCreationOptions.LongRunning);
//            }
//            catch (Exception ex)
//            {
//                Debug.WriteLine(ex.Message);
//                throw;
//            }
//        }

//        private async Task TestGetDeviceInfoCoreAsync(TimeSpan timeout)
//        {
//            try
//            {
//                //using (TsmCommDevicesDiscover discover = new TsmCommDevicesDiscover())
//                //{
//                /*******************************************************/
//                //var tcs = new TaskCompletionSource<bool>();
//                //EventHandler<TsmCommDevicesDiscoverEventArgs> changed = null;
//                //changed = (s, e) =>
//                //{
//                //    discover.Changed -= changed;
//                //    tcs.SetResult(true);
//                //};

//                //discover.Changed += changed;

//                //discover.Start();

//                //tcs.Task.Wait();
//                /*******************************************************/

//                /*******************************************************/
//                //var devices = discover.GetDiscoveredDevices();
//                //ICommDevice commDevice = devices.First();

//                //DataContractSerializer serializer = new DataContractSerializer(typeof(ICommDevice), global::Tsm.Tsm.ICommDeviceImplementations);

//                //byte[] serializedDevice;
//                //using (var strm = new MemoryStream())
//                //{
//                //    serializer.WriteObject(strm, commDevice);

//                //    serializedDevice = strm.ToArray();
//                //}

//                //string text = Encoding.UTF8.GetString(serializedDevice);

//                //ICommDevice deserializedDevice;
//                //using (var strm = new MemoryStream(serializedDevice))
//                //    deserializedDevice = (ICommDevice)serializer.ReadObject(strm);


//                //deserializedDevice.Open();
//                /*******************************************************/

//                //    discover.Start();

//                //    commDevice = await discover.WaitFor(CommPort, CommInterfaceKind, cancellationToken);
//                //    Debug.WriteLine($"{commDevice?.Name}");
//                //}


//                var cancellationToken = CancellationToken.None;

//                ICommDevice commDevice = await GetCommDeviceAsync(DefaultOpenTimeout, cancellationToken);

//                uint localFrameCounter;
//                uint remoteFrameCounter;
//                string keyT = KnownDeviceModels.FiorentiniDefaultKeyT;

//                //var device = new TMDevice(new SamgasRseNBIoTDeviceModel());
//                var device = new TMDevice(new SamgasRseGsmDeviceModel());

//                DLMSIdentityData identityData;

//                var uartConnection = await commDevice.OpenAsync(DefaultOpenTimeout, DefaultCloseTimeout, cancellationToken);
//                await using (uartConnection)
//                {
//                    await uartConnection.ChangeUARTModeAsync(9600, 8, Parity.None, StopBits.One, false, cancellationToken);

//                    identityData = await GetPublicIdentityDataAsync(device, uartConnection, cancellationToken, timeout);

//                    localFrameCounter = identityData.IMFrameCounter.Value + 1;
//                    remoteFrameCounter = identityData.IMFrameCounter.Value + 1;

//                    var dlmsConnections = await GetIMConnectionAsync(uartConnection, identityData.Ldn.Value, localFrameCounter, remoteFrameCounter, keyT, timeout, cancellationToken);

//                    var attrPdr = new PdrForUniTSAttribute(device);

//                    var metrologicalFirmwareVersion = new MetrologicalFirmwareVersionForUniTSAttribute(device);
//                    var nonMetrologicalFirmwareVersion = new NonMetrologicalFirmwareVersionForUniTSAttribute(device);

//                    List<DLMSFieldBase> attributes = new List<DLMSFieldBase>
//                    {
//                        attrPdr, metrologicalFirmwareVersion, nonMetrologicalFirmwareVersion
//                    };

//                    DLMSAttributeOperationTask taskRead = new DLMSReadTask(dlmsConnections.Dlms, attributes, CancellationToken.None);
//                    var outcome = await taskRead.RunAsync();

//                    Assert.Equal(14, attrPdr.Value.Length);
//                }
//            }
//            catch (Exception ex)
//            {
//                Debug.WriteLine(ex.Message);
//                throw;
//            }
//        }

//        private class DlmsLayerConnections
//        {
//            public HdlcChannel Hdlc { get; set; }
//            public LlcChannel Llc { get; set; }
//            public DlmsChannel Dlms { get; set; }
//        }

//        private async Task<DlmsLayerConnections> GetIMConnectionAsync(IUartConnection uartConnection,
//                                                                        string ldn, uint localFrameCounter, uint remoteFrameCounter,
//                                                                        string keyT, TimeSpan timeout,
//                                                                        CancellationToken cancellationToken)
//        {
//            byte[] remoteSystemTitle = Units11291.SystemTitleFromLDN(ldn);

//            byte[] authKey = keyT.ParseHexStringAsByteArray();
//            byte[] cryptoKey = authKey;

//            HdlcAddress localAddress = new HdlcAddress((byte)Units11291.ClientId.InstallerMaintainer);
//            HdlcAddress remoteAddress = SamgasHdlcRemoteAddress;
//            var hdlcBuilder = new HdlcBuilder(localAddress, remoteAddress)
//            {
//                MaxRetriesCount = 0,
//                TimeoutMS = timeout.ToUIntMilliseconds()
//            };

//            var connections = new DlmsLayerConnections();

//            connections.Hdlc = await hdlcBuilder.ConnectAsync(uartConnection, cancellationToken);
//            connections.Llc = LlcBuilder.CreateChannel(connections.Hdlc);

//            var securityMaterial = new DlmsAesGcm128SecurityMaterial(authKey, cryptoKey,
//                                            DlmsSecurityMaterialFlags.ShowKeyType
//                                            | DlmsSecurityMaterialFlags.ShowServiceType,
//                                            Units11291.SystemTitle.InstallerMaintainer,
//                                            remoteSystemTitle, localFrameCounter, remoteFrameCounter, 0,
//                                            DlmsSecuritySuiteFeatures.Authentication
//                                            | DlmsSecuritySuiteFeatures.Encryption);

//            var dlmsBuilder = new DlmsBuilder.Hls()
//            {
//                UserId = DLMSSettings.DefaultUserId,
//                ClientId = (ClientId)Units11291.ClientId.InstallerMaintainer,
//                Conformance = DlmsConformance.Get
//                                | DlmsConformance.Set
//                                | DlmsConformance.Exec
//                                | DlmsConformance.Select
//                                | DlmsConformance.MultipleReferences
//                                | DlmsConformance.GenericProtection,
//                TxMaxPDUSize = ushort.MaxValue,
//                TimeoutMS = timeout.ToUIntMilliseconds()
//            };

//            connections.Dlms = await dlmsBuilder.ConnectAsync(connections.Llc, securityMaterial, cancellationToken);

//            return connections;
//        }

//        private async Task<DLMSIdentityData> GetPublicIdentityDataAsync(ITMDevice device,
//                                                                        IUartConnection uartConnection,
//                                                                        CancellationToken cancellationToken,
//                                                                        TimeSpan timeout)
//        {
//            var localAddress = new HdlcAddress((byte)Units11291.ClientId.Public);
//            HdlcAddress remoteAddress = SamgasHdlcRemoteAddress;
//            var hdlcBuilder = new HdlcBuilder(localAddress, remoteAddress)
//            {
//                MaxRetriesCount = 0,
//                TimeoutMS = timeout.ToUIntMilliseconds()
//            };

//            HdlcChannel hdlcChannel = await hdlcBuilder.ConnectAsync(uartConnection, cancellationToken);
//            await using (hdlcChannel)
//            {
//                LlcChannel llcChannel = LlcBuilder.CreateChannel(hdlcChannel);
//                await using (llcChannel)
//                {
//                    var securityMaterial = new DlmsNoneSecurityMaterial(Units11291.SystemTitle.InstallerMaintainer);

//                    var dlmsBuilder = new DlmsBuilder.NoSecurity()
//                    {
//                        Conformance = DlmsConformance.Get | DlmsConformance.Select | DlmsConformance.MultipleReferences,
//                        TxMaxPDUSize = ushort.MaxValue,
//                        TimeoutMS = timeout.ToUIntMilliseconds()
//                    };

//                    var dlmsChannel = await dlmsBuilder.ConnectAsync(llcChannel, securityMaterial, cancellationToken);

//                    await using (dlmsChannel)
//                    {
//                        //var attrLdn = new LdnForUniTSAttribute(device);
//                        //var attrIMFrameCounter = new IMFrameCounterForUniTSAttribute(device);
//                        //var attrMGFrameCounter = new MGOfflineFrameCounterForUniTSAttribute(device);

//                        var identityData = new DLMSIdentityData(device);

//                        var attributesToRead = new List<DLMSFieldBase>();

//                        attributesToRead.Add(identityData.Ldn);

//                        if (identityData.IsIMFrameCounterSupported)
//                            attributesToRead.Add(identityData.IMFrameCounter);

//                        if (identityData.IsMgoFrameCounterSupported)
//                            attributesToRead.Add(identityData.MgoFrameCounter);

//                        if (identityData.IsSupplyPointCodeSupported)
//                            attributesToRead.Add(identityData.SupplyPointCode);

//                        if (identityData.IsDeviceIdSupported)
//                            attributesToRead.Add(identityData.DeviceId);

//                        var taskRead = new DLMSReadTask(dlmsChannel, attributesToRead, CancellationToken.None);
//                        TrnTaskOutcome<List<DLMSFieldBase>> outcome = await taskRead.RunAsync();
//                        return identityData;
//                    }
//                }
//            }
//        }

//        private async Task<ICommDevice> GetCommDeviceAsync(TimeSpan waitTimeout, CancellationToken cancellationToken)
//        {
//            await using (CommDevicesDiscover deviceDiscover = new TMCommDevicesDiscover())
//            {
//                await deviceDiscover.StartAsync();
//                ICommDevice commDevice = await deviceDiscover.WaitForFirstAsync(waitTimeout, cancellationToken);
//                Debug.WriteLine($"{commDevice?.Name}");
//                return commDevice;
//            }
//        }

//        //private const string CommPort = "KMK";
//        //private const CommInterface CommInterfaceKind = CommInterface.Usb;
//        //private static readonly HdlcAddress SamgasHdlcRemoteAddress = new HdlcAddress(1);

//        //private async Task TestDlmsAsync()
//        //{
//        //    try
//        //    {
//        //        await TestGetPDRCoreAsync(30000);
//        //    }
//        //    catch (Exception ex)
//        //    {
//        //        TrnLogger.Instance.WriteError(ex);
//        //        await Navigation.ShowErrorAsync(ex);
//        //    }
//        //}


//        //public async Task TestPublicConnectionAsync(TimeSpan timeout)
//        //{
//        //    var cancellationToken = CancellationToken.None;

//        //    ICommDevice commDevice = await GetCommDeviceAsync(cancellationToken);

//        //    using (var uartConnection = commDevice.Open())
//        //    {
//        //        await uartConnection.ChangeUARTModeAsync(9600, 8, Parity.None, StopBits.One, false);

//        //        var device = new TMDevice(new SamgasRseNBIoTDeviceModel());

//        //        DLMSIdentityData identityData = await GetPublicIdentityDataAsync(device, uartConnection, cancellationToken, timeout);
//        //    }
//        //}

//        //public Task TestGetPDRAsync(TimeSpan timeout)
//        //{
//        //    try
//        //    {
//        //        return TestGetPDRCoreAsync(timeout);
//        //        //await Task.Factory.StartNew(async () => await TestGetPDRCoreAsync(timeout), TaskCreationOptions.LongRunning);
//        //    }
//        //    catch (Exception ex)
//        //    {
//        //        Debug.WriteLine(ex.Message);
//        //        throw;
//        //    }
//        //}

//        //private async Task TestGetPDRCoreAsync(TimeSpan timeout)
//        //{
//        //    try
//        //    {
//        //        var cancellationToken = CancellationToken.None;

//        //        ICommDevice commDevice = await GetCommDeviceAsync(cancellationToken);

//        //        uint localFrameCounter;
//        //        uint remoteFrameCounter;
//        //        string keyT = KnownDeviceModels.FiorentiniDefaultKeyT;

//        //        //var device = new TMDevice(new SamgasRseNBIoTDeviceModel());
//        //        var device = new TMDevice(new SamgasRseGsmDeviceModel());

//        //        DLMSIdentityData identityData;

//        //        using (var uartConnection = commDevice.Open())
//        //        {
//        //            await uartConnection.ChangeUARTModeAsync(9600, 8, Parity.None, StopBits.One, false);

//        //            identityData = await GetPublicIdentityDataAsync(device, uartConnection, cancellationToken, timeout);

//        //            localFrameCounter = identityData.IMFrameCounter.Value + 1;
//        //            remoteFrameCounter = identityData.IMFrameCounter.Value + 1;
//        //        }

//        //        using (var uartConnection = commDevice.Open())
//        //        {
//        //            await uartConnection.ChangeUARTModeAsync(9600, 8, Parity.None, StopBits.One, false);
//        //            var dlmsChannel = await GetIMConnectionAsync(uartConnection, identityData.Ldn.Value, localFrameCounter, remoteFrameCounter, keyT, timeout, cancellationToken);

//        //            var attrPdr = new PdrForUniTSAttribute(device);

//        //            DLMSReadTask taskRead = new DLMSReadTask(dlmsChannel, attrPdr);
//        //            var outcome = await taskRead.RunAsync();
//        //        }
//        //    }
//        //    catch (Exception ex)
//        //    {
//        //        Debug.WriteLine(ex.Message);
//        //    }
//        //}

//        //private async Task<DLMSIdentityData> GetPublicIdentityDataAsync(ITMDevice device,
//        //                                                        IUartConnection uartConnection,
//        //                                                        CancellationToken cancellationToken,
//        //                                                        TimeSpan timeout)
//        //{
//        //    var localAddress = new HdlcAddress((byte)Units11291.ClientId.Public);
//        //    HdlcAddress remoteAddress = SamgasHdlcRemoteAddress;
//        //    var hdlcBuilder = new HdlcBuilder(localAddress, remoteAddress)
//        //    {
//        //        MaxRetriesCount = 0,
//        //        TimeoutMS = timeout
//        //    };

//        //    using (HdlcChannel hdlcChannel = await hdlcBuilder.ConnectAsync(uartConnection, cancellationToken))
//        //    using (LlcChannel llcChannel = LlcBuilder.CreateChannel(hdlcChannel))
//        //    {
//        //        var securityMaterial = new DlmsNoneSecurityMaterial(Units11291.SystemTitle.InstallerMaintainer);

//        //        var dlmsBuilder = new DlmsBuilder.NoSecurity()
//        //        {
//        //            Conformance = DlmsConformance.Get | DlmsConformance.Select | DlmsConformance.MultipleReferences,
//        //            TxMaxPDUSize = ushort.MaxValue,
//        //            TimeoutMS = timeout
//        //        };

//        //        using (var dlmsChannel = await dlmsBuilder.ConnectAsync(llcChannel, securityMaterial, cancellationToken))
//        //        {
//        //            //var attrLdn = new LdnForUniTSAttribute(device);
//        //            //var attrIMFrameCounter = new IMFrameCounterForUniTSAttribute(device);
//        //            //var attrMGFrameCounter = new MGOfflineFrameCounterForUniTSAttribute(device);

//        //            var identityData = new DLMSIdentityData(device);

//        //            var attributesToRead = new List<DLMSFieldBase>();

//        //            attributesToRead.Add(identityData.Ldn);

//        //            if (identityData.IsIMFrameCounterSupported)
//        //                attributesToRead.Add(identityData.IMFrameCounter);

//        //            if (identityData.IsMgoFrameCounterSupported)
//        //                attributesToRead.Add(identityData.MgoFrameCounter);

//        //            if (identityData.IsSupplyPointCodeSupported)
//        //                attributesToRead.Add(identityData.SupplyPointCode);

//        //            if (identityData.IsDeviceIdSupported)
//        //                attributesToRead.Add(identityData.DeviceID);

//        //            var taskRead = new DLMSReadTask(dlmsChannel, attributesToRead.ToArray());
//        //            TrnTaskOutcome<List<DLMSFieldBase>> outcome = await taskRead.RunAsync();
//        //            return identityData;
//        //        }
//        //    }
//        //}

//        //private async Task<DlmsChannel> GetIMConnectionAsync(IUartConnection uartConnection,
//        //                                                string ldn, uint localFrameCounter, uint remoteFrameCounter,
//        //                                                string keyT, TimeSpan timeout,
//        //                                                CancellationToken cancellationToken)
//        //{
//        //    //DLMSSystemTitle remoteSystemTitle = new DLMSSystemTitle();
//        //    //remoteSystemTitle.SetValue(ldn);

//        //    byte[] remoteSystemTitle = Units11291.SystemTitleFromLDN(ldn);

//        //    byte[] authKey = keyT.ParseHexStringAsByteArray();
//        //    byte[] cryptoKey = authKey;

//        //    var localAddress = new HdlcAddress((byte)Units11291.ClientId.InstallerMaintainer);
//        //    var remoteAddress = SamgasHdlcRemoteAddress;
//        //    var hdlcBuilder = new HdlcBuilder(localAddress, remoteAddress)
//        //    {
//        //        MaxRetriesCount = 0,
//        //        TimeoutMS = timeout
//        //    };

//        //    using (var hdlcChannel = await hdlcBuilder.ConnectAsync(uartConnection))
//        //    using (var llcChannel = LlcBuilder.CreateChannel(hdlcChannel))
//        //    {
//        //        var securityMaterial = new DlmsAesGcm128SecurityMaterial(authKey, cryptoKey,
//        //                                        DlmsSecurityMaterialFlags.ShowKeyType
//        //                                        | DlmsSecurityMaterialFlags.ShowServiceType,
//        //                                        Units11291.SystemTitle.InstallerMaintainer,
//        //                                        remoteSystemTitle, localFrameCounter, remoteFrameCounter, 0,
//        //                                        DlmsSecuritySuiteFeatures.Authentication
//        //                                        | DlmsSecuritySuiteFeatures.Encryption);

//        //        var dlmsBuilder = new DlmsBuilder.Hls()
//        //        {
//        //            UserId = DLMSSettings.DefaultUserId,
//        //            ClientId = (ClientId)Units11291.ClientId.InstallerMaintainer,
//        //            Conformance = DlmsConformance.Get
//        //                            | DlmsConformance.Set
//        //                            | DlmsConformance.Exec
//        //                            | DlmsConformance.Select
//        //                            | DlmsConformance.MultipleReferences
//        //                            | DlmsConformance.GenericProtection,
//        //            TxMaxPDUSize = ushort.MaxValue,
//        //            TimeoutMS = timeout
//        //        };

//        //        return await dlmsBuilder.ConnectAsync(llcChannel, securityMaterial, cancellationToken);
//        //    }
//        //}

//        //private async Task<ICommDevice> GetCommDeviceAsync(CancellationToken cancellationToken)
//        //{
//        //    using (TsmCommDevicesDiscover discover = new TsmCommDevicesDiscover())
//        //    {
//        //        discover.Start();

//        //        ICommDevice commDevice = await discover.WaitFor(CommPort, CommInterfaceKind, cancellationToken);
//        //        Debug.WriteLine($"{commDevice?.Name}");
//        //        return commDevice;
//        //    }
//        //}



//    }
//}