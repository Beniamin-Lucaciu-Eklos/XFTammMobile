using TammMobile.Comm.Enigma.Attributes.DroneKompact;
using TammMobile.Comm.Enigma.Attributes.EnigmaBase;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using TammMobile.Core.Activities;

namespace TammMobile.Comm.Enigma
{
    public sealed class EnigmaDeviceOperationMap : TMDeviceOperationMap
    {
        private static readonly Lazy<EnigmaDeviceOperationMap> _map = new Lazy<EnigmaDeviceOperationMap>(() => new EnigmaDeviceOperationMap());

        public static EnigmaDeviceOperationMap Instance { get { return _map.Value; } }

        private EnigmaDeviceOperationMap()
        {

            //APN, PPP , DES = K75
            //CAL,PIN = K77
            //DES = K76
            //STA,BTR= K61
            //DIS,SRN,AUC,GEO,CUS = K60
            //SMO,RTR = K62
            //SMS=K26
            //K63...K6E=C01..C12
            //CST,SCN,SMN,SNM=K21


            AddModelOpeParams(TMDeviceOperationKind.K75G, GprsCommunicationAttribute.CreateInfo());
            AddModelOpeParams(TMDeviceOperationKind.K75S, GprsCommunicationAttribute.CreateInfo());

            AddModelOpeParams(TMDeviceOperationKind.K77G, ModemConfigurationAttribute.CreateInfo());
            AddModelOpeParams(TMDeviceOperationKind.K77S, ModemConfigurationAttribute.CreateInfo());

            AddModelOpeParams(TMDeviceOperationKind.K76G, DataAndSmsPhoneNumbersAttribute.CreateInfo());
            AddModelOpeParams(TMDeviceOperationKind.K76S, DataAndSmsPhoneNumbersAttribute.CreateInfo());

            AddModelOpeParams(TMDeviceOperationKind.K61G, DeviceDiagnosticsAttribute.CreateInfo());

            AddModelOpeParams(TMDeviceOperationKind.K60G, AnagraficaDispositivoAttribute.CreateInfo());
            AddModelOpeParams(TMDeviceOperationKind.K60S, AnagraficaDispositivoAttribute.CreateInfo());

            AddModelOpeParams(TMDeviceOperationKind.K62G, DeviceStatusAttribute.CreateInfo());

            AddModelOpeParams(TMDeviceOperationKind.K26A, PostCardSMSMethod.CreateInfo());

            AddModelOpeParams(TMDeviceOperationKind.K63G, Channel1ConfigurationAttribute.CreateInfo());
            AddModelOpeParams(TMDeviceOperationKind.K64G, Channel2ConfigurationAttribute.CreateInfo());
            AddModelOpeParams(TMDeviceOperationKind.K65G, Channel3ConfigurationAttribute.CreateInfo());
            AddModelOpeParams(TMDeviceOperationKind.K66G, Channel4ConfigurationAttribute.CreateInfo());
            AddModelOpeParams(TMDeviceOperationKind.K67G, Channel5ConfigurationAttribute.CreateInfo());
            AddModelOpeParams(TMDeviceOperationKind.K68G, Channel6ConfigurationAttribute.CreateInfo());
            AddModelOpeParams(TMDeviceOperationKind.K69G, Channel7ConfigurationAttribute.CreateInfo());
            AddModelOpeParams(TMDeviceOperationKind.K6aG, Channel8ConfigurationAttribute.CreateInfo());
            AddModelOpeParams(TMDeviceOperationKind.K6bG, Channel9ConfigurationAttribute.CreateInfo());
            AddModelOpeParams(TMDeviceOperationKind.K6cG, Channel10ConfigurationAttribute.CreateInfo());
            AddModelOpeParams(TMDeviceOperationKind.K6dG, Channel11ConfigurationAttribute.CreateInfo());
            AddModelOpeParams(TMDeviceOperationKind.K6eG, Channel12ConfigurationAttribute.CreateInfo());

            AddModelOpeParams(TMDeviceOperationKind.K63S, Channel1ConfigurationAttribute.CreateInfo());
            AddModelOpeParams(TMDeviceOperationKind.K64S, Channel2ConfigurationAttribute.CreateInfo());
            AddModelOpeParams(TMDeviceOperationKind.K65S, Channel3ConfigurationAttribute.CreateInfo());
            AddModelOpeParams(TMDeviceOperationKind.K66S, Channel4ConfigurationAttribute.CreateInfo());
            AddModelOpeParams(TMDeviceOperationKind.K67S, Channel5ConfigurationAttribute.CreateInfo());
            AddModelOpeParams(TMDeviceOperationKind.K68S, Channel6ConfigurationAttribute.CreateInfo());
            AddModelOpeParams(TMDeviceOperationKind.K69S, Channel7ConfigurationAttribute.CreateInfo());
            AddModelOpeParams(TMDeviceOperationKind.K6aS, Channel8ConfigurationAttribute.CreateInfo());
            AddModelOpeParams(TMDeviceOperationKind.K6bS, Channel9ConfigurationAttribute.CreateInfo());
            AddModelOpeParams(TMDeviceOperationKind.K6cS, Channel10ConfigurationAttribute.CreateInfo());
            AddModelOpeParams(TMDeviceOperationKind.K6dS, Channel11ConfigurationAttribute.CreateInfo());
            AddModelOpeParams(TMDeviceOperationKind.K6eS, Channel12ConfigurationAttribute.CreateInfo());

            AddModelOpeParams(TMDeviceOperationKind.K21A, DeviceStatusMethod.CreateInfo());

            AddModelOpeParams(TMDeviceOperationKind.FwsA, UploadFirmwareStatusAttribute.CreateInfo());
            AddModelOpeParams(TMDeviceOperationKind.FwrA, UploadFirmwareResetAttribute.CreateInfo());
            AddModelOpeParams(TMDeviceOperationKind.FitA, UploadFirmwareStartAttribute.CreateInfo());
            AddModelOpeParams(TMDeviceOperationKind.FbtT, UploadFirmwareLoadPageAttribute.CreateInfo());
            AddModelOpeParams(TMDeviceOperationKind.FaiA, UploadFirmwareForceLoadAttribute.CreateInfo());
            AddModelOpeParams(TMDeviceOperationKind.FwpA, RestorePreviousFirmwareVersionAttribute.CreateInfo());

            AddModelOpeParams(TMDeviceOperationKind.LgiG, StatisticChannelsLog1Attribute.CreateInfo(),
                                                            StatisticChannelsLog2Attribute.CreateInfo(),
                                                            StatisticChannelsLog3Attribute.CreateInfo(),
                                                            ContinuousChannelsLog1Attribute.CreateInfo(),
                                                            ContinuousChannelsLog2Attribute.CreateInfo(),
                                                            ContinuousChannelsLog3Attribute.CreateInfo());

            AddModelOpeParams(TMDeviceOperationKind.LgiS, StatisticChannelsLog1Attribute.CreateInfo(),
                                                            StatisticChannelsLog2Attribute.CreateInfo(),
                                                            StatisticChannelsLog3Attribute.CreateInfo(),
                                                            ContinuousChannelsLog1Attribute.CreateInfo(),
                                                            ContinuousChannelsLog2Attribute.CreateInfo(),
                                                            ContinuousChannelsLog3Attribute.CreateInfo());
        }
    }
}
