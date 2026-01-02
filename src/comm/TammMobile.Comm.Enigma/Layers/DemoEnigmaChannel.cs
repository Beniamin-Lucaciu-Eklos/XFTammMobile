using TammMobile.Comm.Enigma.Attributes.DroneKompact;
using TammMobile.Comm.Enigma.Attributes.EnigmaBase;
using TammMobile.Comm.Enigma.Types;
using TammMobile.Comm.Enigma.Types.DroneKompact;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;
using TammMobile.Core.Devices;
using Terranova.CrossPlatform.Core.Abstractions;
using Tsm;

namespace TammMobile.Comm.Enigma.Layers
{
    public class DemoEnigmaChannel : IEnigmaChannel
    {
        public T Exchange<T>(byte functionID, byte structureID, byte[] key, bool encrypt, IWriteable requestData, T responseHolder) where T : IReadable
        {
            EnigmaFieldBase attribute = responseHolder as EnigmaFieldBase;
            Function f = (Function)functionID;
            switch (f)
            {
                case Function.Poll:
                    Thread.Sleep(200);
                    Read(attribute);
                    break;

                case Function.Program:
                    Thread.Sleep(200);
                    Write(attribute);
                    break;

                default:
                    throw new NotImplementedException();
            }

            return default(T);
        }

        private void Read(EnigmaFieldBase attribute)
        {
            switch (attribute.StructureID)
            {
                case 0x60:
                    AnagraficaDispositivoAttribute ad = attribute as AnagraficaDispositivoAttribute;
                    ad.Value.GetValuesFrom(Store.Instance.AnagraficaDispositivo);
                    break;

                case 0x61:
                    DeviceDiagnosticsAttribute dd = attribute as DeviceDiagnosticsAttribute;
                    Store.Instance.ToggleDeviceDiagnostics0x61();
                    dd.Value.GetValuesFrom(Store.Instance.DeviceDiagnostics);
                    break;

                case 0x62:
                    DeviceStatusAttribute dvStatus = attribute as DeviceStatusAttribute;
                    dvStatus.Value.GetValuesFrom(Store.Instance.DeviceStatus);
                    break;

                case 0x63:
                    Channel1ConfigurationAttribute ch1Configuration = attribute as Channel1ConfigurationAttribute;
                    ch1Configuration.Value.GetValuesFrom(Store.Instance.Channel1Configuration);
                    break;

                case 0x64:
                    Channel2ConfigurationAttribute ch2Configuration = attribute as Channel2ConfigurationAttribute;
                    ch2Configuration.Value.GetValuesFrom(Store.Instance.Channel2Configuration);
                    break;

                case 0x65:
                    Channel3ConfigurationAttribute ch3Configuration = attribute as Channel3ConfigurationAttribute;
                    ch3Configuration.Value.GetValuesFrom(Store.Instance.Channel3Configuration);
                    break;

                case 0x66:
                    Channel4ConfigurationAttribute ch4Configuration = attribute as Channel4ConfigurationAttribute;
                    ch4Configuration.Value.GetValuesFrom(Store.Instance.Channel4Configuration);
                    break;

                case 0x67:
                    Channel5ConfigurationAttribute ch5Configuration = attribute as Channel5ConfigurationAttribute;
                    ch5Configuration.Value.GetValuesFrom(Store.Instance.Channel5Configuration);
                    break;

                case 0x68:
                    Channel6ConfigurationAttribute ch6Configuration = attribute as Channel6ConfigurationAttribute;
                    ch6Configuration.Value.GetValuesFrom(Store.Instance.Channel6Configuration);
                    break;

                case 0x69:
                    Channel7ConfigurationAttribute ch7Configuration = attribute as Channel7ConfigurationAttribute;
                    ch7Configuration.Value.GetValuesFrom(Store.Instance.Channel7Configuration);
                    break;

                case 0x6A:
                    Channel8ConfigurationAttribute ch8Configuration = attribute as Channel8ConfigurationAttribute;
                    ch8Configuration.Value.GetValuesFrom(Store.Instance.Channel8Configuration);
                    break;

                case 0x6B:
                    Channel9ConfigurationAttribute ch9Configuration = attribute as Channel9ConfigurationAttribute;
                    ch9Configuration.Value.GetValuesFrom(Store.Instance.Channel9Configuration);
                    break;

                case 0x6C:
                    Channel10ConfigurationAttribute ch10Configuration = attribute as Channel10ConfigurationAttribute;
                    ch10Configuration.Value.GetValuesFrom(Store.Instance.Channel10Configuration);
                    break;

                case 0x6D:
                    Channel11ConfigurationAttribute ch11Configuration = attribute as Channel11ConfigurationAttribute;
                    ch11Configuration.Value.GetValuesFrom(Store.Instance.Channel11Configuration);
                    break;

                case 0x6E:
                    Channel12ConfigurationAttribute ch12Configuration = attribute as Channel12ConfigurationAttribute;
                    ch12Configuration.Value.GetValuesFrom(Store.Instance.Channel12Configuration);
                    break;

                case 0x75:
                    GprsCommunicationAttribute gprs = attribute as GprsCommunicationAttribute;
                    gprs.Value.GetValuesFrom(Store.Instance.Gprs);
                    break;

                case 0x76:
                    DataAndSmsPhoneNumbersAttribute addresses = attribute as DataAndSmsPhoneNumbersAttribute;
                    addresses.Value.GetValuesFrom(Store.Instance.Addresses);
                    break;

                case 0x77:
                    ModemConfigurationAttribute modem = attribute as ModemConfigurationAttribute;
                    modem.Value.GetValuesFrom(Store.Instance.Modem);
                    break;

                case 0x78:
                    ((StatisticChannelsLog1Attribute)attribute).Value.GetValuesFrom(Store.Instance.StatisticChannelsLog1);
                    break;

                case 0x79:
                    ((StatisticChannelsLog2Attribute)attribute).Value.GetValuesFrom(Store.Instance.StatisticChannelsLog2);
                    break;

                case 0x7A:
                    ((StatisticChannelsLog3Attribute)attribute).Value.GetValuesFrom(Store.Instance.StatisticChannelsLog3);
                    break;

                case 0x7B:
                    ((ContinuousChannelsLog1Attribute)attribute).Value.GetValuesFrom(Store.Instance.ContinuousChannelsLog1);
                    break;

                case 0x7C:
                    ((ContinuousChannelsLog2Attribute)attribute).Value.GetValuesFrom(Store.Instance.ContinuousChannelsLog2);
                    break;

                case 0x7D:
                    ((ContinuousChannelsLog3Attribute)attribute).Value.GetValuesFrom(Store.Instance.ContinuousChannelsLog3);
                    break;

                case 0x96:
                    SettingsModeAndPowerModeAttribute settingsModeAndPowerMode = attribute as SettingsModeAndPowerModeAttribute;
                    settingsModeAndPowerMode.Value.GetValuesFrom(Store.Instance.SettingsModeAndPowerMode);
                    break;

                case 0xC0:
                    UploadFirmwareStatusAttribute uploadFirmwareStatus = attribute as UploadFirmwareStatusAttribute;
                    uploadFirmwareStatus.Value.GetValuesFrom(Store.Instance.UploadFirmwareStatus);
                    break;

                default:
                    throw new ArgumentException("Invalid StructureID " + attribute.StructureID.ToString());
            }
        }

        private void Write(EnigmaFieldBase attribute)
        {
            switch (attribute.StructureID)
            {
                case 0x26:
                    //dummy case PostCardReasonAttribute attrPcr = attribute as PostCardReasonAttribute;
                    break;

                case 0x60:
                    AnagraficaDispositivoAttribute attrAD = attribute as AnagraficaDispositivoAttribute;
                    Store.Instance.AnagraficaDispositivo.GetValuesFrom(attrAD.Value, true);
                    break;

                case 0x61:
                    DeviceDiagnosticsAttribute attrDiagnostics = attribute as DeviceDiagnosticsAttribute;
                    Store.Instance.DeviceDiagnostics.GetValuesFrom(attrDiagnostics.Value, true);
                    break;

                case 0x62:
                    DeviceStatusAttribute attrStatus = attribute as DeviceStatusAttribute;
                    Store.Instance.DeviceStatus.GetValuesFrom(attrStatus.Value, true);
                    break;

                case 0x63:
                    Store.Instance.Channel1Configuration.GetValuesFrom(((Channel1ConfigurationAttribute)attribute).Value, true);
                    break;

                case 0x64:
                    Store.Instance.Channel2Configuration.GetValuesFrom(((Channel2ConfigurationAttribute)attribute).Value, true);
                    break;

                case 0x65:
                    Store.Instance.Channel3Configuration.GetValuesFrom(((Channel3ConfigurationAttribute)attribute).Value, true);
                    break;

                case 0x66:
                    Store.Instance.Channel4Configuration.GetValuesFrom(((Channel4ConfigurationAttribute)attribute).Value, true);
                    break;

                case 0x67:
                    Store.Instance.Channel5Configuration.GetValuesFrom(((Channel5ConfigurationAttribute)attribute).Value, true);
                    break;

                case 0x68:
                    Store.Instance.Channel6Configuration.GetValuesFrom(((Channel6ConfigurationAttribute)attribute).Value, true);
                    break;

                case 0x69:
                    Store.Instance.Channel7Configuration.GetValuesFrom(((Channel7ConfigurationAttribute)attribute).Value, true);
                    break;

                case 0x6A:
                    Store.Instance.Channel8Configuration.GetValuesFrom(((Channel8ConfigurationAttribute)attribute).Value, true);
                    break;

                case 0x6B:
                    Store.Instance.Channel9Configuration.GetValuesFrom(((Channel9ConfigurationAttribute)attribute).Value, true);
                    break;

                case 0x6C:
                    Store.Instance.Channel10Configuration.GetValuesFrom(((Channel10ConfigurationAttribute)attribute).Value, true);
                    break;

                case 0x6D:
                    Store.Instance.Channel11Configuration.GetValuesFrom(((Channel11ConfigurationAttribute)attribute).Value, true);
                    break;

                case 0x6E:
                    Store.Instance.Channel12Configuration.GetValuesFrom(((Channel12ConfigurationAttribute)attribute).Value, true);
                    break;

                case 0x75:
                    GprsCommunicationAttribute attrGprs = attribute as GprsCommunicationAttribute;
                    Store.Instance.Gprs.GetValuesFrom(attrGprs.Value, true);
                    break;

                case 0x76:
                    DataAndSmsPhoneNumbersAttribute attrAddresses = attribute as DataAndSmsPhoneNumbersAttribute;
                    Store.Instance.Addresses.GetValuesFrom(attrAddresses.Value, true);
                    break;

                case 0x77:
                    ModemConfigurationAttribute attrModem = attribute as ModemConfigurationAttribute;
                    Store.Instance.Modem.GetValuesFrom(attrModem.Value, true);
                    break;

                case 0x78:
                    Store.Instance.StatisticChannelsLog1.GetValuesFrom(((StatisticChannelsLog1Attribute)attribute).Value, true);
                    break;

                case 0x79:
                    Store.Instance.StatisticChannelsLog2.GetValuesFrom(((StatisticChannelsLog2Attribute)attribute).Value, true);
                    break;

                case 0x7A:
                    Store.Instance.StatisticChannelsLog3.GetValuesFrom(((StatisticChannelsLog3Attribute)attribute).Value, true);
                    break;

                case 0x7B:
                    Store.Instance.ContinuousChannelsLog1.GetValuesFrom(((ContinuousChannelsLog1Attribute)attribute).Value, true);
                    break;

                case 0x7C:
                    Store.Instance.ContinuousChannelsLog2.GetValuesFrom(((ContinuousChannelsLog2Attribute)attribute).Value, true);
                    break;

                case 0x7D:
                    Store.Instance.ContinuousChannelsLog3.GetValuesFrom(((ContinuousChannelsLog3Attribute)attribute).Value, true);
                    break;

                case 0x96:
                    SettingsModeAndPowerModeAttribute attrSettingsModeAndPowerMode = attribute as SettingsModeAndPowerModeAttribute;
                    Store.Instance.SettingsModeAndPowerMode.GetValuesFrom(attrSettingsModeAndPowerMode.Value, true);
                    break;

                default:
                    throw new ArgumentException("Invalid StructureID " + attribute.StructureID.ToString());
            }
        }

        public void Dispose()
        {
            //nothing to do here
        }

        private class Store
        {
            private static readonly Lazy<Store> _instance = new Lazy<Store>(() => new Store());

            public static Store Instance { get { return _instance.Value; } }

            private Store()
            {
                Initialize();
            }

            private void Initialize()
            {
                SetupAnagraficaDispositivo0x60();
                SetupDeviceStatus0x62();
                SetupGprs0x75();
                SetupAddresses0x76();
                SetupModem0x77();
                SetupSettingsModeAndPowerMode0x96();
                SetupChannelsConfiguration0x63();
                SetupDeviceDiagnostics0x61();
                SetupUploadFirmwareStatus0xC0();
                SetupStatisticChannelsLogs();
                SetupContinuousChannelsGroupLogs();
            }

            private void SetupAnagraficaDispositivo0x60()
            {
                AnagraficaDispositivo = new AnagraficaDispositivoStructure();
                AnagraficaDispositivo.QFirmwareVersion.Value = new byte[] { 1, 2, 0, 0, 0, 99 };
                AnagraficaDispositivo.Unused1 = new byte[AnagraficaDispositivoStructure.Unused1Length];
                AnagraficaDispositivo.QSerialNumber.Value = "Kompact serial number";
                AnagraficaDispositivo.QEndOfMetrologicDay.Value = 6;
                AnagraficaDispositivo.QDisco.Value = Encoding.ASCII.GetBytes("123");
                AnagraficaDispositivo.QAuthorityCode.Value = "1234567891011123456789101";
                AnagraficaDispositivo.QGEOCoord.Value = new Tsm.TShield.DataType.GeoCoord(47.046501, 21.918944);
                AnagraficaDispositivo.QCustomerCode.Value = Encoding.ASCII.GetBytes("0057");
            }

            private void SetupDeviceStatus0x62()
            {
                DeviceStatus = new DeviceStatusStructure();

                DeviceStatus.QDateTime.Value = new byte[] { 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0 };

                byte gsmSignal = 30;
                DeviceStatus.QModemStatus.Value = new byte[11] { 0x2, gsmSignal, 3, 4, 5, 6, 7, 8, 9, 3, 4 };//modem status blocked

                var demo1 = new float[] { 1.1f, 1.2f, 1.3f, 1.4f, 1.5f, 1.6f, 2.1f, 2.2f, 2.3f, 2.4f, 2.5f, 2.6f };
                //DeviceStatus.QReadingsStatus.Value = demo1.SelectMany(x => BitConverter.GetBytes(x)).ToArray();
            }

            private void SetupGprs0x75()
            {
                Gprs = new GprsCommunicationStructure();

                Gprs.QGprsPrimaryClientNumber.Value = new byte[] { 0xC0, 0xA8, 0x01, 0x01, 0x13, 0x88, 0x00 };
                Gprs.QGprsConnectionParams.Value = Encoding.ASCII.GetBytes("apn" + '\0' + "user" + '\0' + "pass" + '\0');
            }

            private void SetupAddresses0x76()
            {
                Addresses = new DataAndSmsPhoneNumbersStructure();

                Addresses.QPrimaryDataClientNumber.Value = Encoding.ASCII.GetBytes("+393476156226");
                Addresses.QSMSMainClientNumber.Value = Encoding.ASCII.GetBytes("+393476156227");
                Addresses.QSMSAlarmsClientNumber.Value = Encoding.ASCII.GetBytes("+393476156228");
                Addresses.QSMSPostcardsClientNumber.Value = Encoding.ASCII.GetBytes("+393476156229");
            }

            private void SetupModem0x77()
            {
                Modem = new ModemConfigurationStructure();
                Modem.QSimPhoneNumber.Value = Encoding.ASCII.GetBytes("+401127156726");
                Modem.QSimPin.Value = Encoding.ASCII.GetBytes("1234");
                Modem.QTelephoneOperatorsRoamingCodes.Value = Encoding.ASCII.GetBytes("22610123501567082950");
                Modem.QBlockCodes.Value = new byte[] { 0, 1, 0, 10 };
                Modem.QGsmNetworkCouplingStrategy.Value = 0x03;
                Modem.QPowerOnMonthlyStrategy.Value = new byte[] { 1, 1, 1, 1 };

                using (MemoryStream dsModemPowerOnStrategy = new MemoryStream())
                {
                    dsModemPowerOnStrategy.WriteByte(0);
                    //dsModemPowerOnStrategy.WriteBEUShort(360);
                    //dsModemPowerOnStrategy.WriteBytes(new byte[ModemPowerOnStrategyAtEndOfMetrologicalDay.UntouchableBytesSize],
                    //                                    ModemPowerOnStrategyAtEndOfMetrologicalDay.UntouchableBytesSize);
                    dsModemPowerOnStrategy.Seek(0, SeekOrigin.Begin);
                    Modem.QModemPowerOnStrategyAtEndOfMetrologicalDay.Value = new ModemPowerOnStrategyAtEndOfMetrologicalDay(dsModemPowerOnStrategy);
                }
            }

            private void SetupSettingsModeAndPowerMode0x96()
            {
                //SettingsModeAndPowerMode = new SettingsModeAndPowerModeStructure();
                //SettingsModeAndPowerMode.QDeviceWorkingMode.Value = 0x01;
                //SettingsModeAndPowerMode.QDevicePowerSupplyMode.Value = 0x01;
            }

            private void SetupDeviceDiagnostics0x61()
            {
                DeviceDiagnostics = new DiagnosticsStructure();
                //DeviceDiagnostics.QBatteryPercent.Value = 1;
                DeviceDiagnostics.QDeviceStatus.Value = 0x1;
                DeviceDiagnostics.QCurrentDeviceDiagnostics.Value = 0;
            }

            public void ToggleDeviceDiagnostics0x61()
            {
                ulong newValue = DeviceDiagnostics.QCurrentDeviceDiagnostics.Value;

                if (newValue == 0)
                    newValue = 1;
                else
                {
                    newValue = newValue << 1;
                    if (newValue > ushort.MaxValue)
                        newValue = 0;
                }

                DeviceDiagnostics.QCurrentDeviceDiagnostics.Value = (ushort)newValue;
            }

            private byte[] GetChannelConfigurationValue(byte channelEnableStatus,
                                                        ushort samplingInterval,
                                                        float minimumThresholdAlarmActivation,
                                                        float maximumThresholdAlarmActivation)
            {
                byte[] channelConfigurationValue = new byte[21];

                channelConfigurationValue[0] = channelEnableStatus;

                var bySamplingInterval = BitConverter.GetBytes(samplingInterval);
                if (BitConverter.IsLittleEndian)
                    Array.Reverse(bySamplingInterval);
                System.Buffer.BlockCopy(bySamplingInterval, 0, channelConfigurationValue, 1, 2);

                byte[] byMinimumThresholdAlarmActivation;

                using (Stream dsValue = new MemoryStream())
                {
                    //dsValue.WriteBEMiniFloat(minimumThresholdAlarmActivation);
                    byMinimumThresholdAlarmActivation = dsValue.ToArray();
                }

                System.Buffer.BlockCopy(byMinimumThresholdAlarmActivation, 0, channelConfigurationValue, 12, 2);

                byte[] byMaximumThresholdAlarmActivation;

                using (Stream dsValue = new MemoryStream())
                {
                    //dsValue.WriteBEMiniFloat(maximumThresholdAlarmActivation);
                    byMaximumThresholdAlarmActivation = dsValue.ToArray();
                }

                System.Buffer.BlockCopy(byMaximumThresholdAlarmActivation, 0, channelConfigurationValue, 16, 2);

                return channelConfigurationValue;
            }

            private void SetupChannelsConfiguration0x63()
            {
                Channel1Configuration = new ChannelConfigurationStructure();
                Channel1Configuration.QChannelConfiguration.Value = GetChannelConfigurationValue(1, 20, 1, 1.1f);

                Channel2Configuration = new ChannelConfigurationStructure();
                Channel2Configuration.QChannelConfiguration.Value = GetChannelConfigurationValue(1, 11, 2, 1.2f);

                Channel3Configuration = new ChannelConfigurationStructure();
                Channel3Configuration.QChannelConfiguration.Value = GetChannelConfigurationValue(1, 13, 3, 1.3f);

                Channel4Configuration = new ChannelConfigurationStructure();
                Channel4Configuration.QChannelConfiguration.Value = GetChannelConfigurationValue(1, 22, 4, 1.4f);

                Channel5Configuration = new ChannelConfigurationStructure();
                Channel5Configuration.QChannelConfiguration.Value = GetChannelConfigurationValue(1, 11, 5, 1.5f);

                Channel6Configuration = new ChannelConfigurationStructure();
                Channel6Configuration.QChannelConfiguration.Value = GetChannelConfigurationValue(1, 11, 6, 1.6f);

                Channel7Configuration = new ChannelConfigurationStructure();
                Channel7Configuration.QChannelConfiguration.Value = GetChannelConfigurationValue(1, 11, 7, 1.7f);

                Channel8Configuration = new ChannelConfigurationStructure();
                Channel8Configuration.QChannelConfiguration.Value = GetChannelConfigurationValue(1, 11, 8, 1.8f);

                Channel9Configuration = new ChannelConfigurationStructure();
                Channel9Configuration.QChannelConfiguration.Value = GetChannelConfigurationValue(1, 11, 9, 1.9f);

                Channel10Configuration = new ChannelConfigurationStructure();
                Channel10Configuration.QChannelConfiguration.Value = GetChannelConfigurationValue(1, 11, 10, 10.1f);

                Channel11Configuration = new ChannelConfigurationStructure();
                Channel11Configuration.QChannelConfiguration.Value = GetChannelConfigurationValue(1, 11, 11, 11.2f);

                Channel12Configuration = new ChannelConfigurationStructure();
                Channel12Configuration.QChannelConfiguration.Value = GetChannelConfigurationValue(1, 11, 12, 12.3f);
            }

            private void SetupUploadFirmwareStatus0xC0()
            {
                UploadFirmwareStatus = new UploadFirmwareStatusStructure(null);
                UploadFirmwareStatus.SerialNumber = new byte[UploadFirmwareStatusStructure.SerialNumberLength];
                UploadFirmwareStatus.DeviceFamilyCode = new byte[UploadFirmwareStatusStructure.DeviceFamilyCodeLength];
                UploadFirmwareStatus.FirmwareToBeUploadedVersion = new byte[UploadFirmwareStatusStructure.FirmwareToBeUploadedVersionLength];
                UploadFirmwareStatus.CurrentFirmwareVersion = new byte[UploadFirmwareStatusStructure.CurrentFirmwareVersionLength];
                UploadFirmwareStatus.CurrentFirmwareComeInDate = new byte[UploadFirmwareStatusStructure.CurrentFirmwareComeInDateLength];
                UploadFirmwareStatus.FirmwareUploadStatus = (byte)FirmwareUploadStatus.FirmwareActivationFailed;
                UploadFirmwareStatus.LoadingNewFirmwareDateTime = new byte[UploadFirmwareStatusStructure.LoadingNewFirmwareDateTimeLength];
                UploadFirmwareStatus.NewFirmwareUploadingTotalPages = new byte[] { 1, 2, 0, 0, 0, 99 };
                UploadFirmwareStatus.FirstMissingPage = new byte[UploadFirmwareStatusStructure.FirstMissingPageLength];
            }

            private void SetupStatisticChannelsLogs()
            {
                StatisticChannelsLog1 = new StatisticChannelsGroupLogStructure();
                StatisticChannelsLog1.SECLChannel1.Enable();
                StatisticChannelsLog1.SECLChannel2.Disable();
                StatisticChannelsLog1.SECLChannel3.Disable();
                StatisticChannelsLog1.SECLChannel4.Disable();

                StatisticChannelsLog2 = new StatisticChannelsGroupLogStructure();
                StatisticChannelsLog2.SECLChannel1.Enable();
                StatisticChannelsLog2.SECLChannel2.Disable();
                StatisticChannelsLog2.SECLChannel3.Disable();
                StatisticChannelsLog2.SECLChannel4.Disable();

                StatisticChannelsLog3 = new StatisticChannelsGroupLogStructure();
                StatisticChannelsLog3.SECLChannel1.Enable();
                StatisticChannelsLog3.SECLChannel2.Disable();
                StatisticChannelsLog3.SECLChannel3.Disable();
                StatisticChannelsLog3.SECLChannel4.Disable();
            }

            private void SetupContinuousChannelsGroupLogs()
            {
                ContinuousChannelsLog1 = new ContinuousChannelsGroupLogStructure();
                ContinuousChannelsLog1.SECLChannel1.Enable();
                ContinuousChannelsLog1.SECLChannel2.Disable();
                ContinuousChannelsLog1.SECLChannel3.Disable();
                ContinuousChannelsLog1.SECLChannel4.Disable();

                ContinuousChannelsLog2 = new ContinuousChannelsGroupLogStructure();
                ContinuousChannelsLog2.SECLChannel1.Enable();
                ContinuousChannelsLog2.SECLChannel2.Disable();
                ContinuousChannelsLog2.SECLChannel3.Disable();
                ContinuousChannelsLog2.SECLChannel4.Disable();

                ContinuousChannelsLog3 = new ContinuousChannelsGroupLogStructure();
                ContinuousChannelsLog3.SECLChannel1.Enable();
                ContinuousChannelsLog3.SECLChannel2.Disable();
                ContinuousChannelsLog3.SECLChannel3.Disable();
                ContinuousChannelsLog3.SECLChannel4.Disable();
            }

            public AnagraficaDispositivoStructure AnagraficaDispositivo { get; private set; }

            public DeviceStatusStructure DeviceStatus { get; private set; }

            public GprsCommunicationStructure Gprs { get; private set; }

            public DataAndSmsPhoneNumbersStructure Addresses { get; private set; }

            public ModemConfigurationStructure Modem { get; private set; }

            public SettingsModeAndPowerModeStructure SettingsModeAndPowerMode { get; private set; }

            public ChannelConfigurationStructure Channel1Configuration { get; private set; }
            public ChannelConfigurationStructure Channel2Configuration { get; private set; }
            public ChannelConfigurationStructure Channel3Configuration { get; private set; }
            public ChannelConfigurationStructure Channel4Configuration { get; private set; }
            public ChannelConfigurationStructure Channel5Configuration { get; private set; }
            public ChannelConfigurationStructure Channel6Configuration { get; private set; }
            public ChannelConfigurationStructure Channel7Configuration { get; private set; }
            public ChannelConfigurationStructure Channel8Configuration { get; private set; }
            public ChannelConfigurationStructure Channel9Configuration { get; private set; }
            public ChannelConfigurationStructure Channel10Configuration { get; private set; }
            public ChannelConfigurationStructure Channel11Configuration { get; private set; }
            public ChannelConfigurationStructure Channel12Configuration { get; private set; }

            public DiagnosticsStructure DeviceDiagnostics { get; private set; }

            public UploadFirmwareStatusStructure UploadFirmwareStatus { get; private set; }

            public StatisticChannelsGroupLogStructure StatisticChannelsLog1 { get; private set; }
            public StatisticChannelsGroupLogStructure StatisticChannelsLog2 { get; private set; }
            public StatisticChannelsGroupLogStructure StatisticChannelsLog3 { get; private set; }

            public ContinuousChannelsGroupLogStructure ContinuousChannelsLog1 { get; private set; }
            public ContinuousChannelsGroupLogStructure ContinuousChannelsLog2 { get; private set; }
            public ContinuousChannelsGroupLogStructure ContinuousChannelsLog3 { get; private set; }
        }
    }
}