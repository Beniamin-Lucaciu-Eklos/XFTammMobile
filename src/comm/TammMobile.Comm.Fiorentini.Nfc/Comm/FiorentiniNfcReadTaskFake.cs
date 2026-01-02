#if DEBUG_TEST_FEATURES
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using TammMobile.Comm.Fiorentini.Nfc.Attributes;
using TammMobile.Comm.Fiorentini.Nfc.Attributes.Clock;
using TammMobile.Comm.Fiorentini.Nfc.Attributes.Communication;
using TammMobile.Comm.Fiorentini.Nfc.Attributes.Events;
using TammMobile.Comm.Fiorentini.Nfc.Attributes.Firmware;
using TammMobile.Comm.Fiorentini.Nfc.Attributes.General;
using TammMobile.Comm.Fiorentini.Nfc.Attributes.Measures;
using TammMobile.Comm.Fiorentini.Nfc.Layers;
using TammMobile.Core.Devices;
using TammMobile.Core.Devices.Models;
using TammMobile.Core.Diagnostics;
using Terranova.CrossPlatform.Core.Abstractions.Tap;
using Terranova.CrossPlatform.Core.Diagnostics;

namespace TammMobile.Comm.Fiorentini.Nfc.Comm
{
    public class FiorentiniNfcReadTaskFake : FiorentiniNfcAttributeOperationTask
    {
        public FiorentiniNfcReadTaskFake(FiorentiniNfcLayer nfcLayer, List<FiorentiniNfcDeviceField> attributes, CancellationToken cancellationToken, ITrnLogger logger)
            : base(nfcLayer, nameof(FiorentiniNfcReadTask), attributes, cancellationToken, logger)
        {
        }

        protected override async Task<TrnTaskOutcome<List<FiorentiniNfcDeviceField>>> PerformAttributeActionAsync(FiorentiniNfcDeviceField attribute)
        {
            try
            {
                await Task.Delay(1).ConfigureAwait(false);

                Logger.WriteTrace(b => b.Add($"Reading: {attribute}").AddTag(TMLogTag.DeviceCommFlow));

                var faker = new Bogus.Faker();

                if (attribute is FiorentiniAquoLdnUIBoardAttribute)
                {
                    byte[] value = attribute.Device.Model.Kind switch
                    {
                        DeviceModelKind.FiorentiniSsmAquoEv => Encoding.ASCII.GetBytes(KnownDeviceModels.LdnForFiorentiniSsmAquoEvDemo),
                        DeviceModelKind.FiorentiniAquoLora => Encoding.ASCII.GetBytes(KnownDeviceModels.LdnForFiorentiniAquoLora),
                        _ => throw new NotImplementedException()
                    };

                    attribute.AcquireValue(value);
                }
                else if (attribute is FiorentiniAquoSerialNumberAttribute)
                {
                    var value = Encoding.ASCII.GetBytes("1234567890");

                    attribute.AcquireValue(value);
                }
                else if (attribute is FiorentiniAquoRangeAndQ3Attribute)
                {
                    var value = new byte[] { 0x01, 0x01, 0x01, 0x01 };
                    attribute.AcquireValue(value);
                }
                else if (attribute is FiorentiniAquoFirmwareVersionAttribute)
                {
                    var value = new byte[] { 0x01, 0x01, 0x01, 0x01 };
                    attribute.AcquireValue(value);
                }
                else if (attribute is FiorentiniSsmAquoDateTimeAttribute)
                {
                    var value = new byte[] {
                                Convert.ToByte(24),
                                Convert.ToByte(DateTime.Now.Month),
                                Convert.ToByte(DateTime.Now.Day),
                                Convert.ToByte(DateTime.Now.Hour),
                                Convert.ToByte(DateTime.Now.Minute),
                            };

                    attribute.AcquireValue(value);
                }
                else if (attribute is FiorentiniAquoLeakageEventStartDateAttribute ||
                    attribute is FiorentiniAquoLeakageEventEndDateAttribute ||
                    attribute is FiorentiniAquoBurstEventStartDateAttribute ||
                    attribute is FiorentiniAquoBurstEventEndDateAttribute ||
                    attribute is FiorentiniAquoOverflowEventStartDateAttribute ||
                    attribute is FiorentiniAquoOverflowEventEndDateAttribute ||
                    attribute is FiorentiniAquoInverseFluxEventStartDateAttribute ||
                    attribute is FiorentiniAquoInverseFluxEventEndDateAttribute ||
                    attribute is FiorentiniAquoBatteryEventStartDateAttribute ||
                    attribute is FiorentiniAquoTamperingEventStartDateAttribute ||
                    attribute is FiorentiniAquoTamperingEventEndDateAttribute ||
                    attribute is FiorentiniAquoIceEventStartDateAttribute ||
                    attribute is FiorentiniAquoIceEventEndDateAttribute
                    )
                {
                    //var value = new byte[] {
                    //            Convert.ToByte(24),
                    //            Convert.ToByte(1),
                    //            Convert.ToByte(1),
                    //            Convert.ToByte(1),
                    //            Convert.ToByte(0),
                    //        };

                    var value = new byte[] { 0xFF, 0xFF, 0xFF, 0xFF, 0xFF };

                    attribute.AcquireValue(value);
                }
                else if (attribute is FiorentiniAquoInstantaneousFlowAttribute)
                {
                    attribute.AcquireValue(BitConverter.GetBytes(faker.Random.Float() * 100));
                }
                else if (attribute is FiorentiniAquoAirAndWaterTemperatureAttribute)
                {
                    var value = new byte[] { 0x01, 0x01, 0x01, 0x01 };
                    attribute.AcquireValue(value);
                }
                else if (attribute is FiorentiniAquoMetrologicalVolumeAttribute)
                {
                    var value = BitConverter.GetBytes(10);
                    attribute.AcquireValue(value);
                }
                else if (attribute is FiorentiniAquoCurrentDiagnosticsAttribute)
                {
                    var rawValue = BitConverter.GetBytes(65535);
                    attribute.AcquireValue(rawValue);
                }
                else if (attribute is FiorentiniAquoLoraThresholdsAttribute)
                {
                    var value = new byte[] { 0x01, 0x01 };
                    attribute.AcquireValue(value);
                }
                else if (attribute is FiorentiniAquoValveStateInfoAttribute)
                {
                    var value = new byte[] { 0x01, 0x01, 0x01, 0x01, 0x01, 0x01, 0x01 };
                    attribute.AcquireValue(value);
                }
                else if (attribute is FiorentiniAquoBackwardVolumeAttribute)
                {
                    var value = BitConverter.GetBytes(10);
                    attribute.AcquireValue(value);
                }
                else if (attribute is FiorentiniAquoDisplayDataVisualizationAttribute)
                {
                    var value = BitConverter.GetBytes(true);
                    attribute.AcquireValue(value);
                }
                else if (attribute is FiorentiniAquoWMbusCommunicationAttribute
                    || attribute is FiorentiniAquoLoRaCommunicationAttribute)
                {
                    var value = BitConverter.GetBytes(true);
                    attribute.AcquireValue(value);
                }
                else
                {
                    throw new NotImplementedException();
                }

                Logger.WriteTrace(b => b.Add("Successfully read", attribute).AddTag(TMLogTag.DeviceCommFlow));
            }
            catch (OperationCanceledException ex)
            {
                Logger.WriteTrace(b => b.Add($"Read Task Canceled").AddTag(TMLogTag.DeviceCommFlow));
                return new TrnTaskOutcome<List<FiorentiniNfcDeviceField>>(ex);
            }
            catch (Exception ex)
            {
                Logger.WriteError(b => b.Add($"Fail on reading: {attribute}").AddTag(TMLogTag.DeviceCommFlow));
                attribute.AcquireValue(ex);
            }

            return new TrnTaskOutcome<List<FiorentiniNfcDeviceField>>();
        }
    }
}
#endif