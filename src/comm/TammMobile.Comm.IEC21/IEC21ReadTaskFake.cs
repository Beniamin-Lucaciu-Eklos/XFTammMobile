#if DEBUG_TEST_FEATURES
using Bogus;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using TammMobile.Comm.IEC21.Attributes;
using TammMobile.Comm.IEC21.Attributes.Elster.Clock;
using TammMobile.Comm.IEC21.Attributes.Elster.Energy;
using TammMobile.Comm.IEC21.Attributes.Elster.General;
using TammMobile.Comm.IEC21.Attributes.Emh;
using TammMobile.Comm.IEC21.Attributes.Iskra;
using TammMobile.Comm.IEC21.Attributes.Metersit.Clock;
using TammMobile.Comm.IEC21.Attributes.Metersit.Communication;
using TammMobile.Comm.IEC21.Attributes.Metersit.Firmware;
using TammMobile.Comm.IEC21.Attributes.Metersit.General;
using TammMobile.Comm.IEC21.Attributes.Metersit.Readings;
using TammMobile.Comm.IEC21.Attributes.Metersit.Valve;
using TammMobile.Comm.IEC21.Attributes.Siemens.Clock;
using TammMobile.Comm.IEC21.Attributes.Siemens.General;
using TammMobile.Comm.IEC21.Methods;
using TammMobile.Core.Devices;
using TammMobile.Core.Devices.Models;
using TammMobile.Core.Diagnostics;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Tap;
using Terranova.CrossPlatform.Core.Diagnostics;
using Terranova.Tamm.Abstractions.Devices.TammMobile;

namespace TammMobile.Comm.IEC21
{
    public class IEC21ReadTaskFake : IEC21ReadTask
    {
        public IEC21ReadTaskFake(IIEC21Layer iec21Layer, List<IEC21TMDeviceField> attributes, ITrnLogger logger, CancellationToken cancellationToken)
            : base(iec21Layer, attributes, cancellationToken, logger)
        {
            Attributes = attributes;
        }

        protected override async Task<TrnTaskOutcome<List<IEC21TMDeviceField>>> DoWorkAsync()
        {
            try
            {
                foreach (var attribute in Attributes)
                {
                    CancellationToken.ThrowIfCancellationRequested();

                    await PerformAttributeActionAsync(attribute).ConfigureAwait(false);
                }

                return new TrnTaskOutcome<List<IEC21TMDeviceField>>(Attributes);
            }
            catch (OperationCanceledException ex)
            {
                Logger.WriteTrace(b => b.Add($"Read Task Canceled").AddTag(TMLogTag.DeviceCommFlow));
                return new TrnTaskOutcome<List<IEC21TMDeviceField>>(ex);
            }
            catch (Exception ex)
            {
                Logger.WriteError(ex, b => b.AddTag(TMLogTag.DeviceCommFlow));
                return new TrnTaskOutcome<List<IEC21TMDeviceField>>(ex);
            }
        }

        private async Task<TrnTaskOutcome<List<IEC21TMDeviceField>>> PerformAttributeActionAsync(IEC21TMDeviceField attribute)
        {
            //                Logger.WriteTrace(b => b.Add("Successfully read", attribute).Add(dlmsData.Value.ValueToString()).AddTag(TMLogTag.DeviceCommFlow));

            //              Logger.WriteTrace(b => b.Add("Successfully acquired", attribute.Value.ValueToString()).AddTag(TMLogTag.DeviceCommFlow));

            Logger.WriteTrace(b => b.Add($"Successfully read: {attribute} - value: {attribute.Value.ValueToString()}")
                                    .AddTag(TMLogTag.DeviceCommFlow));

            try
            {
                await Task.Delay(1).ConfigureAwait(false);

                var modelKind = attribute.Device.Model.Kind;

                //TMBL [MOCK]
                var faker = new Faker();

                switch (modelKind)
                {
                    //case DeviceModelKind.CewePrometer:
                    //    attribute.AcquireValue(attribute switch
                    //    {
                    //        IEC21CeweSerialNumberAttribute _ => new string[] { KnownDeviceModels.LdnForCeweDemo },
                    //        IEC21CeweClockObisAttribute _ => new string[] {
                    //            faker.Random.Replace("########,######") },
                    //        IEC21CeweFWMetrologiclaVersion _ => new string[] {
                    //            faker.Random.Replace("#,#,#") },
                    //        IEC21CeweMDPower0Attribute _ => new string[] {
                    //            faker.Random.Replace("#,#######,#.#") },
                    //        IEC21CeweMDPower1Attribute _ => new string[] {
                    //            faker.Random.Replace("#,#######,#.###") },
                    //        IEC21CeweIstantEnergyValuesAttribute _ => new string[] {
                    //            faker.Random.Replace("#.########?#,#.#,#.#,#.#,#.#,#.#,#.#,#.#,#.#,#.#,#.#,#.#,#.#,#.#,#.##,#.##,#.##,#.##") },
                    //        _ => throw new NotImplementedException()
                    //    });

                    //    break;

                    case DeviceModelKind.IskraMT831:
                    case DeviceModelKind.IskraMT851:
                    case DeviceModelKind.IskraMT860:
                        attribute.AcquireValue(attribute switch
                        {
                            SerialNumberForIskraAttribute _ => new string[] {
                                modelKind switch {
                                   DeviceModelKind.IskraMT831  => "ISKT831M68412364",
                                   DeviceModelKind.IskraMT851  => "ISKT851M68412364",
                                   DeviceModelKind.IskraMT860  => "ISKMT860M68412364",
                                    _ =>  throw new NotImplementedException(modelKind.ToString())}
                            },
                            SerialNumberForEmhAttribute _ => new string[] {
                                    KnownDeviceModels.LdnForEmhLZQJDemo,
                            },
                            //IEC62056ClockDateObisAttribute _ => new string[] { faker.Random.Replace("######") },
                            //IEC62056ClockTimeObisAttribute _ => new string[] { faker.Random.Replace("######") },
                            //IEC62056ActiveEnergyImportAttribute _ => new string[] {
                            //    faker.Random.Replace("#"), faker.Random.Replace("#"), faker.Random.Replace("#") },
                            //IEC62056ActiveEnergyExportAttribute _ => new string[] {
                            //    faker.Random.Replace("#"), faker.Random.Replace("#"), faker.Random.Replace("#") },
                            //IEC62056ActiveEnergyQIAttribute _ => new string[] { faker.Random.Replace("###") },
                            //IEC62056ActiveEnergyQIIAttribute _ => new string[] { faker.Random.Replace("###") },
                            //IEC62056ActiveEnergyQIIIAttribute _ => new string[] { faker.Random.Replace("###") },
                            //IEC62056ActiveEnergyQIVAttribute _ => new string[] { faker.Random.Replace("###") },
                            //IEC62056MaxDemandActivePowerImportAttribute _ => new string[] { faker.Random.Replace("##") },
                            //IEC62056MaxDemandActivePowerExportAttribute _ => new string[] { faker.Random.Replace("##") },
                            //IEC62056ApparentEnergyExportAttribute _ => new string[] { faker.Random.Replace("###") },
                            //IEC62056ReactiveEnergyImportAttribute _ => new string[] { faker.Random.Replace("###") },
                            //IEC62056ReactiveEnergyExportAttribute _ => new string[] { faker.Random.Replace("###") },
                            //IEC62056ActiveEnergyImportL1Attribute _ => new string[] { faker.Random.Replace("###") },
                            //IEC62056ActiveEnergyImportL2Attribute _ => new string[] { faker.Random.Replace("###") },
                            //IEC62056ActiveEnergyImportL3Attribute _ => new string[] { faker.Random.Replace("###") },
                            //IEC62056ActiveEnergyExportL1Attribute _ => new string[] { faker.Random.Replace("###") },
                            //IEC62056ActiveEnergyExportL2Attribute _ => new string[] { faker.Random.Replace("###") },
                            //IEC62056ActiveEnergyExportL3Attribute _ => new string[] { faker.Random.Replace("###") },
                            //IEC62056InstantaneousVoltageL1Attribute _ => new string[] { faker.Random.Replace("###") },
                            //IEC62056InstantaneousVoltageL2Attribute _ => new string[] { faker.Random.Replace("###") },
                            //IEC62056InstantaneousVoltageL3Attribute _ => new string[] { faker.Random.Replace("###") },
                            //IEC62056InstantaneousCurrentL1Attribute _ => new string[] { faker.Random.Replace("###") },
                            //IEC62056InstantaneousCurrentL2Attribute _ => new string[] { faker.Random.Replace("###") },
                            //IEC62056InstantaneousCurrentL3Attribute _ => new string[] { faker.Random.Replace("###") },
                            //IEC62056VoltageCurrentDisplacementL1Attribute _ => new string[] { faker.Random.Replace("###") },
                            //IEC62056VoltageCurrentDisplacementL2Attribute _ => new string[] { faker.Random.Replace("###") },
                            //IEC62056VoltageCurrentDisplacementL3Attribute _ => new string[] { faker.Random.Replace("###") },
                            //IEC62056InstantaneousPowerFactorAttribute _ => new string[] { faker.Random.Replace("###") },
                            //IEC62056InstantaneousPowerFactorL1Attribute _ => new string[] { faker.Random.Replace("###") },
                            //IEC62056InstantaneousPowerFactorL2Attribute _ => new string[] { faker.Random.Replace("###") },
                            //IEC62056InstantaneousPowerFactorL3Attribute _ => new string[] { faker.Random.Replace("###") },
                            _ => throw new NotImplementedException()
                        });

                        break;

                    case DeviceModelKind.EmhLZQJ:
                        attribute.AcquireValue(Encoding.ASCII.GetBytes(KnownDeviceModels.LdnForEmhLZQJDemo));
                        break;

                    case DeviceModelKind.Siemens7E:
                        attribute.AcquireValue(attribute switch
                        {
                            IEC21SiemensSRNAttribute _ => new string[] {
                                faker.Random.Replace("#"), faker.Random.Replace("#"), faker.Random.Replace("#") },
                            IECSiemensClockDateAttribute _ => new string[] {
                                 faker.Random.Replace("#"), faker.Random.Replace("#"), faker.Random.Replace("#") },
                            IECSiemensClockTimeAttribute _ => new string[] {
                                 faker.Random.Replace("#"), faker.Random.Replace("#"), faker.Random.Replace("#") },
                            _ => throw new NotImplementedException()
                        });
                        break;

                    case DeviceModelKind.ElsterA1700:
                        attribute.AcquireValue(attribute switch
                        {
                            SerialNumberForElsterAttribute _ => new string[] {
                                faker.Random.Replace("#"), faker.Random.Replace("#"), faker.Random.Replace("#") },
                            IEC21ElsterClockObisAttribute _ => new string[] {
                                 faker.Random.Replace("#"), faker.Random.Replace("#"), faker.Random.Replace("#")},
                            IEC21ElsterCumulativeEnergyRegistersAttribute _ => new string[] {
                                 faker.Random.Replace("#"), faker.Random.Replace("#"), faker.Random.Replace("#") },
                            _ => throw new NotImplementedException()
                        });
                        break;
                    default:
                        attribute.AcquireValue(attribute switch
                        {                            
                            IEC21MetersitSRNAttribute _ => new string[] { faker.Random.Replace("#?######") },
                            IEC21MetersitMbusSRNAttribute _ => new string[] { "6365320093362603" },
                            IEC21MetersitGprsNBIoTSRNAttribute _ => new string[] { modelKind == DeviceModelKind.MetersitDomusNextNBIoTIec ?
                               "70D7540036932D03" : faker.Random.Replace("#?######") },                                                    
                            IEC21MetersitPDRAttribute _ => new string[] { faker.Random.Replace("##############") },
                            IEC21MetersitDeviceStatusAttribute _ => new string[] { faker.Random.Number(0, 1).ToString() },
                            IEC21MetersitFirmwareMetrologicalVersionAttribute _ => new string[] { KnownDeviceModels.MetrologicalFirmwareForMetersit169Demo },
                            IEC21MetersitFirmwareNonMetrologicalVersionAttribute _ => new string[] { "O70139A4" }, //{ "O70139A4" },
                            IEC21MetersitClockAttribute _ => new string[] {
                                faker.Random.Replace("####"), faker.Random.Replace("#") },
                            IEC21MetersitClockDaylightSavingsEnabledAttribute _ => new string[] { "0", "1", "0", "0" },
                            IEC21MetersitClockDaylightSavingsBeginAttribute _ => new string[] { "ffff03fe0702000000007880" },
                            IEC21MetersitClockDaylightSavingsEndAttribute _ => new string[] { "ffff0afe0703000000003c00" },
                            IEC21MetersitCurrentIndexOfConvertedVolumeUnderAlarmAttribute _ => new string[] {
                                faker.Random.Replace("#######") },
                            IEC21MetersitCurrentIndexOfConvertedVolumeAttribute _ => new string[] {
                                faker.Random.Replace("#.###*m3") },
                            IEC21MetersitValveControlStateAttribute _ => new string[] {
                                ((int)faker.PickRandom<ValveControlStateValue>()).ToString() },
                            IEC21MetersitValveOutputStateAttribute _ => new string[] { "1" },
                            IEC21MetersitAutoConnectModeAttribute _ => new string[] { "00" }, //"01" },
                            IEC21MetersitRFChannelAttribute _ => new string[] { "010504" },
                            IEC21MetersitPM1PushSchedulerAttribute _ => new string[] { "FFFFFFFFFF110000", "0000000000000000", "0000000000000000", "0000000000000000" },
                            IEC21MetersitWakeUpSchedulerAttribute _ => new string[] {
                                faker.Random.Replace("###"), faker.Random.Replace("#####") },
                            IEC21MetersitAPNAttribute _ => new string[] { faker.Random.Replace("????.???.??") },
                            IEC21MetersitActiveIpAttribute _ => new string[] { faker.Internet.Ip() },
                            IEC21MetersitPortAttribute _ => new string[] { faker.Internet.Port().ToString() },
                            IEC21MetersitActiveUsernameAttribute _ => new string[] { faker.Internet.UserName() },
                            IEC21MetersitActivePasswordAttribute _ => new string[] { faker.Internet.Password(6) },
                            IEC21MetersitActivePinAttribute _ => new string[] { faker.Random.Replace("####") },
                            IEC21MetersitEventLogbookAttribute _ => new string[] { "00000000249EB51B04005009BD1B01" },//"050000004C44AD1B04010200001801FF" },//{ ((int)10).ToString() },
                            //IEC21MetersitEventLogbookAttribute _ => new string[] { "050000004C44AD1B04010200001801FF" },//{ ((int)10).ToString() },
                            IEC21MetersitDailyLoadProfileAttribute _ => new string[] { "1BE7336A000A3DFE0000000000000018", "60454E1BA6B81D0000000000010100" },
                            IEC21MetersitVbVe269Attribute _ => new string[] { "1BE7336A000A3DFE0000000000000018" },
                            //, "1B96C7EA000000000000000000000000" , "1B96C7EA000000000000000000000000", "E039521BA6B81D0000000000010100"},
                            IEC21MetersitEventLogbookEntriesAttribute _ => new string[] { "95014700" }, //"49000200"
                            IEC21MetersitCurrentDiagnosticsAttribute _ => new string[] { "2000800102028000" }, //{ "0000000000028000" },
                            IEC21MetersitPM1RandomisationOffsetAttribute _ => new string[] {
                                faker.Random.Replace("###"), faker.Random.Replace("#####") },
                            IEC21MetersitPM1AffiliationStatusAttribute _ => new string[] { "1" },
                            _ => throw new NotImplementedException()
                        });
                        break;
                }

            }
            catch (NotImplementedException ex)
            {
                Logger.WriteTrace(b => b.Add($"attribute {attribute.Name} NotImplementedException")
                                        .AddTag(TMLogTag.DeviceCommFlow));
                return new TrnTaskOutcome<List<IEC21TMDeviceField>>(ex);
            }
            catch (OperationCanceledException ex)
            {
                Logger.WriteTrace(b => b.Add($"Read Task Canceled").AddTag(TMLogTag.DeviceCommFlow));
                return new TrnTaskOutcome<List<IEC21TMDeviceField>>(ex);
            }
            catch (Exception ex)
            {
                Logger.WriteError(b => b.Add($"Fail on reading: {attribute} - value: {attribute.Value.ValueToString()}")
                                        .AddTag(TMLogTag.DeviceCommFlow));
                attribute.AcquireValue(ex);
            }

            return new TrnTaskOutcome<List<IEC21TMDeviceField>>();
        }
    }
}
#endif