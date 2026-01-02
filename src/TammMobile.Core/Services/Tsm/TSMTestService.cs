#if DEBUG_TEST_FEATURES
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Terranova.CrossPlatform.Core.Abstractions;
using Tsm.Comm;
using Tsm.Dlms;
using Tsm.Hdlc;

namespace TammMobile.Core.Services.Tsm
{
    public interface ITSMTestService
    {
        string GetDeviceId();
        void ActivateLicense(byte[] activationKey);
        Task<ICommDevice> GetCommDevice();
        Task<DlmsChannel> IMConnectionTestAsync();
        //Task TestDlmsIM();
    }

    public partial class TSMTestService : ITSMTestService
    {
        private static readonly HdlcAddress SamgasHdlcRemoteAddress = new HdlcAddress(1);
        private static readonly DlmsAttributeDescriptor DlmsAttribLdn = new DlmsAttributeDescriptor(1, 2, 0, 0, 42, 0, 0, 255);
        private static readonly DlmsAttributeDescriptor DlmsAttrIMFC = new DlmsAttributeDescriptor(1, 2, 0, 0, 43, 1, 3, 255);
        private static readonly DlmsAttributeDescriptor DlmsAttrMgmtFCOffline = new DlmsAttributeDescriptor(1, 2, 0, 1, 43, 1, 1, 255);
        private static readonly DlmsAttributeDescriptor DlmsRedeliveryPoint = new DlmsAttributeDescriptor(1, 2, 0, 0, 96, 1, 10, 255);
        private static readonly DlmsAttributeDescriptor DlmsGlobalScriptEnableIMAssoc = new DlmsAttributeDescriptor(9, 1, 0, 0, 10, 0, 0, 255);
        private static readonly DlmsAttributeDescriptor DlmsImageBlockSize = new DlmsAttributeDescriptor(18, 2, 0, 0, 44, 0, 0, 255);
        private static readonly DlmsAttributeDescriptor DlmsImageFirstNotTransferredBlock = new DlmsAttributeDescriptor(18, 4, 0, 0, 44, 0, 0, 255);
        private static readonly DlmsAttributeDescriptor DlmsImageTransferEnabled = new DlmsAttributeDescriptor(18, 5, 0, 0, 44, 0, 0, 255);
        private static readonly DlmsAttributeDescriptor DlmsImageTransferStatus = new DlmsAttributeDescriptor(18, 6, 0, 0, 44, 0, 0, 255);
        private static readonly DlmsAttributeDescriptor DlmsImageImageToActivateInfo = new DlmsAttributeDescriptor(18, 7, 0, 0, 44, 0, 0, 255);
        private static readonly DlmsAttributeDescriptor DlmsImageTransferInitiate = new DlmsAttributeDescriptor(18, 1, 0, 0, 44, 0, 0, 255);
        private static readonly DlmsAttributeDescriptor DlmsImageBlockTransfer = new DlmsAttributeDescriptor(18, 2, 0, 0, 44, 0, 0, 255);

        public TSMTestService()
        {
        }

        public string GetDeviceId()
        {
            return global::Tsm.Tsm.DeviceId.ToHexString();
        }

        public void ActivateLicense(byte[] activationKey)
        {
            global::Tsm.Tsm.SaveActivationData(global::Tsm.Tsm.ActivationMode.HandheldTerminalClient, activationKey);
        }

        private async Task ActivateLicenseAsync()
        {
            try
            {
                //ActivLibrary.ActivTsmLibrary(false);
                byte[] UID = global::Tsm.Tsm.DeviceId;

                await Task.Run(() =>
                {
                    try
                    {
                        global::Tsm.Tsm.DeleteActivationData();
                    }
                    catch (Exception ex)
                    {
                        _ = ex;
                    }
                });

                bool act = global::Tsm.Tsm.IsActivated;

                //global::Tsm.Tsm.SaveActivationData(global::Tsm.Tsm.ActivationMode.DataCollectorClient,
                //    BlackNova.SecretKey(global::Tsm.Tsm.LibraryVersion, global::Tsm.Tsm.ActivationMode.DataCollectorClient));

                if (!act && HHTs.TryGetValue(UID, out byte[] activationKey))
                    global::Tsm.Tsm.SaveActivationData(global::Tsm.Tsm.ActivationMode.HandheldTerminalClient, activationKey);
            }
            catch (Exception ex)
            {
                _ = ex.Message;
                throw;
            }
        }

        //private async Task<DLMSRemoteHLSData> PublicConnectionWithGetTestAsync(IUartConnection uartCnn, bool IM)
        //{
        //    DLMSRemoteHLSData data;

        //    using
        //    (
        //        var hdlc = await new HdlcBuilder(new HdlcAddress((byte)ClientId.Public), SamgasHdlcRemoteAddress)
        //        {
        //            MaxRetriesCount = 0,
        //            TimeoutMS = uint.MaxValue //2000
        //        }
        //        .ConnectAsync(uartCnn)
        //    )

        //    using (var llc = LlcBuilder.CreateChannel(hdlc))
        //    using (var dlms = await new DlmsBuilder.NoSecurity()
        //    {
        //        Conformance = DlmsConformance.Get | DlmsConformance.Select | DlmsConformance.MultipleReferences,
        //        TxMaxPDUSize = ushort.MaxValue,
        //        TimeoutMS = uint.MaxValue
        //    }.ConnectAsync(llc, new DlmsNoneSecurityMaterial(Units11291.SystemTitle.InstallerMaintainer)))
        //    {
        //        DlmsData ldn = await dlms.GetAsync(DlmsAttribLdn);
        //        DlmsData fc = await dlms.GetAsync(IM ? DlmsAttrIMFC : DlmsAttrMgmtFCOffline);

        //        data = new DLMSRemoteHLSData
        //        {
        //            Ldn = (byte[])ldn.Value,
        //            FC = (uint)fc.Value
        //        };

        //        TsmFactory.Logger.Debug("LDN (byte []): {0}", BitConverter.ToString(data.Ldn));
        //        TsmFactory.Logger.Debug("LDN (string): {0}" + Encoding.ASCII.GetString(data.Ldn));
        //        TsmFactory.Logger.Debug("Sys Title (byte []): {0}" + BitConverter.ToString(Units11291.SystemTitleFromLDN(data.Ldn)));
        //        TsmFactory.Logger.Debug("Sys Title (string): {0}" + Encoding.ASCII.GetString(Units11291.SystemTitleFromLDN(data.Ldn)));
        //    }

        //    return data;
        //}

        //Test connessione installer maintainer
        public Task<DlmsChannel> IMConnectionTestAsync()
        {
            throw new NotImplementedException();

            //    DlmsChannel dlms = null;

            //    //try
            //    //{
            //    //    //await ActivateLicenseAsync().ConfigureAwait(false);

            //    //    ICommDevice cd = await GetCommDevice();
            //    //    byte[] imCryptoKey;
            //    //    DLMSRemoteHLSData data;

            //    //    using (var uc = cd.Open())
            //    //    {
            //    //        await uc.ChangeUARTModeAsync(9600, 8, Parity.None, StopBits.One, false).ConfigureAwait(false);

            //    //        data = await PublicConnectionWithGetTestAsync(cd, true);

            //    //        // Apre un canale I/M
            //    //        var hdlc = await new HdlcBuilder(
            //    //            new HdlcAddress((byte)Units11291.ClientId.InstallerMaintainer),
            //    //            SamgasHdlcRemoteAddress
            //    //        )
            //    //        {
            //    //            MaxRetriesCount = 0,
            //    //            TimeoutMS = uint.MaxValue //2000
            //    //        }
            //    //        .ConnectAsync(uc);

            //    //        var llc = LlcBuilder.CreateChannel(hdlc);
            //    //        DlmsAesGcm128SecurityMaterial secMat = new DlmsAesGcm128SecurityMaterial(imCryptoKey, imCryptoKey, DlmsSecurityMaterialFlags.ShowKeyType | DlmsSecurityMaterialFlags.ShowServiceType, Units11291.SystemTitle.InstallerMaintainer, Units11291.SystemTitleFromLDN(data.Ldn), data.FC, data.FC, DlmsSecuritySuiteFeatures.Authentication | DlmsSecuritySuiteFeatures.Encryption);

            //    //        dlms = await new DlmsBuilder.Hls()
            //    //        {
            //    //            Conformance =
            //    //                DlmsConformance.Get | DlmsConformance.Set | DlmsConformance.Exec |
            //    //                DlmsConformance.Select | DlmsConformance.MultipleReferences |
            //    //                DlmsConformance.GenericProtection,
            //    //            TxMaxPDUSize = ushort.MaxValue,
            //    //            TimeoutMS = 10000,
            //    //            ClientId = (ClientId)Units11291.ClientId.InstallerMaintainer,
            //    //            UserId = 100,
            //    //        }
            //    //        .ConnectAsync(llc, secMat);
            //    //    }
            //    //}
            //    //catch (Exception ex)
            //    //{
            //    //    _ = ex;
            //    //}

            //    //return dlms;
            //    return Task.FromResult(dlms);
        }

        //private static async Task GetPDRTestAsync()
        //{
        //    var dlms = await IMConnectionTestAsync();

        //    DlmsData meterPointId = await dlms.GetAsync(DlmsRedeliveryPoint);

        //    TsmFactory.Logger.Debug("Value: {0}", meterPointId);
        //    Assert.NotEqual(string.Empty, meterPointId.Value);
        //    Assert.Equal(14, ((string)meterPointId.Value).Length);
        //}

        //public Task TestDlmsIM()
        //{
        //    return Task.Factory.StartNew(async () =>
        //    {
        //        try
        //        {
        //            var device = await GetCommDevice().ConfigureAwait(false);

        //            var remoteAddress = new HdlcAddress(1);

        //            byte[] KeyC = new byte[] { 0x4d, 0x59, 0x44, 0x55, 0x4d, 0x4d, 0x59, 0x47, 0x4c, 0x4f, 0x42, 0x41, 0x4c, 0x4b, 0x45, 0x59 };
        //            await TestDLMSOFManagementOpenIMWindowAsync(device, KeyC, remoteAddress).ConfigureAwait(false);

        //            Debug.WriteLine(string.Empty);
        //        }
        //        catch (Exception ex)
        //        {
        //            Debug.WriteLine(ex.GetType().Name);
        //        }
        //    }, TaskCreationOptions.LongRunning);
        //}

        //private async Task TestDLMSOFManagementOpenIMWindowAsync(ICommDevice commDev, byte[] mgKey, HdlcAddress remoteAddress)
        //{
        //    //var cd = await ObtainCommDevice().ConfigureAwait(false);
        //    //Logger log = new Logger("", InternalTraceLevel.Debug, txt);

        //    using (var uc = (commDev.Open())
        //    {
        //        await uc.ChangeUARTModeAsync(9600, 8, Parity.None, StopBits.One, false).ConfigureAwait(false);

        //        var hlsData = await TestRetrievePublicData(uc, remoteAddress).ConfigureAwait(false);

        //        Debug.WriteLine("Remote ST: {0}", hlsData.SystemTitle.ToHexString());

        //        // Apre la finestra manutenzione
        //        using (
        //            var hdlc = await new HdlcBuilder(
        //                new HdlcAddress((byte)Units11291.ClientId.Management),
        //                remoteAddress
        //            )
        //            {
        //                MaxRetriesCount = 0,
        //                TimeoutMS = uint.MaxValue //2000
        //            }
        //            .ConnectAsync(uc).ConfigureAwait(false)
        //        )
        //        using (var llc = LlcBuilder.Create(hdlc))
        //        using (
        //            var dlms = new DlmsBuilder.HLS(Units11291.SystemTitle.SAC, hlsData.SystemTitle, mgKey)
        //            {
        //                Conformance =
        //                    DlmsConformance.Get | DlmsConformance.Set | DlmsConformance.Exec |
        //                    DlmsConformance.Select | DlmsConformance.MultipleReferences |
        //                    DlmsConformance.GenericProtection,
        //                TxMaxPDUSize = ushort.MaxValue,
        //                StartingLocalFrameCounter = hlsData.MGOfflineFrameCounter
        //            }
        //            .CreatePreEstablished(llc)
        //        )
        //        {
        //            var imset = Asn1TypedValue.CreateStruct(
        //                Asn1TypedValue.CreateUnsigned(191),
        //                Asn1TypedValue.CreateDoubleLongUnsigned(
        //                    (uint)(System.DateTime.UtcNow.Subtract(new System.DateTime(1970, 1, 1))).TotalSeconds
        //                ),
        //                Asn1TypedValue.CreateLongUnsigned(ushort.MaxValue)
        //            );
        //            await dlms.SetAsync(DLMSATTRInstallerMaintainerSetup, imset).ConfigureAwait(false);
        //        }
        //    }
        //}

        //private static readonly DlmsAttributeDescriptor dlmsAttrLDN = new DlmsAttributeDescriptor(1, 2, 0, 0, 42, 0, 0, 255);
        //private static readonly DlmsAttributeDescriptor dlmsAttrIMFC = new DlmsAttributeDescriptor(1, 2, 0, 0, 43, 1, 3, 255);
        //private static readonly DlmsAttributeDescriptor dlmsAttrMGOLFC = new DlmsAttributeDescriptor(1, 2, 0, 1, 43, 1, 1, 255);

        private struct DLMSRemoteHLSData
        {
            //public byte[] Ldn;
            //public uint FC;
        }

        //private async Task<DLMSRemoteHLSData> TestRetrievePublicData(IConnectedLowerLayer lowerLayer, HdlcAddress remoteAddress)
        //{
        //    using (
        //        var hdlc = await new HdlcBuilder(new HdlcAddress((byte)Units11291.ClientId.Public), remoteAddress).ConfigureAwait(false)
        //        {
        //            MaxRetriesCount = 0,
        //            TimeoutMS = 2000
        //        }
        //        .ConnectAsync(lowerLayer)
        //    )
        //    using (var llc = LlcBuilder.Create(hdlc))
        //    using (
        //        var dlms = await new DlmsBuilder.NoSecurity()
        //        {
        //            Conformance = DlmsConformance.Get | DlmsConformance.Select | DlmsConformance.MultipleReferences,
        //            LocalSystemTitle = Units11291.SystemTitle.InstallerMaintainer,
        //            TxMaxPDUSize = ushort.MaxValue
        //        }
        //        .ConnectAsync(llc).ConfigureAwait(false)
        //    )
        //    {
        //        var data = new DLMSRemoteHLSData()
        //        {
        //            LDN = (byte[])await dlms.GetAsync(dlmsAttrLDN),
        //            IMFrameCounter = (uint)await dlms.GetAsync(dlmsAttrIMFC),
        //            MGOfflineFrameCounter = (uint)await dlms.GetAsync(dlmsAttrMGOLFC)
        //        };

        //        data.SystemTitle = Units11291.SystemTitleFromLDN(data.LDN);

        //        return data;
        //    }
        //}

        private static readonly DlmsAttributeDescriptor DLMSATTRInstallerMaintainerSetup =
            new DlmsAttributeDescriptor(1, 2, 0, 0, 94, 39, 30, 255);

        //private async Task<object> TestDLMSUniTSInstallerMaintainerAsync(ICommDevice commDev, byte[] imKey, HdlcAddress remoteAddress)
        //{
        //    using (var uc = commDev.Open())
        //    {
        //        await uc.ChangeUARTModeAsync(9600, 8, Parity.None, StopBits.One, false).ConfigureAwait(false);

        //        var hlsData = await TestRetrievePublicData(uc, remoteAddress).ConfigureAwait(false);

        //        //log.Info("Remote ST: {0}", hlsData.SystemTitle.ToHexString());

        //        // Apre un canale I/M
        //        using (
        //            var hdlc = await new HdlcBuilder(
        //                new HdlcAddress((byte)Units11291.ClientId.InstallerMaintainer),
        //                remoteAddress
        //            )
        //            {
        //                MaxRetriesCount = 0,
        //                TimeoutMS = uint.MaxValue //2000
        //            }
        //            .ConnectAsync(uc).ConfigureAwait(false)
        //        )
        //        using (var llc = LlcBuilder.Create(hdlc))
        //        using (
        //            var dlms = await new DlmsBuilder.HLS(Units11291.SystemTitle.InstallerMaintainer, hlsData.SystemTitle, imKey)
        //            {
        //                Conformance =
        //                    DlmsConformance.Get | DlmsConformance.Set | DlmsConformance.Exec |
        //                    DlmsConformance.Select | DlmsConformance.MultipleReferences |
        //                    DlmsConformance.GenericProtection,
        //                TxMaxPDUSize = ushort.MaxValue,
        //                StartingLocalFrameCounter = hlsData.IMFrameCounter
        //            }
        //            .ConnectAsync(llc).ConfigureAwait(false)
        //        )
        //        {
        //            var outcome=await dlms.GetAsync(dlmsAttrLDN, null).ConfigureAwait(false);
        //return outcome;
        //        }
        //    }
        //}

        public static class ActivLibrary
        {
            //public static void ActivTsmLibrary(bool persistent) =>  global::Tsm.TsmFactory.Instance.re.TsmFactory.Create(persistent);
        }

        private class ByteArrayEC : IEqualityComparer<byte[]>
        {
            public static readonly ByteArrayEC Instance = new ByteArrayEC();

            public bool Equals(byte[] l, byte[] r)
            {
                if (l.Length != r.Length)
                    return false;

                for (int i = 0; i < l.Length; ++i)
                    if (l[i] != r[i])
                        return false;

                return true;
            }

            public int GetHashCode(byte[] src)
            {
                if (src is null)
                    throw new ArgumentNullException("src");

                int hash = 0;

                foreach (byte b in src)
                {
                    hash ^= (hash >> 29) & 0x07;
                    hash <<= 3;
                    hash ^= b;
                }

                return hash;
            }
        }

        private static readonly Dictionary<byte[], byte[]> HHTs = new Dictionary<byte[], byte[]>(ByteArrayEC.Instance)
        {
            // Samsung Tab 4
            [new byte[] { 0x0D, 0xE1, 0x34, 0x20, 0xE5, 0x0C, 0x6D, 0x30, 0x70, 0x3F, 0xCC, 0x79, 0x3F, 0xC8, 0x32, 0x8D }] = new byte[] { 0xA3, 0xCF, 0xE2, 0xA7, 0x79, 0xAE, 0xE7, 0x4B, 0xE7, 0x28, 0x74, 0xB6, 0x3E, 0x2E, 0x5F, 0xB6 },
            // MI 5 Giampaolo
            [new byte[] { 0xC8, 0x2E, 0x6D, 0xBD, 0xCB, 0xE2, 0x33, 0x53, 0x77, 0x67, 0xD7, 0xF9, 0xBB, 0x70, 0x39, 0x81 }] = new byte[] { 0x1F, 0x78, 0x5E, 0xDB, 0x29, 0x74, 0xE3, 0x36, 0x78, 0x56, 0x40, 0xBC, 0xF6, 0x34, 0x09, 0xBC },
            // Samsung Tab 10.1 di Simone A.
            [new byte[] { 0xBD, 0x0D, 0x7F, 0xB6, 0x6B, 0x56, 0x32, 0x99, 0xC1, 0x45, 0x6C, 0x21, 0xEC, 0xD3, 0x57, 0x4C }] = new byte[] { 0xF7, 0x6E, 0x2E, 0xC9, 0xBE, 0x47, 0x0E, 0xD5, 0x4D, 0xAA, 0xE2, 0x60, 0x80, 0x25, 0x0B, 0x61 },
            // Emulatore Android_Accelerated_x86_Nougat di Giampaolo
            [new byte[] { 0x8F, 0x84, 0xA9, 0x14, 0xD3, 0x76, 0x4E, 0x4B, 0x71, 0x82, 0x60, 0xB5, 0x7D, 0x4D, 0xE8, 0x1B }] = new byte[] { 0xEF, 0xAE, 0x39, 0x3E, 0x6B, 0x1F, 0x0F, 0xA4, 0x6D, 0x3E, 0x03, 0x3B, 0x83, 0xC3, 0xE7, 0x3A },
            // S8 di Federico
            [new byte[] { 0xA4, 0xB8, 0x7E, 0x99, 0x55, 0xDD, 0x96, 0xCE, 0x69, 0x3A, 0x03, 0xCD, 0x83, 0x50, 0xE1, 0x1D }] = new byte[] { 0x2E, 0xC5, 0x9B, 0x43, 0x84, 0x03, 0xF3, 0x95, 0x2B, 0x67, 0xE5, 0x26, 0x9D, 0xA3, 0xE9, 0x26 },
            // Samsung Note8 con android 8.0 di Andrea
            [new byte[] { 0x99, 0x85, 0xB0, 0x14, 0xFB, 0x85, 0x99, 0xE8, 0x60, 0x98, 0x44, 0xD5, 0xEB, 0x1E, 0xD4, 0x29 }] = new byte[] { 0xEC, 0x22, 0x5A, 0x04, 0x88, 0xD0, 0x8B, 0x83, 0x15, 0x09, 0x16, 0xE1, 0xCC, 0x44, 0x10, 0xE1 },
            // Computer windows di Tommaso
            [new byte[] { 0x01, 0xC0, 0xDB, 0x25, 0x5E, 0x51, 0x6E, 0x90, 0x89, 0x64, 0x95, 0xA3, 0x98, 0x0A, 0xD8, 0x68 }] = new byte[] { 0x3E, 0x0B, 0xFA, 0xC4, 0xD0, 0x35, 0xC8, 0xF1, 0xEB, 0x8B, 0x42, 0x63, 0x15, 0x87, 0x97, 0x63 },
            // Samsung Galaxy Note 9 di Tommaso
            [new byte[] { 0x58, 0xF1, 0x79, 0x9F, 0x6F, 0xEA, 0x01, 0xC5, 0xEE, 0x2F, 0x62, 0x2C, 0x99, 0xB8, 0xB2, 0x47 }] = new byte[] { 0xDD, 0x69, 0xB9, 0xA6, 0x68, 0x66, 0x39, 0xB6, 0x80, 0x7D, 0xCE, 0x17, 0xBF, 0xBF, 0xC8, 0x17 },
            // Computer Windows 10 Davide
            [new byte[] { 0xA9, 0x3D, 0x64, 0x80, 0x5E, 0x40, 0x90, 0xA2, 0xFB, 0xFB, 0xAC, 0x2A, 0x0D, 0x95, 0x64, 0x1E }] = new byte[] { 0xD0, 0x6A, 0x32, 0xDB, 0xD6, 0x04, 0x6C, 0x2B, 0x7A, 0xBF, 0x88, 0x00, 0x48, 0x0C, 0x7A, 0x00 },
            // Huawei P20 lite Tommaso
            [new byte[] { 0x28, 0x67, 0x02, 0xc7, 0x38, 0x08, 0x85, 0xc7, 0x09, 0x5e, 0x36, 0x56, 0x80, 0x27, 0x2d, 0xd4 }] = new byte[] { 0xF5, 0xC3, 0x7D, 0x4D, 0xE1, 0x28, 0xB9, 0x83, 0xE1, 0xA3, 0x43, 0x63, 0x55, 0x95, 0x71, 0x63 },
            // MadonnaDelCarmine
            [new byte[] { 0xAB, 0xAE, 0xCD, 0x98, 0x2D, 0x1D, 0x9A, 0xAF, 0xBA, 0x78, 0xD1, 0x1C, 0x5C, 0x17, 0x74, 0x12 }] = new byte[] { 0x80, 0x69, 0x17, 0x9E, 0x33, 0xE7, 0x11, 0x2C, 0x96, 0xD0, 0xE9, 0xC0, 0x85, 0x02, 0xE3, 0xC0 }
        };
    }
}
#endif