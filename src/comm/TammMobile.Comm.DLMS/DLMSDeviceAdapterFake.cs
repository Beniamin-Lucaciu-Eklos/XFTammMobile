#if DEBUG_TEST_FEATURES
using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using TammMobile.Core;
using TammMobile.Core.Devices;
using TammMobile.Core.Devices.Models;
using Terranova.CrossPlatform.Core.Abstractions.Tap;
using Tsm.Comm;

namespace TammMobile.Comm.Dlms
{
    public class DLMSDeviceAdapterFake : DLMSDeviceAdapter
    {
        public DLMSDeviceAdapterFake(ITMDevice device, ITMContext context)
            : base(device, context)
        {
        }

        public override async Task ConnectAsync(DeviceAssociationKind associationKind,
                                                IEnumerable<byte> key,
                                                StopBits stopBits,
                                                TimeSpan openTimeout,
                                                TimeSpan responseTimeout,
                                                TimeSpan closeTimeout,
                                                int retries,
                                                bool publicInfoQueryOmitted,
                                                CancellationToken cancellationToken)
        {
            IDLMSIdentityData identityData = DlmsLayer.IdentityData;

            switch (Device.Model.Kind)
            {
                case DeviceModelKind.SamgasRse169:
                    identityData.Ldn.SetValue(KnownDeviceModels.LdnForSamgas169Demo);
                    break;

                case DeviceModelKind.SamgasRseGsm:
                    identityData.Ldn.SetValue(KnownDeviceModels.LdnForSamgasGsmDemo);
                    break;

                case DeviceModelKind.SamgasRseNBIoT:
                    identityData.Ldn.SetValue(KnownDeviceModels.LdnForSamgasNBIOTDemo);
                    break;

                case DeviceModelKind.ItronGallusCell:
                    identityData.Ldn.SetValue(KnownDeviceModels.LdnForItronCellDemo);
                    break;

                case DeviceModelKind.MetersitDomusNext169Dlms:
                case DeviceModelKind.MetersitDomusNextGprsDlms:
                case DeviceModelKind.MetersitDomusNextNBIoTDlms:
                case DeviceModelKind.MetersitCINBIoTDlms13:
                    identityData.Ldn.SetValue(KnownDeviceModels.LdnForMetersitGsmDemo);
                    break;
                //case DeviceModelKind.ItronRf1Svg:
                //    identityData.Ldn.SetValue(KnownDeviceModels.LdnForItronRF1sVGDemo);
                //    break;

                //case DeviceModelKind.LandisGYR169:
                //    identityData.Ldn.SetValue(KnownDeviceModels.LdnForLANDISGYR169Demo);
                //    break;

                //case DeviceModelKind.DigicomGateway:
                //    identityData.Ldn.SetValue(KnownDeviceModels.LdnForDigicomGatewayDemo);
                //    break;

                //case DeviceModelKind.TiesseGateway:
                //    identityData.Ldn.SetValue(KnownDeviceModels.LdnForTiesseGatewayDemo);
                //    break;

                //case DeviceModelKind.Terranova169:
                //    identityData.Ldn.SetValue(KnownDeviceModels.LdnForTERRANOVA169Demo);
                //    break;

                //case DeviceModelKind.TerranovaGateway:
                //    identityData.Ldn.SetValue(KnownDeviceModels.LdnForTERRANOVAGatewayDemo);
                //    break;

                //case DeviceModelKind.MenowattGateway:
                //    identityData.Ldn.SetValue(KnownDeviceModels.LdnForMenoWattGatewayDemo);
                //    break;

                //case DeviceModelKind.JanzC3801r4lrfNBIoT:
                //    identityData.DeviceId.SetValue(KnownDeviceModels.DeviceIdForJanz3801Demo);
                //    identityData.Ldn.SetValue(KnownDeviceModels.LdnForJanz3801Demo);
                //    break;

                case DeviceModelKind.SiconiaNBIoT:
                    identityData.Ldn.SetValue(KnownDeviceModels.LdnForSiconiaNBIoTDemo);
                    break;

                case DeviceModelKind.SiconiaNtcNBIoT:
                    identityData.Ldn.SetValue(KnownDeviceModels.LdnForSiconiaNtcNBIoTDemo);
                    break;

                case DeviceModelKind.Siconia169:
                    identityData.Ldn.SetValue(KnownDeviceModels.LdnForSiconia169Demo);
                    break;

                case DeviceModelKind.IskraMT880:
                    identityData.Ldn.SetValue(KnownDeviceModels.LdnForIskraMT880Demo);
                    break;

                case DeviceModelKind.ActarisSL7000:
                    identityData.Ldn.SetValue(KnownDeviceModels.LdnForActarisSL7000Demo);
                    break;

                case DeviceModelKind.LandisGyrZmdDlms:
                    identityData.Ldn.SetValue(KnownDeviceModels.LdnForLandisGYRZMDDemo);
                    break;

                case DeviceModelKind.ElsterA1700:
                    identityData.Ldn.SetValue(KnownDeviceModels.LdnForActarisSL7000Demo);
                    break;

                case DeviceModelKind.FiorentiniSsmIcon250Lte:
                    identityData.Ldn.SetValue(KnownDeviceModels.LdnForFiorentiniSSMIcon250Demo);
                    break;

                case DeviceModelKind.FiorentiniSsmIcon169:
                    identityData.Ldn.SetValue(KnownDeviceModels.LdnForFiorentiniSsmIcon169Demo);
                    break;

                case DeviceModelKind.FiorentiniSsmIconNBIoT:
                    identityData.Ldn.SetValue(KnownDeviceModels.LdnForFiorentiniSsmIconNBIoTDemo);
                    break;

                case DeviceModelKind.FiorentiniSsmNtcNBIoT:
                    identityData.Ldn.SetValue(KnownDeviceModels.LdnForFiorentiniSsmNtcNBIoTDemo);
                    break;

                case DeviceModelKind.FiorentiniRsvNBIoT:
                    identityData.Ldn.SetValue(KnownDeviceModels.LdnForFiorentiniRsvNBIoTDemo);
                    break;

                case DeviceModelKind.FiorentiniHmeGsm:
                    identityData.Ldn.SetValue(KnownDeviceModels.LdnForFiorentiniHMEGsmDemo);
                    break;

                case DeviceModelKind.FiorentiniSsmAquoEv:
                    identityData.Ldn.SetValue(KnownDeviceModels.LdnForFiorentiniSsmAquoEvDemo);
                    break;

                case DeviceModelKind.ZennerGsm:
                    identityData.Ldn.SetValue(KnownDeviceModels.LdnForZennerGsmDemo);
                    break;

                case DeviceModelKind.ZennerNBIoT:
                    identityData.Ldn.SetValue(KnownDeviceModels.LdnForZennerNBIoTDemo);
                    break;

                case DeviceModelKind.ItronCorus:
                    identityData.Ldn.SetValue(KnownDeviceModels.LdnForItronCorusDemo);
                    break;

                case DeviceModelKind.FiorentiniHMIconNBIoT:
                    identityData.Ldn.SetValue(KnownDeviceModels.LdnForFiorentiniHMIconNBIoTDemo);
                    break;

                case DeviceModelKind.ItronGallusSvg:
                    identityData.Ldn.SetValue(KnownDeviceModels.LdnForItronGallusR1sVGDemo);
                    break;

                case DeviceModelKind.ItronGallusNet:
                    identityData.Ldn.SetValue(KnownDeviceModels.LdnForItronGallusNetDemo);
                    break;

                case DeviceModelKind.ItronRf1Svg:
                    identityData.Ldn.SetValue(KnownDeviceModels.LdnForItronRF1sVGDemo);
                    break;
                case DeviceModelKind.MeterItaliaEg4Ef4Gsm:
                    identityData.Ldn.SetValue(KnownDeviceModels.LdnForMeterItaliaGsm);
                    break;

                case DeviceModelKind.AemEus169:
                    identityData.Ldn.SetValue(KnownDeviceModels.LdnForAemEus169Demo);
                    break;

                case DeviceModelKind.AemEus2169:
                    identityData.Ldn.SetValue(KnownDeviceModels.LdnForAemEus2169Demo);
                    break;

                case DeviceModelKind.AemEusGsm:
                    identityData.Ldn.SetValue(KnownDeviceModels.LdnForAemGsmDemo);
                    break;

                case DeviceModelKind.HpMeterGsm:
                    identityData.Ldn.SetValue(KnownDeviceModels.LdnForHPMeterItaliaGsm);
                    break;

                case DeviceModelKind.WaterTechWtNBIoT:
                    identityData.Ldn.SetValue(KnownDeviceModels.LdnForWaterTechWtNBIoTDemo);
                    break;

                case DeviceModelKind.WaterTechNtcNBIoT:
                    identityData.Ldn.SetValue(KnownDeviceModels.LdnForWaterTechNtcNBIoTDemo);
                    break;

                case DeviceModelKind.DigicomGateway:
                    identityData.Ldn.SetValue(KnownDeviceModels.LdnForDigicomGatewayDemo);
                    break;

                default:
                    throw new NotImplementedException("Demo for " + Device.Model.Kind + " not available");
            }

            if (identityData.IsSupplyPointCodeSupported)
                identityData.SupplyPointCode.SetValue(KnownDeviceModels.SupplyPointCodeForDemo);

            await Task.Delay(1).ConfigureAwait(false);
        }

        public override async Task<TrnTaskOutcome<List<DLMSFieldBase>>> ReadAsync(List<DLMSFieldBase> attributes, CancellationToken cancellationToken)
        {
            using (var taskRead = new DLMSReadTaskFake(DlmsLayer, attributes, cancellationToken, Logger))
            {
                var outcome = await taskRead.RunAsync().ConfigureAwait(false);
                return outcome;
            }
        }

        public override async Task<TrnTaskOutcome<List<DLMSFieldBase>>> WriteAsync(List<DLMSFieldBase> attributes, CancellationToken cancellationToken)
        {
            using (var taskWrite = new DLMSWriteTaskFake(DlmsLayer, attributes, cancellationToken, Logger))
            {
                var outcome = await taskWrite.RunAsync().ConfigureAwait(false);
                return outcome;
            }
        }

        public override Task DisconnectAsync(bool force, CancellationToken cancellationToken)
        {
            return Task.CompletedTask;
        }
    }
}
#endif
