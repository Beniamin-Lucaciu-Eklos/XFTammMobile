using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Tsm;
using Tsm.Comm;
using Tsm.Dlms;
using Tsm.Dlms.Security;
using Tsm.Dlms.Type;
using Xunit;

namespace Test.Functional
{
    public class BaseTest : IDisposable
    {
        //protected const string ComPortName = "COM3";
        //protected const string ComPortName = "COM11";
        //protected const string ComPortName = "WBR Walkby";
        //protected const string ComPortName = "COM18";
        //protected const string ComPortName = "KMK119";
        //protected const string ComPortName = "USB KMK216";
        //protected const string ComPortName = "KMK116";
        //protected const string ComPortName = "TW";
        //protected const string ComPortName = "MBWBLUE";
        protected const string ComPortName = "SSM-USA";

        protected uint MaxRetries = 5;

        public BaseTest()
            : this(Timeout.InfiniteTimeSpan)
        {
        }

        public BaseTest(TimeSpan defaultTimeout)
        {
            DefaultTimeout = defaultTimeout;
            DefaultOpenTimeout = TimeSpan.FromSeconds(10);
            DefaultCloseTimeout = TimeSpan.FromSeconds(10);

            try
            {
                TsmFactory.Logger = new TestLogger();

                ActivLibrary.ActivTsmLibrary(true);
                byte[] UID = Tsm.Tsm.DeviceId;

                TsmFactory.Logger.Debug("UID: {0}", BitConverter.ToString(UID));


                /**/
                //Test Delete/Create License
                TryDeleteActivationData();

                bool act = Tsm.Tsm.IsActivated;

                if (!act && HHTs.TryGetValue(UID, out byte[] ActivationKey))
                    Tsm.Tsm.SaveActivationData(Tsm.Tsm.ActivationMode.HandheldTerminalClient, ActivationKey);

                //Assert.True(Tsm.Tsm.IsActivated);
                /**/
            }
            catch (Exception ex)
            {
                string err = ex.Message;
                throw;
            }
        }

        protected TrnTimedCancellationTokenSource BuildTimedCancellationTokenSource()
        {
            return BuildTimedCancellationTokenSource(DefaultTimeout);
        }

        protected TrnTimedCancellationTokenSource BuildTimedCancellationTokenSource(TimeSpan timeout)
        {
            return new TrnTimedCancellationTokenSource(timeout);
        }

        protected TimeSpan DefaultOpenTimeout { get; set; }

        protected TimeSpan DefaultCloseTimeout { get; set; }

        protected TimeSpan DefaultTimeout { get; set; }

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
                if (src == null)
                    throw new ArgumentNullException(nameof(src));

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

        static void TryDeleteActivationData()
        {
            try
            {
                Tsm.Tsm.DeleteActivationData();
            }
            catch (Exception ex)
            {
                TsmFactory.Logger.Debug(ex);
            }
        }

        public virtual void Dispose()
        {
            TryDeleteActivationData();
        }

        public static byte[] StrToByteArray(string s)
        {
            int len = s.Length;
            byte[] raw = new byte[len];

            for (int idx = 0; idx < len; ++idx)
                raw[idx] = (byte)s[idx];
            return raw;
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
            // Computer Windows 10 Emanuele
            [new byte[] { 0xF2, 0x3B, 0xCB, 0x34, 0x0F, 0xFF, 0xB8, 0x17, 0x0A, 0x69, 0x68, 0xE1, 0xF0, 0xD0, 0xE0, 0xA2 }] = new byte[] { 0x69, 0x3F, 0x2B, 0x7D, 0x72, 0xEF, 0x39, 0x81, 0x62, 0x56, 0x82, 0x2D, 0xBF, 0xE4, 0x8F, 0x2D },
            // Samsung Galaxy S21 Emanuele
            [new byte[] { 0x4E, 0xCD, 0x24, 0x52, 0x9B, 0xEC, 0xB8, 0x9B, 0xAE, 0xE5, 0xB8, 0xB3, 0xFF, 0x1D, 0x0E, 0x95 }] = new byte[] { 0x37, 0x4E, 0x6A, 0xC0, 0x53, 0x9C, 0x23, 0xCB, 0x52, 0xD1, 0x49, 0x1A, 0xF2, 0x41, 0x3A, 0x1A },
            // PC Giuseppe
            [new byte[] { 0xBE, 0x8B, 0x9E, 0xE3, 0x19, 0x19, 0x77, 0x4B, 0x2D, 0x79, 0xAD, 0x21, 0xDA, 0x7F, 0x34, 0xB0 }] = new byte[] { 0x1D, 0xBB, 0x2C, 0xCB, 0x43, 0xD8, 0x1A, 0x8E, 0x06, 0x0C, 0x3F, 0x93, 0x73, 0x78, 0x82, 0x93 },
            // Samsung Galaxy S21 Tommaso
            [new byte[] { 0x56, 0xCB, 0x75, 0x61, 0x2E, 0xC1, 0xF6, 0x07, 0xF9, 0x0E, 0x18, 0x67, 0x74, 0x89, 0x45, 0x82 }] = new byte[] { 0x29, 0xBB, 0x6D, 0x4C, 0x3D, 0xFB, 0xE6, 0xB9, 0x65, 0xB7, 0x39, 0x38, 0x0D, 0x76, 0x67, 0x38 },
            // Samsung Galaxy S21 Antonio
            [new byte[] { 0xA7, 0x8E, 0x03, 0x41, 0x45, 0x10, 0x2E, 0xC5, 0xC3, 0x1F, 0xED, 0x91, 0x6D, 0x6B, 0xB4, 0xBC }] = new byte[] { 0x7B, 0x3C, 0xB0, 0xC1, 0x18, 0xDA, 0x44, 0x58, 0x4F, 0x20, 0x08, 0x6D, 0x45, 0x8D, 0x07, 0x6D },
            [new byte[] { 0x1A, 0xDC, 0x3F, 0x38, 0xFE, 0x65, 0x4C, 0x68, 0xC1, 0x54, 0x5E, 0x05, 0x33, 0xB7, 0x99, 0x67 }] = new byte[] { 0xBA, 0x84, 0xF4, 0x28, 0xCD, 0xFD, 0xDA, 0x33, 0xE5, 0x66, 0x05, 0xDF, 0x7E, 0xC9, 0xCE, 0xDE },
            // Samsung A40 Clyde
            [new byte[] { 0xC3, 0x02, 0xF5, 0x84, 0x44, 0x00, 0xAC, 0x2D, 0x4C, 0x8C, 0x72, 0x09, 0x2E, 0x5E, 0x8F, 0x38 }] = new byte[] { 0x2D, 0x41, 0x7C, 0xB9, 0x3E, 0xC3, 0x0E, 0xF0, 0x80, 0x1E, 0x11, 0xE3, 0xBF, 0xBC, 0xA7, 0xE2 },
            [new byte[] { 0x90, 0xE0, 0xFD, 0xB4, 0x16, 0x41, 0x90, 0x1F, 0xF5, 0x27, 0x16, 0x49, 0xE5, 0xDD, 0xC6, 0x3D }] = new byte[] { 0x1A, 0x64, 0xBC, 0x00, 0xEF, 0xA9, 0x2F, 0xA1, 0x97, 0xA4, 0xC8, 0x01, 0xBB, 0x8E, 0xD3, 0x01 },
            //Samsung S23 Tommaso
            [new byte[] { 0xC5, 0x0E, 0x19, 0x43, 0xBB, 0x65, 0x8F, 0x2B, 0x89, 0xDB, 0x9A, 0x7D, 0xFA, 0xEB, 0x52, 0xB4 }] = new byte[] { 0x30, 0x38, 0x18, 0x8B, 0xD0, 0x43, 0x35, 0x47, 0x72, 0x62, 0xFA, 0x6C, 0x73, 0x0A, 0x30, 0x6D },
            //Samsung S23 Emanuele
            [new byte[] { 0x10, 0x73, 0x4B, 0x93, 0x2A, 0x46, 0x63, 0x2B, 0xCC, 0x94, 0xB9, 0x5F, 0xE0, 0x60, 0xC8, 0x7D }] = new byte[] { 0x76, 0x8A, 0x5D, 0xA0, 0xDF, 0x38, 0xB0, 0xCB, 0x56, 0xC3, 0xE6, 0xF5, 0xBA, 0x9B, 0xED, 0xF5 },
            //Samsung S23 Giuseppe
            [new byte[] { 0x82, 0xAE, 0x44, 0x35, 0x73, 0x2A, 0x44, 0x35, 0x3F, 0xE1, 0xE7, 0x6B, 0xB4, 0x39, 0x30, 0xDE }] = new byte[] { 0x64, 0xA1, 0xC8, 0xFA, 0x14, 0xA6, 0x7E, 0xB9, 0xE8, 0xAE, 0xC7, 0xBC, 0x1E, 0xBE, 0x0C, 0xBD },
            // PC Tommaso
            [new byte[] { 0x3C, 0x00, 0xF5, 0x2D, 0x25, 0x18, 0x7D, 0x49, 0xEE, 0xCB, 0x25, 0x51, 0xCD, 0x31, 0x69, 0x03 } ] = new byte[] { 0x00, 0x88, 0xC7, 0xD2, 0x8B, 0xA7, 0xC6, 0x31, 0x25, 0x2A, 0xB0, 0x73, 0x76, 0x68, 0xEE, 0x73 },
            // IPhone Tommaso (finto: lo uid è sempre 0)
            [new byte[] { 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00 }] = new byte[] { 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00 }
        };

        public static Task<byte[]> LookupMeterInfoAsync(byte[] ldn, int index)
        {
            Task<byte[]> meterInfo = ActivLibrary.LookupMeterInfoAsync(ldn, index);

            return meterInfo;
        }

        /// <summary>
        /// Obtain a COM device instance.
        /// </summary>
        /// <param name="portName">COM port name (e.g. COM3)</param>
        /// <returns></returns>
        public static Task<ICommDevice> ObtainCommDeviceAsync(CancellationToken cancellationToken)
        {
            return ObtainCommDeviceAsync(ComPortName, null, null, cancellationToken);
        }

#if false
        /// <summary>
        /// Obtain a COM device instance.
        /// </summary>
        /// <param name="portName">COM port name (e.g. COM3)</param>
        /// <returns></returns>
        public static async Task<ICommDevice> ObtainCommDeviceAsync(string portName = ComPortName,
                                                                    CommInterface? commInterface = null,
                                                                    TimeSpan? timeout = null,
                                                                    CancellationToken cancellationToken = default(CancellationToken))
        {
            var deviceDiscover = new CommDevicesDiscover();

            await using (deviceDiscover)
            {
                await deviceDiscover.StartAsync();

                ICommDevice device;

                if (!string.IsNullOrEmpty(portName))
                {
                    device = await deviceDiscover.WaitForAsync(portName, commInterface, timeout ?? Timeout.InfiniteTimeSpan, cancellationToken);
                }
                else
                {
                    device = await deviceDiscover.WaitForFirstAsync(timeout ?? Timeout.InfiniteTimeSpan, cancellationToken);
                }

                return device;
            }
        }

#else
        /// <summary>
        /// Obtain a COM device instance.
        /// </summary>
        /// <param name="portName">COM port name (e.g. COM3)</param>
        /// <returns></returns>
        public static async Task<ICommDevice> ObtainCommDeviceAsync(string portName = ComPortName,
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
                                IEnumerable<ICommDevice> deviceList = deviceDiscoverEvent.Devices.Where((device) => device.Name.StartsWith(ComPortName));
                                if (deviceList.Count() > 0)
                                    tcsDevice.TrySetResult(deviceList.First());

                            };
                            await deviceDiscover.StartAsync();

                            ICommDevice device = deviceDiscover.GetDiscoveredDevices().Where((device) => device.Name.StartsWith(ComPortName)).FirstOrDefault();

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
#endif

        public DlmsOctetString BuildClockOctetString(DateTime date)
        {
            DlmsDateTime dlmsDate = new DlmsDateTime(date);

            return new DlmsOctetString((byte)(dlmsDate.Value.Year >> 8),
                                       (byte)(dlmsDate.Value.Year & 0xff),
                                       (byte)dlmsDate.Value.Month,
                                       dlmsDate.Value.DayOfMonth,
                                       (byte)dlmsDate.Value.DayOfWeek,
                                       //(byte)DlmsDateTimeConstants.DayOfWeek.NotSpecified,//DayOfWeek
                                       dlmsDate.Value.Hour,
                                       dlmsDate.Value.Minute,
                                       dlmsDate.Value.Second,
                                       0,//Hundredths
                                       0,//Deviation
                                       60,//Deviation
                                       0);//Status
                                          //0x80,
                                          //0x00,
                                          //0x80);
                                          //(byte)DlmsDateTimeConstants.Status.NotSpecified,//Deviation
                                          //(byte)DlmsDateTimeConstants.Status.NotSpecified,//Deviation
                                          //(byte)DlmsDateTimeConstants.Status.NotSpecified);//Status
        }

        public DlmsAesGcm128SecurityMaterial GetDlmsSecMat(byte[] criptoKey, byte[] ldn, uint FC, Units11291.ClientId associationId)
        {
            return new DlmsAesGcm128SecurityMaterial(
                       criptoKey,
                       criptoKey,
                       DlmsSecurityMaterialFlags.ShowKeyType | DlmsSecurityMaterialFlags.ShowServiceType,
                       associationId == Units11291.ClientId.InstallerMaintainer ? Units11291.SystemTitle.InstallerMaintainer : Units11291.SystemTitle.Management,
                       Units11291.SystemTitleFromLDN(ldn),
                       FC,
                       FC,
                       0,
                       DlmsSecuritySuiteFeatures.Encryption | DlmsSecuritySuiteFeatures.Authentication);
        }
    }
}
