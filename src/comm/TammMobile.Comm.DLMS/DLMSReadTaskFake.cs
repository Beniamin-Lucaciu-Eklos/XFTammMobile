#if DEBUG_TEST_FEATURES
using Bogus;
using Bogus.DataSets;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using TammMobile.Comm.Dlms.Attributes;
using TammMobile.Comm.Dlms.Attributes.DlmsBase.Batteries;
using TammMobile.Comm.Dlms.Attributes.DlmsBase.Clock;
using TammMobile.Comm.Dlms.Attributes.DlmsBase.Communication;
using TammMobile.Comm.Dlms.Attributes.DlmsBase.Firmware;
using TammMobile.Comm.Dlms.Attributes.DlmsBase.General;
using TammMobile.Comm.Dlms.Attributes.LLSCP.Actaris.Energy;
using TammMobile.Comm.Dlms.Attributes.LLSCP.Actaris.Reading;
using TammMobile.Comm.Dlms.Attributes.LLSCP.ItronCommon.Communication;
using TammMobile.Comm.Dlms.Attributes.LLSCP.ItronCommon.General;
using TammMobile.Comm.Dlms.Attributes.LLSCP.ItronCommon.Valve;
using TammMobile.Comm.Dlms.Attributes.LLSCP.ItronCorus.General;
using TammMobile.Comm.Dlms.Attributes.LLSCP.ItronCorus.Readings.Events;
using TammMobile.Comm.Dlms.Attributes.LLSCP.ItronGallus.General;
using TammMobile.Comm.Dlms.Attributes.LLSCP.ItronRF1sVG.Batteries;
using TammMobile.Comm.Dlms.Attributes.LLSCP.ItronRF1sVG.General;
using TammMobile.Comm.Dlms.Attributes.LLSCP.ItronRF1sVG.Valve;
using TammMobile.Comm.Dlms.Attributes.UniTS.Batteries;
using TammMobile.Comm.Dlms.Attributes.UniTS.Clock;
using TammMobile.Comm.Dlms.Attributes.UniTS.Communication;
using TammMobile.Comm.Dlms.Attributes.UniTS.Firmware;
using TammMobile.Comm.Dlms.Attributes.UniTS.General;
using TammMobile.Comm.Dlms.Attributes.UniTS.Readings.DailyLoadProfile;
using TammMobile.Comm.Dlms.Attributes.UniTS.Readings.Events;
using TammMobile.Comm.Dlms.Attributes.UniTS.Readings.HourlyLoadProfile;
using TammMobile.Comm.Dlms.Attributes.UniTS.Valve;
using TammMobile.Comm.Dlms.Attributes.UniTSFiorentini.Communication;
using TammMobile.Comm.Dlms.Attributes.UniTSFiorentini.General;
using TammMobile.Comm.Dlms.Attributes.UniTSFiorentini.Reading.Alarms;
using TammMobile.Comm.Dlms.Attributes.UniTSFiorentini.Reading.DailyLoadProfile;
using TammMobile.Comm.Dlms.Attributes.UniTSFiorentini.Reading.Events;
using TammMobile.Comm.Dlms.Attributes.UniTSFiorentini.Valve;
using TammMobile.Comm.Dlms.Attributes.UniTSMetersit.Communication;
using TammMobile.Comm.Dlms.Attributes.UniTSMetersit.Reading.HourlyLoadProfile;
using TammMobile.Comm.Dlms.Attributes.UniTSNBioT.Communication;
using TammMobile.Comm.Dlms.Attributes.UniTSNBIoT.Communication;
using TammMobile.Comm.Dlms.Attributes.UniTSSamgas.Communication;
using TammMobile.Comm.Dlms.Attributes.UniTSSiconia.Communication;
using TammMobile.Comm.Dlms.Attributes.UniTSWaterTech.Communication;
using TammMobile.Comm.Dlms.Attributes.UniTSWaterTech.Readings;
using TammMobile.Comm.Dlms.Layers;
using TammMobile.Comm.Dlms.Types.General;
using TammMobile.Comm.DLMS.Attributes.UniTS.Readings.DailyLoadProfile;
using TammMobile.Comm.DLMS.Attributes.UniTS.Readings.Enrolling;
using TammMobile.Comm.DLMS.Attributes.UniTSFiorentini.Reading.Alarms;
using TammMobile.Comm.DLMS.Attributes.UniTSWaterTech.Readings;
using TammMobile.Comm.Shared.Types.Valve;
using TammMobile.Core;
using TammMobile.Core.Devices;
using TammMobile.Core.Devices.Models;
using TammMobile.Core.Devices.Values;
using TammMobile.Core.Diagnostics;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Tap;
using Terranova.CrossPlatform.Core.Diagnostics;
using Terranova.Tamm.Abstractions;
using Tsm.Dlms.Type;

namespace TammMobile.Comm.Dlms
{
    public class DLMSReadTaskFake : DLMSAttributeOperationTask
    {
        public DLMSReadTaskFake(IDLMSLayer dlmsLayer, List<DLMSFieldBase> attributes, CancellationToken cancellationToken, ITrnLogger logger)
            : base(nameof(DLMSReadTaskFake), attributes, cancellationToken, logger)
        {
            Attributes = attributes;
        }

        protected override async Task<TrnTaskOutcome<List<DLMSFieldBase>>> PerformAttributeActionAsync(DLMSFieldBase attribute)
        {
            try
            {
                await Task.Delay(1).ConfigureAwait(false);

                //              Logger.WriteTrace(b => b.Add("Successfully read", attribute).Add(dlmsData.Value.ValueToString()).AddTag(TMLogTag.DeviceCommFlow));

                //                Logger.WriteTrace(b => b.Add("Successfully acquired", attribute.Value.ValueToString()).AddTag(TMLogTag.DeviceCommFlow));

                //TMBL [MOCK]
                var faker = new Faker();

                if (attribute is LdnForUniTSAttribute)
                {
                    switch (attribute.Device.Model.Kind)
                    {
                        case DeviceModelKind.SamgasRse169:
                            attribute.AcquireValue(Encoding.ASCII.GetBytes(KnownDeviceModels.LdnForSamgas169Demo));
                            break;

                        case DeviceModelKind.SamgasRseGsm:
                            attribute.AcquireValue(Encoding.ASCII.GetBytes(KnownDeviceModels.LdnForSamgasGsmDemo));
                            break;

                        case DeviceModelKind.SamgasRseNBIoT:
                            attribute.AcquireValue(Encoding.ASCII.GetBytes(KnownDeviceModels.LdnForSamgasNBIOTDemo));
                            break;

                        case DeviceModelKind.ItronGallusSvg:
                            attribute.AcquireValue(Encoding.ASCII.GetBytes(KnownDeviceModels.LdnForItronGallusR1sVGDemo));
                            break;

                        //case DeviceModelKind.ItronGallusCell:
                        //    attribute.AcquireValue(Encoding.ASCII.GetBytes(KnownDeviceModels.LdnForItronCellDemo));
                        //    break;

                        case DeviceModelKind.ItronRf1Svg:
                            attribute.AcquireValue(Encoding.ASCII.GetBytes(KnownDeviceModels.LdnForItronRF1sVGDemo));
                            break;

                        //case DeviceModelKind.LandisGYR169:
                        //    attribute.AcquireValue(Encoding.ASCII.GetBytes(KnownDeviceModels.LdnForLANDISGYR169Demo));
                        //    break;

                        //case DeviceModelKind.DigicomGateway:
                        //    attribute.AcquireValue(Encoding.ASCII.GetBytes(KnownDeviceModels.LdnForDigicomGatewayDemo));
                        //    break;

                        //case DeviceModelKind.TiesseGateway:
                        //    attribute.AcquireValue(Encoding.ASCII.GetBytes(KnownDeviceModels.LdnForTiesseGatewayDemo));
                        //    break;

                        //case DeviceModelKind.Terranova169:
                        //    attribute.AcquireValue(Encoding.ASCII.GetBytes(KnownDeviceModels.LdnForTERRANOVA169Demo));
                        //    break;

                        //case DeviceModelKind.TerranovaGateway:
                        //    attribute.AcquireValue(Encoding.ASCII.GetBytes(KnownDeviceModels.LdnForTERRANOVAGatewayDemo));
                        //    break;

                        //case DeviceModelKind.MenowattGateway:
                        //    attribute.AcquireValue(Encoding.ASCII.GetBytes(KnownDeviceModels.LdnForMenoWattGatewayDemo));
                        //    break;

                        //case DeviceModelKind.JanzC3801r4lrfNBIoT:
                        //    attribute.AcquireValue(Encoding.ASCII.GetBytes(KnownDeviceModels.LdnForJanz3801Demo));
                        //    break;

                        case DeviceModelKind.SiconiaNBIoT:
                            attribute.AcquireValue(Encoding.ASCII.GetBytes(KnownDeviceModels.LdnForSiconiaNBIoTDemo));
                            break;

                        case DeviceModelKind.SiconiaNtcNBIoT:
                            attribute.AcquireValue(Encoding.ASCII.GetBytes(KnownDeviceModels.LdnForSiconiaNBIoTDemo));
                            break;

                        case DeviceModelKind.Siconia169:
                            attribute.AcquireValue(Encoding.ASCII.GetBytes(KnownDeviceModels.LdnForSiconia169Demo));
                            break;

                        case DeviceModelKind.IskraMT880:
                            attribute.AcquireValue(Encoding.ASCII.GetBytes(KnownDeviceModels.LdnForIskraMT880Demo));
                            break;

                        case DeviceModelKind.ActarisSL7000:
                            attribute.AcquireValue(Encoding.ASCII.GetBytes(KnownDeviceModels.LdnForActarisSL7000Demo));
                            break;

                        case DeviceModelKind.LandisGyrZmdDlms:
                            attribute.AcquireValue(Encoding.ASCII.GetBytes(KnownDeviceModels.LdnForLandisGYRZMDDemo));
                            break;

                        case DeviceModelKind.FiorentiniSsmIcon250Lte:
                            attribute.AcquireValue(Encoding.ASCII.GetBytes(KnownDeviceModels.LdnForFiorentiniSSMIcon250Demo));
                            break;

                        case DeviceModelKind.ZennerGsm:
                            attribute.AcquireValue(Encoding.ASCII.GetBytes(KnownDeviceModels.LdnForZennerGsmDemo));
                            break;

                        case DeviceModelKind.ZennerNBIoT:
                            attribute.AcquireValue(Encoding.ASCII.GetBytes(KnownDeviceModels.LdnForZennerNBIoTDemo));
                            break;

                        case DeviceModelKind.AemEus169:
                            attribute.AcquireValue(Encoding.ASCII.GetBytes(KnownDeviceModels.LdnForAemEus169Demo));
                            break;

                        case DeviceModelKind.AemEus2169:
                            attribute.AcquireValue(Encoding.ASCII.GetBytes(KnownDeviceModels.LdnForAemEus2169Demo));
                            break;

                        case DeviceModelKind.AemEusGsm:
                            attribute.AcquireValue(Encoding.ASCII.GetBytes(KnownDeviceModels.LdnForAemGsmDemo));
                            break;

                        case DeviceModelKind.MetersitDomusNextGprsDlms:
                        case DeviceModelKind.MetersitDomusNextNBIoTDlms:
                        case DeviceModelKind.MetersitCINBIoTDlms13:
                            attribute.AcquireValue(Encoding.ASCII.GetBytes(KnownDeviceModels.LdnForMetersitDomusNextGprsDlmsDemo));
                            break;

                        case DeviceModelKind.DigicomGateway:
                            attribute.AcquireValue(Encoding.ASCII.GetBytes(KnownDeviceModels.LdnForDigicomGatewayDemo));
                            break;

                        default:
                            break;
                    }
                }
                else if (attribute is PM1AffiliationParamsForUniTSAttribute)
                {
                    object[] pm1AffiliationParams = new object[3];
                    pm1AffiliationParams[0] = faker.Random.Byte(1, 40);
                    pm1AffiliationParams[1] = faker.Random.Byte(1, 10);
                    pm1AffiliationParams[2] = (ushort)(faker.PickRandom<PhysicalChannelInformationPlanFlags>());
                    attribute.AcquireValue(pm1AffiliationParams);
                }
                else if (attribute is PM1LogbookEntriesInUseForUniTSAttribute)
                {
                    attribute.AcquireValue(faker.Random.UInt(1, 40));
                }
                else if (attribute is PM1LogbookCaptureObjectsForUniTSAttribute)
                {
                    attribute.AcquireValue(faker.Random.UInt(1, 40));
                }
                else if (attribute is PdrForUniTSAttribute || attribute is PDRForItronLLSCPAttribute)
                {
                    attribute.AcquireValue(Encoding.ASCII.GetBytes(KnownDeviceModels.MeteringPointIdForDemo));
                }
                else if (attribute is ClockTimeForUniTSAttribute)
                {
                    DLMSDateTime startTime = new DLMSDateTime(DateTime.Now, DLMSDateTimeFormat.DateTime);
                    var rawStartTime = startTime.GetBytes();
                    attribute.AcquireValue(rawStartTime);
                }
                else if (attribute is UnixTimeForUniTSAttribute)
                {
                    var dt = DateTime.Now;
                    uint unixSeconds = dt.ToUnixSeconds();
                    attribute.AcquireValue(unixSeconds);
                }
                else if (attribute is ClockDaylightSavingsBeginForUniTSAttribute)
                {
                    byte[] byDaylightBegin = new byte[] { (byte)0xFF, (byte)0xFF, (byte)0x03, (byte)0xFE, (byte)0x07, (byte)0x01, (byte)0x00, (byte)0x00, (byte)0x00, (byte)0x00, (byte)0x3C, (byte)0x80 };
                    attribute.AcquireValue(byDaylightBegin);
                }
                else if (attribute is ClockDaylightSavingsEndForUniTSAttribute)
                {
                    byte[] byDaylightEnd = new byte[] { (byte)0xFF, (byte)0xFF, (byte)0x0A, (byte)0xFE, (byte)0x07, (byte)0x02, (byte)0x00, (byte)0x00, (byte)0x00, (byte)0x00, (byte)0x00, (byte)0x00 };
                    attribute.AcquireValue(byDaylightEnd);
                }
                else if (attribute is ClockDaylightSavingsDeviationAttribute)
                {
                    attribute.AcquireValue((byte)0xFF);
                }
                else if (attribute is ClockTimeZoneForUniTSAttribute)
                {
                    //Pacific_SA_Standard_Time("056", true, false, -240), deviation -240
                    //short tz = (short) RetiTimeZoneCode.Pacific_Standard_Time.getDeviation();
                    short tz = -240;
                    attribute.AcquireValue(tz);
                }
                else if (attribute is MetrologicalFirmwareVersionAsciiFormatForUniTSAttribute)
                {
                    string fwVersion;
                    switch (attribute.Device.Model.Kind)
                    {
                        case DeviceModelKind.MetersitDomusNextGprsDlms:
                            fwVersion = "GL01";
                            break;

                        default:
                            fwVersion = $"{faker.System.Version().Major}.{faker.System.Version().Minor}";
                            break;
                    }

                    byte[] bytes = Encoding.ASCII.GetBytes(fwVersion);

                    attribute.AcquireValue(bytes);
                }
                else if (attribute is NonMetrologicalFirmwareVersionAsciiFormatForUniTSAttribute)
                {
                    string nonFwVersion;

                    switch (attribute.Device.Model.Kind)
                    {
                        case DeviceModelKind.MetersitDomusNextGprsDlms:
                            nonFwVersion = "U400";
                            break;

                        default:
                            nonFwVersion = $"{faker.System.Version().Major}.{faker.System.Version().Minor}";
                            break;
                    }

                    byte[] bytes = Encoding.ASCII.GetBytes(nonFwVersion);

                    attribute.AcquireValue(bytes);
                }
                else if (attribute is MetrologicalFirmwareVersionAttribute)
                {
                    var octetStringAttribute = (DLMSOctetStringAttribute)attribute;
                    byte[] fwVersion;

                    switch (attribute.Device.Model.Kind)
                    {
                        case DeviceModelKind.FiorentiniSsmIcon250Lte:
                            //case DeviceModelKind.FiorentiniHmeGsm:
                            //fwVersion = new byte[] { 2, 55, 0, 0, 0, 0 }; //Gen1
                            //fwVersion = new byte[] { 2, 60, 0, 0, 0, 0 }; //Gen2_260_248
                            //fwVersion = new byte[] { 2, 70, 0, 0, 0, 0 }; //LatestGen2
                            fwVersion = new byte[] { 2, 71, 0, 0, 0, 0 }; //Gen3
                            //fwVersion = new byte[] { 2, 55, 0, 0, 0, 0 }; //default (Gen3)
                            break;

                        case DeviceModelKind.SamgasRseNBIoT:
                        case DeviceModelKind.SamgasRse169:
                        case DeviceModelKind.SamgasRseGsm:
                            fwVersion = new byte[] { 3, 3, 0, 0, 0, 0 };
                            break;

                        //case DeviceModelKind.ItronGallusNet:
                        //    fwVersion = "024";
                        //    break;

                        //case DeviceModelKind.AemEus169:
                        //case DeviceModelKind.AemEus2169:
                        //case DeviceModelKind.AemEusGsm:
                        //    fwVersion = "AMM510";
                        //    break;

                        default:
                            //fwVersion = $"{faker.System.Version().Major}.{faker.System.Version().Minor}";
                            //fwVersion = new byte[] { 3, 3, 0, 0, 0, 0 };
                            fwVersion = new byte[] { 2, 71, 0, 0, 0, 0 }; //Gen3
                            break;
                    }

                    octetStringAttribute.AcquireValue(fwVersion);
                }
                else if (attribute is NonMetrologicalFirmwareVersionAttribute)
                {
                    var octetStringAttribute = (DLMSOctetStringAttribute)attribute;
                    byte[] nonFwVersion;

                    switch (attribute.Device.Model.Kind)
                    {
                        case DeviceModelKind.FiorentiniSsmIcon250Lte:
                            //case DeviceModelKind.FiorentiniHmeGsm:
                            //nonFwVersion = new byte[] { 2, 45, 0, 0, 0, 0 }; //Gen1
                            //nonFwVersion = new byte[] { 2, 48, 0, 0, 0, 0 }; //Gen2_260_248
                            //nonFwVersion = new byte[] { 2, 55, 0, 0, 0, 0 }; //LatestGen2
                            nonFwVersion = new byte[] { 2, 56, 0, 0, 0, 0 }; //Gen3
                            //nonFwVersion = new byte[] { 2, 60, 0, 0, 0, 0 }; //default (Gen3)
                            break;

                        case DeviceModelKind.SamgasRseNBIoT:
                        case DeviceModelKind.SamgasRse169:
                        case DeviceModelKind.SamgasRseGsm:
                            nonFwVersion = new byte[] { 10, 7, 0, 0, 0, 0 };
                            break;

                        //case DeviceModelKind.ItronGallusSvg:
                        //    nonFwVersion = "1.016"; //"2.016";
                        //    break;

                        //case DeviceModelKind.ItronGallusNet:
                        //    nonFwVersion = "042";
                        //    break;

                        //case DeviceModelKind.MeterItaliaEg4Ef4Gsm:
                        //    nonFwVersion = "3.5.04.01"; //"3.5.04.01"
                        //    break;

                        //case DeviceModelKind.AemEus169:
                        //    nonFwVersion = "AMMC412";
                        //    break;

                        //case DeviceModelKind.AemEus2169:
                        //case DeviceModelKind.AemEusGsm:
                        //    nonFwVersion = "AMG410";
                        //    break;

                        //case DeviceModelKind.MetersitDomusNextGprsDlms:
                        //    nonFwVersion = "U400"; //"";
                        //    break;

                        default:
                            //nonFwVersion = $"{faker.System.Version().Major}.{faker.System.Version().Minor}";
                            //nonFwVersion = new byte[] { 10, 7, 0, 0, 0, 0 };
                            nonFwVersion = new byte[] { 2, 56, 0, 0, 0, 0 }; //Gen3
                            break;
                    }

                    octetStringAttribute.AcquireValue(nonFwVersion);
                }
                else if (attribute is ClockDaylightSavingsEnabledForUniTSAttribute)
                {
                    attribute.AcquireValue(faker.Random.Bool());
                }
                else if (attribute is VBForUniTSAttribute)
                {
                    uint vb = faker.Random.UInt(30, 4000);
                    attribute.AcquireValue(vb);
                }
                else if (attribute is VEForUniTSAttribute)
                {
                    uint ve = faker.Random.UInt(30, 4000);
                    attribute.AcquireValue(ve);
                }
                else if (attribute is VMForUniTSAttribute
                        || attribute is VMEForItronCorusAttribute)
                {
                    uint vm = faker.Random.UInt(1, 8000);
                    attribute.AcquireValue(vm);
                }
                else if (attribute is StartOfConventionalGasDayForUniTSAttribute)
                {
                    object gashod;

                    switch (attribute.Device.Model.Kind)
                    {
                        case DeviceModelKind.AemEus169:
                        case DeviceModelKind.AemEusGsm:
                            gashod = new byte[] { 6, 0, 0, 0 };
                            break;

                        default:
                            gashod = new DlmsTimeValue { Hour = 6, Minute = 0, Second = 0, Hundred = 0 };
                            break;
                    }

                    attribute.AcquireValue(gashod);
                }
                else if (attribute is StartOfConventionalGasDayForItronLLSCPAttribute)
                {
                    //var gashod = new Tsm.Dlms.Type.DlmsTimeValue { Hour = 6, Minute = 0, Second = 0, Hundred = 0 };
                    //attribute.AcquireValue(gashod);
                }
                else if (attribute is StartOfConventionalGasDayForItronCorusAttribute)
                {
                    byte gashod = 4;
                    attribute.AcquireValue(gashod);
                }
                else if (attribute is AutoConnectCallingWindow1ForItronLLSCPAttribute)
                {
                    //byte gashod = 4;
                    //attribute.AcquireValue(gashod);

                    object[] rawValue = new DlmsData[2];
                    rawValue[0] = new DlmsOctetString(new byte[]{0xff,
                                                      0xff,
                                                      0xff,
                                                      0xff,
                                                      0xff,//DayOfWeek
                                                      0x07,
                                                      0x29,
                                                      0x00,
                                                      0x00,
                                                      0x80,
                                                      0x00,
                                                      0xff});
                    rawValue[1] = new DlmsOctetString(new byte[]{0xff,
                                                      0xff,
                                                      0xff,
                                                      0xff,
                                                      0xff,
                                                      0x07,
                                                      0x2E,
                                                      0x00,
                                                      0x00,
                                                      0x80,//Deviation, 0x8000 not specified (see BB pag.46)
                                                      0x00,//Deviation
                                                      0xff});
                    attribute.AcquireValue(rawValue);
                }
                else if (attribute is IMFrameCounterBaseAttribute)
                {
                    uint fc = faker.Random.UInt(30, 4000);
                    attribute.AcquireValue(fc);
                }
                else if (attribute is ValveOutputStateForUniTSAttribute
                        || attribute is ValveOutputStateForItronRF1sVGAttribute)
                {
                    bool autoDls = faker.Random.Bool();
                    //bool autoDls = true; //OPEN
                    attribute.AcquireValue(autoDls);
                }
                else if (attribute is ValveControlStateForUniTSAttribute)
                {
                    ValveControlStateValue vcs = ValveControlStateValue.Disconnected;
                    attribute.AcquireValue((byte)vcs);
                }
                else if (attribute is ValveClosureCauseForUniTSAttribute)
                {
                    object cc = (ushort)DBEnum.DBEnum<DLMSValveClosureCauseFlags>.GetConstants().Cast<int>().Sum();
                    attribute.AcquireValue(cc);
                }
                else if (attribute is ValveClosureCauseForUniTSFiorentiniSSMIcon250LteAttribute)
                {
                    var lastValveClosureCause = (byte)(faker.PickRandom<DLMSValveClosureCauseFiorentiniSSMIcon250LTECodes>());
                    attribute.AcquireValue(lastValveClosureCause);
                }
                else if (attribute is ValveConfigurationPGVForUniTSAttribute)
                {
                    var pgv = (ushort)DBEnum.DBEnum<ValveConfigurationPGVFlags>.GetConstants().Cast<int>().Sum();
                    attribute.AcquireValue(pgv);
                }
                else if (attribute is ValveConfigurationPGVForUniTSFiorentiniSSMIcon250LteAttribute)
                {
                    var pgv = (ushort)DBEnum.DBEnum<DLMSValveConfigurationPGVForFiorentiniSSMIcon250LTEFlags>.GetConstants().Cast<int>().Sum();
                    attribute.AcquireValue(pgv);
                }
                else if (attribute is NumberOfDaysWithoutCommsThresholdForUniTSAttribute)
                {
                    object[] obj = new DlmsData[2];
                    obj[0] = new DlmsLongUnsigned(faker.Random.UShort(1, 365));
                    attribute.AcquireValue(obj);
                }
                else if (attribute is LeakageTestParametersForUniTSAttribute)
                {
                    object[] obj = new DlmsData[2];
                    obj[0] = new DlmsLongUnsigned(faker.Random.UShort(1, 5));
                    obj[1] = new DlmsLongUnsigned(faker.Random.UShort(1, 6));
                    attribute.AcquireValue(obj);
                }
                else if (attribute is LeakageTestParametersForItronRF1sVGAttribute)
                {
                    ushort diagnostics = 123;
                    attribute.AcquireValue(diagnostics);
                }
                else if (attribute is LeakageTestParametersForUniTSFiorentiniSSMIcon250LteAttribute)
                {
                    var time = new DlmsLongUnsigned(faker.Random.UShort(30, 900));
                    attribute.AcquireValue(time.Value);
                }
                else if (attribute is DeviceStatusForUniTSAttribute)
                {
                    byte cc = (byte)faker.PickRandom<DeviceStatus>();
                    attribute.AcquireValue(cc);
                }
                else if (attribute is DeviceStatusForItronGallusAttribute)
                {
                    byte cc = (byte)0x06;
                    attribute.AcquireValue(cc);
                }
                else if (attribute is CurrentDiagnosticsForUniTSFiorentiniSSMIcon250LteAttribute)
                {
                    ushort diagnostics = 65535;
                    attribute.AcquireValue(diagnostics);
                }
                else if (attribute is CurrentDiagnosticsForUniTSAttribute)
                {
                    ushort diagnostics = 65535;
                    attribute.AcquireValue(diagnostics);
                }
                else if (attribute is ModemDiagnosticsForItronGallusAttribute
                        || attribute is ModemDiagnosticsForItronRF1sVGAttribute
                        || attribute is CurrentDiagnosticsForItronCorusAttribute)
                {
                    BitArray baValue = new BitArray(Enumerable.Range(0, 64).Select(x => true).ToArray());
                    attribute.AcquireValue(baValue);
                }
                else if (attribute is CurrentDiagnosticsForItronGallusAttribute
                        || attribute is CurrentDiagnosticsForItronRF1sVGAttribute)
                {
                    BitArray baValue = new BitArray(Enumerable.Range(0, 16).Select(x => true).ToArray());
                    attribute.AcquireValue(baValue);
                }
                else if (attribute is ValveConfigurationAdditionalSettingsForItronAttribute)
                {
                    BitArray baValue = new BitArray(Enumerable.Range(0, 16).Select(x => true).ToArray());
                    attribute.AcquireValue(baValue);
                }
                else if (attribute is DeviceStatusForItronCorusAttribute)
                {
                    BitArray baValue = new BitArray(Enumerable.Range(0, 5).Select(x => true).ToArray());
                    attribute.AcquireValue(baValue);
                }
                //else if (attribute is DLMSUniTSFiorentiniSSMDailyLoadProfileEntriesInUseDeviceField)
                //{
                //    Integer fc = 55;
                //    return new SimpleActionResult(this, fc);
                //}
                //else if (attribute is DLMSUniTSFiorentiniSSMMetrologicalLogbookEntriesInUseDeviceField)
                //{
                //    Integer fc = 66;
                //    return new SimpleActionResult(this, fc);
                //}
                //else if (attribute is DLMSUniTSFiorentiniSSMEventLogbookEntriesInUseDeviceField)
                //{
                //    Integer fc = 77;
                //    return new SimpleActionResult(this, fc);
                //}
                //else if (attribute is DLMSUniTSFiorentiniSSMGasPressureDeviceField)
                //{
                //    Integer fc = 7777666;
                //    return new SimpleActionResult(this, fc);
                //}
                //else if (attribute is DLMSUniTS12MonitoringCommunicationDataDeviceField)
                //{
                //    Object[] obj = new Object[9];
                //    obj[0] = (Integer)1;
                //    obj[1] = (Integer)2;
                //    obj[2] = (Integer)3;
                //    obj[3] = (Integer)4;
                //    obj[4] = (Integer)5;
                //    obj[5] = (Integer)6;
                //    obj[6] = (Integer)7;
                //    obj[7] = (Integer)8;
                //    obj[8] = (Integer)9;
                //    return new SimpleActionResult(this, obj);
                //}
                //else if (attribute is GSMDiagnosticStatusForUniTSSamgasNBIoTGen3Attribute)
                //{
                //    attribute.AcquireValue(DLMSSamgasGSMDiasticCustomStatus.NBIoTNetworkAttached);
                //}
                //else if (attribute is PP4StatusForUniTSSiconiaNBIoTAttribute)
                //{
                //    attribute.AcquireValue(15);
                //}
                //else if (attribute is DLMSUniTSPP4NetworkStatusDeviceField)
                //{
                //    Short st = PP4NetworkStatus.CommunicationTimeout;
                //    return new SimpleActionResult(this, st);

                //}
                //else if (attribute is DLMSUniTSFiorentiniSSMEventLogbookCaptureObjectsDeviceField)
                //{
                //    Object[] obj = new Object[3];
                //    obj[0] = RetiDateTime.getUnixTime(Calendar.getInstance()).intValue();
                //    obj[1] = (short)1;
                //    obj[2] = (byte)1;

                //    Object[] objRes = new Object[5];
                //    objRes[0] = obj;
                //    objRes[1] = obj;
                //    objRes[2] = obj;
                //    objRes[3] = obj;
                //    objRes[4] = obj;

                //    return new SimpleActionResult(this, objRes);
                //}
                //else if (attribute is DLMSUniTSFiorentiniSSMMetrologicalLogbookCaptureObjectsDeviceField)
                //{
                //    Object[] obj = new Object[3];
                //    obj[0] = RetiDateTime.getUnixTime(Calendar.getInstance()).intValue();
                //    obj[1] = (byte)1;
                //    obj[2] = (short)1;

                //    Object[] objRes = new Object[5];
                //    objRes[0] = obj;
                //    objRes[1] = obj;
                //    objRes[2] = obj;
                //    objRes[3] = obj;
                //    objRes[4] = obj;

                //    return new SimpleActionResult(this, objRes);
                //}
                //else if (attribute is DLMSUniTSFiorentiniSSMDailyLoadProfileCaptureObjectsDeviceField)
                //{
                //    Object[] obj = new Object[3];
                //    obj[0] = RetiDateTime.getUnixTime(Calendar.getInstance()).intValue();
                //    obj[1] = (int)12;
                //    obj[2] = (int)11;

                //    Object[] objRes = new Object[5];
                //    objRes[0] = obj;
                //    objRes[1] = obj;
                //    objRes[2] = obj;
                //    objRes[3] = obj;
                //    objRes[4] = obj;

                //    return new SimpleActionResult(this, objRes);
                //}
                else if (
                       //attribute is DLMSUniTSFiorentiniSSMMetrologicalEventCounterDeviceField ||
                       //       attribute is DLMSUniTSFiorentiniSSMEventCounterDeviceField ||
                       attribute is MetrologicalEventCounterForUniTSAttribute ||
                       attribute is NonMetrologicalEventCounterForUniTSAttribute ||
                       attribute is EventCounterForItronCorusAttribute
                       /*|| attribute is EventCounterForUniTSFiorentiniSSMIcon250LteAttribute*/)
                {

                    ushort ec = faker.Random.UShort(100, 499);
                    attribute.AcquireValue(ec);
                }
                else if (attribute is LTEMonitoringUniTSQoSAttribute
                         || attribute is LTEMonitoringUniTS13QoSAttribute)
                {
                    object[] qosRawValue = new object[5];
                    qosRawValue[0] = new DlmsInteger(faker.Random.SByte(1, 50));
                    qosRawValue[1] = new DlmsInteger(faker.Random.SByte(1, 50));
                    qosRawValue[2] = new DlmsUnsigned(faker.Random.Byte(1, 50));
                    qosRawValue[3] = new DlmsUnsigned(faker.Random.Byte(1, 50));
                    qosRawValue[4] = 5;

                    attribute.AcquireValue(qosRawValue);
                }
                else if (attribute is LTEMonitoringUniTSEclAttribute)
                {
                    var ecl = faker.Random.Int(1, 9);
                    attribute.AcquireValue(ecl);
                }
                else if (attribute is PinForUniTSAttribute)
                {
                    ushort pin = faker.Random.UShort(100, 9999);
                    attribute.AcquireValue(pin);
                }
                else if (attribute is PinForItronLLSCPAttribute)
                {
                    UInt32 pin = 1000;
                    attribute.AcquireValue(pin);
                }
                else if (attribute is PPPAuthenticationForUniTSAttribute)
                {
                    object[] ppp = new object[2];
                    string user = faker.Internet.UserName();
                    ppp[0] = new DlmsOctetString(Encoding.ASCII.GetBytes(user));
                    string password = faker.Internet.Password(6);
                    ppp[1] = new DlmsOctetString(Encoding.ASCII.GetBytes(password));
                    attribute.AcquireValue(ppp);
                }
                else if (attribute is AutoConnectDestinationListForPushSetup1UniTS12Attribute)
                {
                    var sac = Encoding.ASCII.GetBytes($"{faker.Internet.Ip()}:{faker.Internet.Port()}");
                    object[] destStructure = new object[3];
                    destStructure[0] = new DlmsEnum(faker.Random.Byte(2, 9));
                    destStructure[2] = new DlmsEnum(faker.Random.Byte(2, 9));
                    destStructure[1] = new DlmsOctetString(sac);
                    attribute.AcquireValue(destStructure);
                }
                else if (attribute is AutoConnectDestinationListForPushSetupBaseUniTS12Attribute)
                {
                    var sac = Encoding.ASCII.GetBytes($"{faker.Internet.Ip()}:{faker.Internet.Port()}");
                    object[] destStructure = new DlmsData[3];
                    destStructure[0] = new DlmsEnum(faker.Random.Byte(2, 9));
                    destStructure[2] = new DlmsEnum(faker.Random.Byte(2, 9));
                    destStructure[1] = new DlmsOctetString(sac);
                    attribute.AcquireValue(destStructure);
                }
                else if (attribute is AutoConnectDestinationListForUniTSAttribute)
                {
                    object[] sac = new DlmsData[1];
                    sac[0] = new DlmsVisibleString($"{faker.Internet.Ip()}:{faker.Internet.Port()}");
                    attribute.AcquireValue(sac);
                }
                else if (attribute is AutoConnectDestinationListForPushSetup1SamgasNBioTGen2UniTSAttribute)
                {
                    object[] sac = new object[1];
                    byte[] bytes = faker.Internet.IpAddress().GetAddressBytes();
                    sac[0] = new object[]{
                        faker.Random.Byte(2,10),
                        bytes,
                        faker.Random.Byte(2,10)
                    };
                    attribute.AcquireValue(sac);
                }
                else if (attribute is MetrologicalLogbookProfileEntriesForUniTSAttribute
                        || attribute is MetrologicalLogBookProfileEntriesForItronCorusAttribute)
                {
                    attribute.AcquireValue((UInt32)3);
                }
                else if (attribute is MetrologicalLogbookProfileEntriesForUniTSFiorentiniSSMIcon250LteAttribute)
                {
                    attribute.AcquireValue(3);
                }
                else if (attribute is MetrologicalEventCounterForUniTSAttribute)
                {
                    attribute.AcquireValue(3);
                }
                else if (attribute is NonMetrologicalEventCounterForUniTSAttribute)
                {
                    attribute.AcquireValue(3);
                }
                else if (attribute is DailyLoadProfileEntriesInUseForUniTSAttribute
                    || attribute is DailyLoadProfileEntriesInUseForUniTSFiorentiniSSMIcon250LteAttribute)
                {
                    attribute.AcquireValue(3);
                }
                else if (attribute is DailyLoadProfileCaptureObjectsForUniTSAttribute
                         || attribute is DailyLoadProfileCaptureObjectsForVbVeAsVmVmeUniTSAttribute
                         || attribute is DailyLoadProfileCaptureObjectsForWaterTechUniTSAttribute
                         || attribute is DailyLoadProfileCaptureObjectsForWaterTechNtcVbVeAsVmVmeUniTSAttribute)
                {
                    var dlmsDataValues = new List<DlmsData>();
                    for (int i = 0; i < 3; i++)
                    {
                        DlmsStruct dlmsDataValue = new DlmsStruct(new DlmsData[] {
                            new DlmsDoubleLongUnsigned(faker.Random.UInt(1, 200)),
                            new DlmsDoubleLongUnsigned(faker.Random.UInt(1, 200)),
                            new DlmsDoubleLongUnsigned(faker.Random.UInt(1, 200)),
                            new DlmsDoubleLongUnsigned(faker.Random.UInt(1, 200)),
                        });
                        dlmsDataValues.Add(dlmsDataValue);
                    }

                    object rawValue = dlmsDataValues.ToArray();
                    attribute.AcquireValue(rawValue);
                }
                else if (attribute is DailyLoadProfileCaptureObjectsForUniTSFiorentiniSSMIcon250LteAttribute)
                {
                    var dlmsDataValues = new List<DlmsData>();
                    var diagnostics = (ushort)DBEnum.DBEnum<CurrentDiagnosticsValue>.GetConstants().Cast<int>().Sum();
                    for (int i = 0; i < 3; i++)
                    {
                        var fakeDate = faker.Date.Soon(3);
                        var statistics = new DlmsStruct(new DlmsData[]{
                               new DlmsDoubleLong(faker.Random.Int(1000, 4000)),
                               new DlmsDoubleLong(faker.Random.Int(1000, 3000)),
                               new DlmsDoubleLong(faker.Random.Int(1000, 4000)),
                               new DlmsDoubleLong(faker.Random.Int(1000, 2000)),
                               new DlmsLongUnsigned(faker.Random.UShort(100,800)),
                               new DlmsLongUnsigned(faker.Random.UShort(100,800)),
                               new DlmsLongUnsigned(faker.Random.UShort(100,800)),
                               new DlmsLongUnsigned(faker.Random.UShort(100,800)),
                               new DlmsDoubleLongUnsigned(faker.Random.UInt(1000, 3000)),
                               new DlmsDoubleLongUnsigned(faker.Random.UInt(1000, 3000)),
                               new DlmsDoubleLongUnsigned(faker.Random.UInt(1000, 3000)),
                               new DlmsDoubleLongUnsigned(faker.Random.UInt(1000, 3000)),
                               new DlmsEnum(faker.Random.Byte(1,100)),
                               new DlmsEnum(faker.Random.Byte(1,100)),
                               new DlmsEnum(faker.Random.Byte(1,100)),
                               new DlmsEnum(faker.Random.Byte(1,100)),
                               new DlmsEnum(faker.Random.Byte(1,100)),
                               new DlmsEnum(faker.Random.Byte(1,100)),
                               new DlmsEnum(faker.Random.Byte(1,100)),
                               new DlmsEnum(faker.Random.Byte(1,100)),
                               new DlmsLongUnsigned(faker.Random.UShort(10,60)),
                               new DlmsLongUnsigned(faker.Random.UShort(10,60)),
                               new DlmsLongUnsigned(faker.Random.UShort(10,60)),
                               new DlmsLongUnsigned(faker.Random.UShort(10,60)),
                               new DlmsLongUnsigned(faker.Random.UShort(10,60)),
                               new DlmsOctetString(new byte[]{(byte)(fakeDate.Year >> 8),
                                                      (byte)(fakeDate.Year & 0xff),
                                                      (byte)fakeDate.Month,
                                                      (byte)fakeDate.Day,
                                                      0xff,//DayOfWeek
                                                      (byte)fakeDate.Hour,
                                                      (byte)fakeDate.Minute,
                                                      (byte)fakeDate.Second,
                                                      0xff,//Hundredths, not specified
                                                      0x80,//Deviation, 0x8000 not specified (see BB pag.46)
                                                      0x00,//Deviation
                                                      0xff})
                    });
                        DlmsStruct dlmsDataValue = new DlmsStruct(new DlmsData[] {
                            new DlmsDoubleLongUnsigned(faker.Random.UInt(1, 200)),
                            new DlmsDoubleLongUnsigned(faker.Random.UInt(1, 200)),
                            new DlmsDoubleLongUnsigned(faker.Random.UInt(1, 200)),
                            new DlmsLongUnsigned(diagnostics),
                            statistics
                        });
                        dlmsDataValues.Add(dlmsDataValue);
                    }

                    object rawValue = dlmsDataValues.ToArray();
                    attribute.AcquireValue(rawValue);
                }
                //else if (attribute is MetrologicalEventCounterForUniTSFiorentiniSSMIcon250LteAttribute)
                //{
                //    attribute.AcquireValue((ushort)3);
                //}
                else if (attribute is HourlyLoadProfileEntriesInUseForUniTS13Attribute
                    || attribute is HourlyLoadProfileEntriesInUseForMetersitCINBIoTAttribute)
                {
                    attribute.AcquireValue(72);
                }
                else if (attribute is HourlyLoadProfileCaptureObjectsForUniTS13Attribute
                    || attribute is HourlyLoadProfileCaptureObjectsForMetersitCINBIoTAttribute)
                {
                    DateTime start = new(2025, 1, 6, 0, 0, 0, DateTimeKind.Utc);

                    var dlmsDataValues = new List<DlmsData>();
                    for (int i = 0; i < 72; i++)
                    {
                        var ts = start.AddHours(i);

                        DlmsStruct dlmsDataValue = new DlmsStruct(
                            new DlmsLongUnsigned(faker.Random.UShort(1, 200)),
                            new DlmsLongUnsigned(faker.Random.UShort(1, 200)),
                            new DlmsLongUnsigned(faker.Random.UShort(1, 200)),
                            new DlmsDoubleLongUnsigned(ts.ToUnixSeconds())
                        );
                        dlmsDataValues.Add(dlmsDataValue);
                    }

                    object rawValue = dlmsDataValues.ToArray();
                    attribute.AcquireValue(rawValue);
                }
                else if (attribute is MetrologicalLogbookEntriesInUseForUniTSAttribute
                    || attribute is MetrologicalLogbookEntriesInUseForUniTSFiorentiniSSMIcon250LteAttribute
                    || attribute is MetrologicalLogBookEntriesInUseForItronCorusAttribute)
                {
                    attribute.AcquireValue((uint)3);
                }
                else if (attribute is MetrologicalLogbookCaptureObjectsForUniTSAttribute
                    || attribute is MetrologicalLogBookCaptureObjectsForItronCorusAttribute)
                {
                    var dlmsDataValues = new List<DlmsData>();
                    for (int i = 0; i < 3; i++)
                    {
                        DlmsStruct dlmsDataValue = new DlmsStruct(new DlmsData[] {
                            new DlmsDoubleLongUnsigned(faker.Random.UInt(1, 200)),
                            new DlmsUnsigned((byte)faker.Random.Byte(1, 181)),
                            new DlmsLongUnsigned(faker.Random.UShort(1, 30)),
                        });
                        dlmsDataValues.Add(dlmsDataValue);
                    }

                    object rawValue = dlmsDataValues.ToArray();
                    attribute.AcquireValue(rawValue);
                }
                else if (attribute is MetrologicalLogbookCaptureObjectsForUniTSFiorentiniSSMIcon250LteAttribute)
                {
                    var dlmsDataValues = new List<DlmsData>();
                    for (int i = 0; i < 3; i++)
                    {
                        DlmsStruct dlmsDataValue = new DlmsStruct(new DlmsData[] {
                            new DlmsDoubleLongUnsigned(faker.Random.UInt(1, 200)),
                            new DlmsUnsigned((byte)faker.Random.Byte(1, 181)),
                            new DlmsLongUnsigned(faker.Random.UShort(1, 30)),
                        });
                        dlmsDataValues.Add(dlmsDataValue);
                    }

                    object rawValue = dlmsDataValues.ToArray();
                    attribute.AcquireValue(rawValue);
                }
                else if (attribute is EventLogbookEntriesInUseForUniTSAttribute
                    || attribute is NonMetrologicalLogbookEntriesInUseForUniTSFiorentiniSSMIcon250LteAttribute)
                {
                    attribute.AcquireValue((uint)3);
                }
                else if (attribute is NonMetrologicalLogbookProfileEntriesForUniTSFiorentiniSSMIcon250LteAttribute
                    || attribute is EventLogbookProfileEntriesForUniTSAttribute)
                {
                    attribute.AcquireValue((uint)3);
                }
                else if (attribute is NonMetrologicalEventsCaptureObjectsForUniTSAttribute)
                {
                    var dlmsDataValues = new List<DlmsData>();
                    for (int i = 0; i < 3; i++)
                    {
                        DlmsStruct dlmsDataValue = new DlmsStruct(new DlmsData[] {
                            new DlmsDoubleLongUnsigned(faker.Random.UInt(1, 200)),
                            new DlmsLongUnsigned(faker.Random.UShort(1, 30)),
                            new DlmsUnsigned((byte)faker.Random.Byte(1, 181)),
                        });
                        dlmsDataValues.Add(dlmsDataValue);
                    }

                    object rawValue = dlmsDataValues.ToArray();
                    attribute.AcquireValue(rawValue);
                }
                else if (attribute is NonMetrologicalLogbookCaptureObjectsForUniTSFiorentiniSSMIcon250LteAttribute)
                {
                    var dlmsDataValues = new List<DlmsData>();
                    for (int i = 0; i < 3; i++)
                    {
                        DlmsStruct dlmsDataValue = new DlmsStruct(new DlmsData[] {
                            new DlmsDoubleLongUnsigned(faker.Random.UInt(1, 200)),
                            new DlmsUnsigned(faker.Random.Byte(1, 30)),
                            new DlmsLongUnsigned(faker.Random.UShort(1, 30)),
                        });
                        dlmsDataValues.Add(dlmsDataValue);
                    }
                    object rawValue = dlmsDataValues.ToArray();
                    attribute.AcquireValue(rawValue);
                }
                else if (attribute is AlarmLogbookEntriesInUseForUniTSFiorentiniSSMIcon250LteAttribute)
                {
                    attribute.AcquireValue(3);
                }
                else if (attribute is AlarmCounterForUniTSFiorentiniSSMIcon250LteAttribute)
                {
                    attribute.AcquireValue((ushort)3);
                }
                else if (attribute is AlarmLogbookCaptureObjectsForUniTSFiorentiniSSMIcon250LteAttribute)
                {
                    var dlmsDataValues = new List<DlmsData>();
                    for (int i = 0; i < 3; i++)
                    {
                        DlmsStruct dlmsDataValue = new DlmsStruct(new DlmsData[] {
                            new DlmsDoubleLongUnsigned(faker.Random.UInt(1, 200)),
                            new DlmsUnsigned(faker.Random.Byte(1, 10)),
                            new DlmsLongUnsigned(faker.Random.UShort(1, 30)),
                        });
                        dlmsDataValues.Add(dlmsDataValue);
                    }
                    object rawValue = dlmsDataValues.ToArray();
                    attribute.AcquireValue(rawValue);
                }
                else if (attribute is NotEnrolledDetectedListProfileEntriesForUniTSGatewayAttribute
                         || attribute is EnrolledDetectedListProfileEntriesForUniTSGatewayAttribute
                         || attribute is WhiteListDevicesProfileEntriesForUniTSGatewayAttribute
                         || attribute is BlackListDevicesProfileEntriesForUniTSGatewayAttribute)
                {
                    attribute.AcquireValue((uint)100);
                }
                else if (attribute is NotEnrolledDetectedListEntriesInUseForUniTSGatewayAttribute
                         || attribute is EnrolledDetectedListEntriesInUseForUniTSGatewayAttribute
                         || attribute is WhiteListDevicesEntriesInUseForUniTSGatewayAttribute
                         || attribute is BlackListDevicesEntriesInUseForUniTSGatewayAttribute)
                {
                    //attribute.AcquireValue((uint)100); //[TMB-EMA] in order to check full list alarm
                    attribute.AcquireValue((uint)20);
                }
                else if (attribute is NotEnrolledDetectedListCaptureObjectsForUniTSGatewayAttribute
                         || attribute is EnrolledDetectedListCaptureObjectsForUniTSGatewayAttribute)
                {
                    Func<Faker, string> generatePeerLDN = faker => $"{faker.Random.String2(3, "ABCDEFGHIJKLMNOPQRSTUVWXYZ")}*" +
                                                                   $"{faker.Random.String2(12, "0123456789")}";

                    var dlmsDataValues = new List<DlmsData>();
                    for (int i = 0; i < 20; i++)
                    {
                        DlmsStruct dlmsEnrollingDataValue = new DlmsStruct(new DlmsData[] {
                            new DlmsDoubleLongUnsigned(faker.Random.UInt(1600000000, 1650000000)),
                            new DlmsDoubleLongUnsigned(faker.Random.UInt(1550000000, 1600000000)),
                            new DlmsOctetString(Encoding.ASCII.GetBytes(generatePeerLDN(faker))),
                        });
                        dlmsDataValues.Add(dlmsEnrollingDataValue);
                    }

                    object rawValue = dlmsDataValues.ToArray();
                    attribute.AcquireValue(rawValue);
                }
                else if (attribute is WhiteListDevicesCaptureObjectsForUniTSGatewayAttribute)
                {
                    Func<Faker, string> generatePeerLDN = faker => $"{faker.Random.String2(3, "ABCDEFGHIJKLMNOPQRSTUVWXYZ")}*" +
                                                                   $"{faker.Random.String2(12, "0123456789")}";

                    var dlmsDataValues = new List<DlmsData>();
                    for (int i = 0; i < 20; i++)
                    {
                        DlmsStruct dlmsEnrollingDataValue = new DlmsStruct(new DlmsData[] {
                            new DlmsOctetString(Encoding.ASCII.GetBytes(generatePeerLDN(faker))),
                            new DlmsUnsigned(0),
                            new DlmsLongUnsigned(0),
                            new DlmsUnsigned(0),
                            new DlmsDoubleLongUnsigned(faker.Random.UInt(1600000000, 1650000000)),
                        });
                        dlmsDataValues.Add(dlmsEnrollingDataValue);
                    }

                    object rawValue = dlmsDataValues.ToArray();
                    attribute.AcquireValue(rawValue);
                }
                else if (attribute is BlackListDevicesCaptureObjectsForUniTSGatewayAttribute)
                {
                    Func<Faker, string> generatePeerLDN = faker => $"{faker.Random.String2(3, "ABCDEFGHIJKLMNOPQRSTUVWXYZ")}*" +
                                                                   $"{faker.Random.String2(12, "0123456789")}";

                    var dlmsDataValues = new List<DlmsData>();
                    for (int i = 0; i < 20; i++)
                    {
                        DlmsStruct dlmsEnrollingDataValue = new DlmsStruct(new DlmsData[] {
                            new DlmsDoubleLongUnsigned(faker.Random.UInt(1600000000, 1650000000)),
                            new DlmsOctetString(Encoding.ASCII.GetBytes(generatePeerLDN(faker))),
                        });
                        dlmsDataValues.Add(dlmsEnrollingDataValue);
                    }

                    object rawValue = dlmsDataValues.ToArray();
                    attribute.AcquireValue(rawValue);
                }
                else if (attribute is PP3StatusForUniTSAttribute)
                {
                    attribute.AcquireValue(faker.PickRandom<DLMSPP3Status>());
                }
                else if (attribute is PhysicalChannelInformationPlanForUniTSAttribute)
                {
                    attribute.AcquireValue(PhysicalChannelInformationPlanFlags.Channel_1a4800Bps);
                }
                else if (attribute is Battery0RemainingUseTimeForUniTSAttribute)
                {
                    attribute.AcquireValue(faker.Random.UInt(800000, 900000));
                }
                else if (attribute is Battery1RemainingUseTimeForUniTSAttribute)
                {
                    attribute.AcquireValue(faker.Random.UInt(1, 100));
                }
                else if (attribute is Battery0RemainingUseTimeForItronRF1sVGAttribute
                    || attribute is Battery1RemainingUseTimeForItronRF1sVGAttribute)
                {
                    attribute.AcquireValue(faker.Random.UShort(101, 10000));
                }
                else if (attribute is Battery0InitialCapacityForUniTSAttribute)
                {
                    attribute.AcquireValue(faker.Random.UInt(1, 100));
                }
                else if (attribute is Battery1InitialCapacityForUniTSAttribute)
                {
                    attribute.AcquireValue(faker.Random.UInt(1, 100));
                }
                else if (attribute is BatteryChangeAuthorizationBaseAttribute)
                {
                    object[] batteryChangeAuthorization = new object[2];
                    batteryChangeAuthorization[0] = faker.Random.Int(1, 6);
                    batteryChangeAuthorization[1] = faker.Random.Int(1, 10);
                    attribute.AcquireValue(batteryChangeAuthorization);
                }
                //else if (attribute is PushSchedulerOnOpenedValveExecutionTimeForUniTS12Attribute)
                //{
                //    Func<DateTime, (byte[], byte[])> getExecutionTime = exc =>
                //    {
                //        var dateBytes = new DlmsDate(exc).ToByteArray();
                //        var timeBytes = new DlmsTime(exc).ToByteArray();
                //        return (timeBytes, dateBytes);
                //    };

                //    object[] wakeUps = new object[4];
                //    wakeUps[0] = getExecutionTime(DateTime.Now);
                //    wakeUps[1] = getExecutionTime(DateTime.Now.AddDays(1));
                //    wakeUps[2] = getExecutionTime(DateTime.Now.AddDays(2));
                //    wakeUps[3] = getExecutionTime(DateTime.Now.AddDays(3));

                //    attribute.AcquireValue(wakeUps);
                //}
                //else if (attribute is PushSchedulerOnClosedValveExecutionTimeForUniTS12Attribute)
                //{
                //    Func<DateTime, (byte[], byte[])> getExecutionTime = exc =>
                //    {
                //        var dateBytes = new DlmsDate(exc).ToByteArray();
                //        var timeBytes = new DlmsTime(exc).ToByteArray();
                //        return (timeBytes, dateBytes);
                //    };

                //    object[] wakeUps = new object[4];
                //    wakeUps[0] = getExecutionTime(DateTime.Now);
                //    wakeUps[1] = getExecutionTime(DateTime.Now.AddDays(2));
                //    wakeUps[2] = getExecutionTime(DateTime.Now.AddDays(3));
                //    wakeUps[3] = getExecutionTime(DateTime.Now.AddDays(4));

                //    attribute.AcquireValue(wakeUps);
                //}
                //else if (attribute is PushSchedulerOnBillingUsingValveOpenedSettingsExecutionTimeForUniTS12Attribute)
                //{
                //    Func<DateTime, (byte[], byte[])> getExecutionTime = exc =>
                //    {
                //        var dateBytes = new DlmsDate(exc).ToByteArray();
                //        var timeBytes = new DlmsTime(exc).ToByteArray();
                //        return (timeBytes, dateBytes);
                //    };

                //    object[] wakeUps = new object[4];
                //    wakeUps[0] = getExecutionTime(DateTime.Now);
                //    wakeUps[1] = getExecutionTime(DateTime.Now.AddDays(3));
                //    wakeUps[2] = getExecutionTime(DateTime.Now.AddDays(4));
                //    wakeUps[3] = getExecutionTime(DateTime.Now.AddDays(5));

                //    attribute.AcquireValue(wakeUps);
                //}
                //else if (attribute is PushSchedulerOnOrphanStateExecutionTimeForUniTS12Attribute)
                //{
                //    Func<DateTime, (byte[], byte[])> getExecutionTime = exc =>
                //    {
                //        var dateBytes = new DlmsDate(exc).ToByteArray();
                //        var timeBytes = new DlmsTime(exc).ToByteArray();
                //        return (timeBytes, dateBytes);
                //    };

                //    object[] wakeUps = new object[4];
                //    wakeUps[0] = getExecutionTime(DateTime.Now);
                //    wakeUps[1] = getExecutionTime(DateTime.Now.AddDays(5));
                //    wakeUps[2] = getExecutionTime(DateTime.Now.AddDays(6));
                //    wakeUps[3] = getExecutionTime(DateTime.Now.AddDays(7));

                //    attribute.AcquireValue(wakeUps);
                //}
                else if (attribute is AwakeningTimeBaseAttribute)
                {
                    DLMSPM1ExecutionTime dt;
                    byte[] dtDateBytes;
                    byte[] dtTimeBytes;
                    object[] value;

                    switch (attribute.Device.Model.Kind)
                    {
                        case DeviceModelKind.AemEus169:
                        case DeviceModelKind.AemEus2169:
                        case DeviceModelKind.AemEusGsm:
                            {
                                value = new DlmsData[4];
                                for (int i = 1; i <= 4; i++)
                                {
                                    dt = DLMSPM1ExecutionTime.CreateForEveryDay(TimeSpan.FromHours(5 * i));
                                    dtDateBytes = dt.BytesDate;
                                    dtTimeBytes = dt.BytesTime;

                                    value[i - 1] = new DlmsStruct(dtTimeBytes.ToOctetString(), dtDateBytes.ToOctetString());
                                }
                            }
                            break;

                        default:
                            dt = DLMSPM1ExecutionTime.CreateForEveryDay(TimeSpan.FromMinutes(180));
                            dtDateBytes = dt.BytesDate;
                            dtTimeBytes = dt.BytesTime;

                            value = new DlmsData[1];
                            value[0] = new DlmsStruct(dtTimeBytes.ToOctetString(), dtDateBytes.ToOctetString());
                            break;
                    }

                    attribute.AcquireValue(value);
                }
                else if (attribute is PushSetup1RandomisationStartIntervalForUniTS12Attribute)
                {
                    attribute.AcquireValue(faker.Random.UShort(1, ushort.MaxValue));
                }
                else if (attribute is PushSetup2RandomisationStartIntervalForUniTS12Attribute)
                {
                    attribute.AcquireValue(faker.Random.UShort(1, ushort.MaxValue));
                }
                else if (attribute is PushSetup3RandomisationStartIntervalForUniTS12Attribute)
                {
                    attribute.AcquireValue(faker.Random.UShort(1, ushort.MaxValue));
                }
                else if (attribute is PushSetupOnOpenedAndClosedValveRandomisationStartIntervalForUniTS12Attribute)
                {
                    attribute.AcquireValue(faker.Random.UShort(1, 800));
                }
                else if (attribute is PushSetupOnClosedValveRandomisationStartIntervalForUniTS12Attribute)
                {
                    attribute.AcquireValue(faker.Random.UShort(1, 1200));
                }
                else if (attribute is PushSetupOnBillingUsingValveOpenedSettingsRandomisationStartIntervalForUniTS12Attribute)
                {
                    attribute.AcquireValue(faker.Random.UShort(1, 3200));
                }
                else if (attribute is PushSetupOnOrphanStateRandomisationStartIntervalForUniTS12Attribute)
                {
                    attribute.AcquireValue(faker.Random.UShort(1, 5000));
                }
                else if (attribute is PM1RandomisationStartIntervalForUniTSAttribute)
                {
                    ushort randomisationStartInterval = faker.Random.UShort(1, 300);
                    attribute.AcquireValue(randomisationStartInterval);
                }
                else if (attribute is RFModuleSecondaryDeviceAddressForUniTSAttribute)
                {
                    byte[] disco = new DLMSRFDeviceAddress(faker.Random.UShort(1, 300));
                    attribute.AcquireValue(disco);
                }
                else if (attribute is PhyTransmittingERPowerForUniTSAttribute)
                {
                    attribute.AcquireValue(faker.Random.Byte(1, 10));
                }
                else if (attribute is PP4NetworkStatusUniTSAttribute)
                {
                    byte content = 0;
                    var pp4NetworkFlags = new UniTSPP4NetworkStatusModeFlags();

                    pp4NetworkFlags.SetFlag(UniTSPP4NetworkStatusMode.RfMode, true);
                    pp4NetworkFlags.SetFlag(UniTSPP4NetworkStatusMode.NetworkAttachError, true);
                    pp4NetworkFlags.SetFlag(UniTSPP4NetworkStatusMode.SacConnection, true);
                    pp4NetworkFlags.SetFlag(UniTSPP4NetworkStatusMode.Orphan, true);
                    //S02 Strategy (Orphan)...
                    pp4NetworkFlags.SetFlag(UniTSPP4NetworkStatusMode.StrategyBit4, true);
                    pp4NetworkFlags.SetFlag(UniTSPP4NetworkStatusMode.StrategyBit5, false);
                    pp4NetworkFlags.SetFlag(UniTSPP4NetworkStatusMode.LocalCommunication, true);
                    pp4NetworkFlags.SetFlag(UniTSPP4NetworkStatusMode.CommunicationTimeout, false); //For Siconia COMM test

                    content |= (byte)(pp4NetworkFlags.GetFlag(UniTSPP4NetworkStatusMode.RfMode) ? 0x1 : 0);
                    content |= (byte)(pp4NetworkFlags.GetFlag(UniTSPP4NetworkStatusMode.NetworkAttachError) ? 0x2 : 0);
                    content |= (byte)(pp4NetworkFlags.GetFlag(UniTSPP4NetworkStatusMode.SacConnection) ? 0x4 : 0);
                    content |= (byte)(pp4NetworkFlags.GetFlag(UniTSPP4NetworkStatusMode.Orphan) ? 0x8 : 0);
                    content |= (byte)(pp4NetworkFlags.GetFlag(UniTSPP4NetworkStatusMode.StrategyBit4) ? 0x10 : 0);
                    content |= (byte)(pp4NetworkFlags.GetFlag(UniTSPP4NetworkStatusMode.StrategyBit5) ? 0x20 : 0);
                    content |= (byte)(pp4NetworkFlags.GetFlag(UniTSPP4NetworkStatusMode.LocalCommunication) ? 0x40 : 0);
                    content |= (byte)(pp4NetworkFlags.GetFlag(UniTSPP4NetworkStatusMode.CommunicationTimeout) ? 0x80 : 0);

                    attribute.AcquireValue(content);
                }
                else if (attribute is PM1NetworkStatusForUniTSAttribute)
                {
                    byte content = 0;
                    var networkFlags = new UniTSPM1NetworkStatusModeFlags();
                    networkFlags.SetFlag(DLMSPM1NetworkStatusMode.RFMode, true);
                    networkFlags.SetFlag(DLMSPM1NetworkStatusMode.Orfano, true);
                    content |= (byte)(networkFlags.GetFlag(DLMSPM1NetworkStatusMode.RFMode) ? 1 << 0 : 0);
                    content |= (byte)(networkFlags.GetFlag(DLMSPM1NetworkStatusMode.TransmissioneMassimaPotenza) ? 1 << 1 : 0);
                    content |= (byte)(networkFlags.GetFlag(DLMSPM1NetworkStatusMode.TransmissioneMinimaPotenza) ? 1 << 2 : 0);
                    content |= (byte)(networkFlags.GetFlag(DLMSPM1NetworkStatusMode.Orfano) ? 1 << 3 : 0);
                    content |= (byte)(networkFlags.GetFlag(DLMSPM1NetworkStatusMode.InAffilazione) ? 1 << 4 : 0);
                    attribute.AcquireValue(content);
                }
                else if (attribute is PP3StatusForUniTSFiorentiniSSMIcon250LteAttribute)
                {
                    attribute.AcquireValue((byte)PPCommunicationStatusForUniTSFiorentiniSSMIcon250Lte.PushSuccesWithPsmOK);
                    //attribute.AcquireValue((byte)0x30); //Check Undefined result...
                }
                else if (attribute is GSMDiagnosticStatusForUniTSSamgasNBIoTGen3Attribute)
                {
                    attribute.AcquireValue((byte)DLMSSamgasGSMDiagnosticCustomStatus.TransmissionSessionCompletedAndPSMActive);
                }
                else if (attribute is PP3StatusForUniTSFiorentiniNBIoTAttribute)
                {
                    attribute.AcquireValue((byte)DLMSPP3FiorentiniNBioTStatus.TransmissionSessionCompletedAndPSMActive);
                }
                else if (attribute is TamperingAttemptsThresholdForUniTSAttribute)
                {
                    object[] tamperingAttemptsThreshold = new DlmsData[] { new DlmsDoubleLongUnsigned(faker.Random.UInt(1, 3000)) };
                    attribute.AcquireValue(tamperingAttemptsThreshold);
                }
                else if (attribute is ValveEnablePinForUniTSAttribute)
                {
                    attribute.AcquireValue(faker.Random.UShort(1, 2200));
                }
                else if (attribute is PP3CellInfoForUniTSAttribute)
                {
                    object[] cellInfoStructure = new DlmsData[4];
                    cellInfoStructure[0] = new DlmsDoubleLongUnsigned(faker.Random.UInt(1, uint.MaxValue));
                    cellInfoStructure[1] = new DlmsLongUnsigned(faker.Random.UShort(1, ushort.MaxValue));
                    cellInfoStructure[2] = new DlmsEnum(faker.Random.Byte(1, 20));
                    cellInfoStructure[3] = new DlmsEnum(faker.Random.Byte(1, 20));
                    attribute.AcquireValue(cellInfoStructure);
                }
                else if (attribute is PLMNForNBioTUniTSAttribute
                            || attribute is PLMNForMetersitDnNBIoTAttribute
                            || attribute is PLMNForNBioTUniTS13Attribute
                            || attribute is PLMNForNBioTUniTSSamgasGen2Attribute
                            || attribute is PLMNForNBioTUniTSWatertechAttribute
                        )
                {
                    object[] rawValue = new object[8];
                    if (attribute is PLMNForNBioTUniTSAttribute
                        || attribute is PLMNForNBioTUniTS13Attribute)
                    {
                        rawValue[0] = new Tsm.Dlms.Type.DlmsDoubleLongUnsigned(faker.Random.UInt(DeviceValuesConstants.PlmnAllowedMinimumRangeValue, DeviceValuesConstants.PlmnAllowedMaximumRangeValue));
                    }
                    else
                    {
                        rawValue[0] = new Tsm.Dlms.Type.DlmsDoubleLongUnsigned(faker.Random.UInt(0, uint.MaxValue));
                    }
                    rawValue[1] = new Tsm.Dlms.Type.DlmsVisibleString("");
                    rawValue[2] = new Tsm.Dlms.Type.DlmsLongUnsigned(faker.Random.UShort(1, 4000));
                    rawValue[3] = new Tsm.Dlms.Type.DlmsEnum(faker.Random.Byte(1, 255));
                    if (attribute is PLMNForMetersitDnNBIoTAttribute)
                        rawValue[4] = new Tsm.Dlms.Type.DlmsDoubleLongUnsigned(faker.Random.UShort(1, 4000));
                    else
                        rawValue[4] = new Tsm.Dlms.Type.DlmsLongUnsigned(faker.Random.UShort(1, 4000));
                    rawValue[5] = new Tsm.Dlms.Type.DlmsLongUnsigned(faker.Random.UShort(1, 4000));
                    rawValue[6] = new Tsm.Dlms.Type.DlmsEnum(faker.Random.Byte(1, 255));
                    rawValue[7] = new Tsm.Dlms.Type.DlmsEnum(faker.Random.Byte(1, 255));

                    attribute.AcquireValue(rawValue);
                }
                else if (attribute is ApnBaseAttribute || attribute is ApnUsernameForItronLLSCPAttribute)
                {
                    string value;
                    if (attribute.Device.Model.Kind == DeviceModelKind.AemEusGsm)
                        value = "ibox.tim.it";
                    else
                        value = faker.Lorem.Sentence(2, 3);

                    attribute.AcquireValue(value);
                }
                else if (attribute is ApnPasswordForItronLLSCPAttribute)
                {
                    string user = faker.Internet.UserName();
                    attribute.AcquireValue(user);
                }
                else if (attribute is AutoConnectCallingWindowBaseAttribute
                    || attribute is AutoConnectCallingWindowForUniTSAttribute)
                {
                    var dlmsWindowElement = DLMSWindowElement.CreateForEveryDay(new TimeSpan(1, 10, 10), 10);
                    var startTimeOctets = dlmsWindowElement.StartTime.GetBytes().ToOctetString();
                    var endTimeOctets = dlmsWindowElement.EndTime.GetBytes().ToOctetString();

                    object[] rawValue = new DlmsData[1];
                    rawValue[0] = new Tsm.Dlms.Type.DlmsStruct(startTimeOctets, endTimeOctets);
                    attribute.AcquireValue(rawValue);
                }
                else if (attribute is AutoConnectModeForUniTSAttribute)
                {
                    attribute.AcquireValue((byte)faker.PickRandom<DLMSAutoConnectMode>());
                }
                else if (attribute is IMSetupForUniTSAttribute)
                {
                    object[] imSetupStructure = new DlmsData[3];
                    imSetupStructure[0] = new DlmsUnsigned((byte)faker.PickRandom<DLMSIMSetupPermissionFlags>());
                    imSetupStructure[1] = new DlmsDoubleLongUnsigned(faker.Random.UInt(1, 30));
                    imSetupStructure[2] = new DlmsLongUnsigned(faker.Random.UShort(1, 30));
                    attribute.AcquireValue(imSetupStructure);
                }
                else if (attribute is CurrentTemperatureForUniTSAttribute)
                {
                    attribute.AcquireValue(faker.Random.UInt(1, 300));
                }
                else if (attribute is FirmwareImageTransferBlockSizeForUniTSAttribute)
                {
                    switch (attribute.Device.Model.Kind)
                    {
                        case DeviceModelKind.FiorentiniHmeGsm:
                            attribute.AcquireValue((uint)450);
                            break;

                        case DeviceModelKind.ItronGallusNet:
                            attribute.AcquireValue((uint)198);
                            break;

                        default:
                            attribute.AcquireValue((uint)450);
                            break;
                    }
                }
                else if (attribute is FirmwareImageTransferStatusForUniTSAttribute)
                {
                    attribute.AcquireValue((byte)faker.PickRandom<FirmwareTransferStatus>());
                }
                else if (attribute is ActiveEnergyImportForActarisSL7000Attribute)
                {
                    attribute.AcquireValue(faker.Random.UInt(1, 4000));
                }
                else if (attribute is ActiveEnergyExportForActarisSL7000Attribute)
                {
                    attribute.AcquireValue(faker.Random.UInt(1, 340));
                }
                else if (attribute is ReactiveEnergyQIForActarisSL7000Attribute
                    || attribute is ReactiveEnergyQIIForActarisSL7000Attribute
                    || attribute is ReactiveEnergyQIIIForActarisSL7000Attribute
                    || attribute is ReactiveEnergyQIVForActarisSL7000Attribute)
                {
                    attribute.AcquireValue(faker.Random.UInt(1, 100));
                }
                else if (attribute is MaxDemandActivePowerImportWithTimestampForActarisSL7000Attribute)
                {
                    var value = new DlmsData[] {
                    new DlmsStruct(
                        new DlmsDoubleLongUnsigned((uint)8400),
                        new DlmsUnsigned(0),
                        new DlmsOctetString((byte)(DateTime.Now.Year >> 8),
                                                  (byte)(DateTime.Now.Year & 0xff),
                                                  10, 10, 10, 10, 10)
                        )
                };
                    attribute.AcquireValue(value);
                }
                else if (attribute is MaxDemandActivePowerExportWithTimestampForActarisSL7000Attribute)
                {
                    var value = new DlmsData[] {
                    new DlmsStruct(
                        new DlmsDoubleLongUnsigned((uint)3200),
                        new DlmsUnsigned(0),
                        new DlmsOctetString((byte)(DateTime.Now.Year >> 8),
                                                  (byte)(DateTime.Now.Year & 0xff),
                                                  10, 10, 10, 10, 10)
                        )
                };
                    attribute.AcquireValue(value);
                }
                else if (attribute is ApparentEnergyImportForActarisSL7000Attribute)
                {
                    attribute.AcquireValue(faker.Random.UInt(1, 300));
                }
                else if (attribute is ApparentEnergyExportForActarisSL7000Attribute)
                {
                    attribute.AcquireValue(faker.Random.UInt(1, 300));
                }
                else if (attribute is ReactiveEnergyImportForActarisSL7000Attribute)
                {
                    attribute.AcquireValue(faker.Random.UInt(1, 300));
                }
                else if (attribute is ReactiveEnergyExportForActarisSL7000Attribute)
                {
                    attribute.AcquireValue(faker.Random.UInt(1, 300));
                }
                else if (attribute is ActiveEnergyImportL1ForActarisSL7000Attribute)
                {
                    attribute.AcquireValue(faker.Random.UInt(1, 300));
                }
                else if (attribute is ActiveEnergyImportL2ForActarisSL7000Attribute)
                {
                    attribute.AcquireValue(faker.Random.UInt(1, 300));
                }
                else if (attribute is ActiveEnergyImportL3ForActarisSL7000Attribute)
                {
                    attribute.AcquireValue(faker.Random.UInt(1, 300));
                }
                else if (attribute is ActiveEnergyExportL1ForActarisSL7000Attribute)
                {
                    attribute.AcquireValue(faker.Random.UInt(1, 300));
                }
                else if (attribute is ActiveEnergyExportL2ForActarisSL7000Attribute)
                {
                    attribute.AcquireValue(faker.Random.UInt(1, 300));
                }
                else if (attribute is ActiveEnergyExportL3ForActarisSL7000Attribute)
                {
                    attribute.AcquireValue(faker.Random.UInt(1, 300));
                }
                else if (attribute is VoltageCurrentDisplacementL1ForActarisSL7000Attribute)
                {
                    attribute.AcquireValue(faker.Random.Short(1, 90));
                }
                else if (attribute is VoltageCurrentDisplacementL2ForActarisSL7000Attribute)
                {
                    attribute.AcquireValue(faker.Random.Short(1, 90));
                }
                else if (attribute is VoltageCurrentDisplacementL3ForActarisSL7000Attribute)
                {
                    attribute.AcquireValue(faker.Random.Short(1, 90));
                }
                else if (attribute is VoltageDisplacementL3L1ForActarisSL7000Attribute)
                {
                    attribute.AcquireValue(faker.Random.Short(1, 190));
                }
                else if (attribute is VoltageDisplacementL3L2ForActarisSL7000Attribute)
                {
                    attribute.AcquireValue(faker.Random.Short(1, 190));
                }
                else if (attribute is VoltageDisplacementL2L1ForActarisSL7000Attribute)
                {
                    attribute.AcquireValue(faker.Random.Short(1, 190));
                }
                else if (attribute is QuarterHourlyLoadProfileCaptureObjectsForActarisSL7000Attribute)
                {
                    var fakeDeviceSearchCriteria = new Faker<DeviceSearchCriteria<DateTime>>()
                        .RuleFor(x => x.From, f => f.Date.Recent(3))
                        .RuleFor(x => x.To, f => f.Date.Soon(3));

                    var fakeDeiceReadingSample = new Faker<DeviceMeasureSample>()
                        .CustomInstantiator(f => new DeviceMeasureSample(f.PickRandom<DeviceMeasureKind>()))
                        .RuleFor(x => x.Value, f => (double?)f.Finance.Amount(0, 4000, 3).OrNull(f))
                        .RuleFor(x => x.Validity, f => f.PickRandom<DeviceMeasureValidity>())
                        .RuleFor(x => x.Tariff, f => f.PickRandom<DeviceMeasureTariff>().OrNull(f))
                        .RuleFor(x => x.Kind, f => f.PickRandom<DeviceMeasureKind>())
                        .RuleFor(x => x.UnitMeasure, f => f.PickRandom<UnitMeasure>())
                        .RuleFor(x => x.Timestamp, f => f.Date.Soon(1).OrNull(f))
                        .RuleFor(x => x.Representation, f => f.PickRandom<DeviceMeasureRepresentation>());

                    var fakeDeviceReading = new Faker<DeviceMeasure>()
                        .RuleFor(x => x.Timestamp, f => f.Date.Soon(2))
                        .RuleFor(x => x.SamplingKind, f => f.PickRandom<DeviceMeasureSamplingKind>().OrNull(f))
                        .RuleFor(x => x.DataKind, f => f.PickRandom<DeviceDataKind>())
                        .RuleFor(x => x.Data, f => fakeDeiceReadingSample.Generate(10));

                    var fakeDeviceReadingsSearchResult = new Faker<DeviceMeasuresSearchResult>()
                        .RuleFor(x => x.SearchCriteria, f => fakeDeviceSearchCriteria.Generate())
                        .RuleFor(x => x.Data, f => fakeDeviceReading.Generate(2))
                        .RuleFor(x => x.Exported, f => f.Random.Bool());

                    attribute.Device.Historical.QuarterHourlyTracesSearchResult.Acquire(fakeDeviceReadingsSearchResult.Generate());
                }
                else if (attribute is MonthlyLoadProfileCaptureObjectsForActarisSL7000Attribute)
                {
                    var fakeDeviceSearchCriteria = new Faker<DeviceSearchCriteria<DateTime>>()
                          .RuleFor(x => x.From, f => f.Date.Recent(1))
                          .RuleFor(x => x.To, f => f.Date.Soon(9));

                    var fakeDeiceReadingSample = new Faker<DeviceMeasureSample>()
                           .CustomInstantiator(f => new DeviceMeasureSample(DeviceMeasureKind.ExportedActiveEnergy))
                           .RuleFor(x => x.Value, f => (double?)f.Finance.Amount(0, 1000, 3).OrNull(f))
                           .RuleFor(x => x.Validity, f => f.PickRandom<DeviceMeasureValidity>())
                           .RuleFor(x => x.Tariff, f => f.PickRandom<DeviceMeasureTariff>().OrNull(f))
                           .RuleFor(x => x.Kind, f => f.PickRandom<DeviceMeasureKind>())
                           .RuleFor(x => x.UnitMeasure, f => f.PickRandom<UnitMeasure>())
                           .RuleFor(x => x.Timestamp, f => f.Date.Soon(1).OrNull(f))
                           .RuleFor(x => x.Representation, f => f.PickRandom<DeviceMeasureRepresentation>());

                    var fakeDeviceReading = new Faker<DeviceMeasure>()
                        .RuleFor(x => x.Timestamp, f => f.Date.Soon(2))
                        .RuleFor(x => x.SamplingKind, f => f.PickRandom<DeviceMeasureSamplingKind>().OrNull(f))
                        .RuleFor(x => x.DataKind, f => f.PickRandom<DeviceDataKind>())
                        .RuleFor(x => x.Data, f => fakeDeiceReadingSample.Generate(6));

                    var fakeDeviceReadingsSearchResult = new Faker<DeviceMeasuresSearchResult>()
                        .RuleFor(x => x.SearchCriteria, f => fakeDeviceSearchCriteria.Generate())
                        .RuleFor(x => x.Data, f => fakeDeviceReading.Generate(1))
                        .RuleFor(x => x.Exported, f => f.Random.Bool());

                    attribute.Device.Historical.BillingPeriodTotalizersSearchResult.Acquire(fakeDeviceReadingsSearchResult.Generate());

                }
                else if (attribute is NonMetrologicalEventsCaptureObjectsForActarisSL7000Attribute)
                {
                    //LogbookEventsSearchResult
                    var fakeDeviceSearchCriteria = new Faker<DeviceSearchCriteria<ushort>>()
                        .RuleFor(x => x.From, f => Convert.ToUInt16(f.Random.UInt(1, 10)))
                        .RuleFor(x => x.To, f => Convert.ToUInt16(f.Random.UInt(11, 20)));

                    var fakeDeviceEvent = new Faker<DeviceEvent>()
                        .RuleFor(x => x.Timestamp, f => f.Date.Soon(2))
                        .RuleFor(x => x.Info.RawCode, f => f.Random.Replace("###????"))
                        .RuleFor(x => x.Info.Timing, f => f.PickRandom<MdmDeviceEventTiming>())
                        .RuleFor(x => x.Info.Queue, f => f.PickRandom<MdmDeviceEventQueue>())
                        .RuleFor(x => x.Info.RawDescription, f => f.Lorem.Sentence(3));

                    //TMBL [CR_EMANUELE]  fix ushort
                    var fakeDeviceEventsSearchResult = new Faker<DeviceEventsSearchResult>()
                        //.RuleFor(x => x.SearchCriteria, f => fakeDeviceSearchCriteria.Generate())
                        .RuleFor(x => x.Data, f => fakeDeviceEvent.Generate(3))
                        .RuleFor(x => x.Exported, f => f.Random.Bool());

                    attribute.Device.Historical.NonMetrologicalEventsSearchResult.Acquire(fakeDeviceEventsSearchResult.Generate());
                }
                else if (attribute is AlarmMaskObjectConfigurationForUniTSFiorentiniSSMIcon250LteAttribute
                         || attribute is AlarmMaskObjectConfigurationForUniTSFiorentiniSSMIcon250LteGen3Attribute)
                {
                    var value = (uint)faker.PickRandom<AlarmMaskKind>();
                    attribute.AcquireValue(value);
                }
                else if (attribute is GasPressureThresholdsForUniTSFiorentiniSSMIcon250LteAttribute)
                {
                    object value = new DlmsData[] {
                        new DlmsDoubleLong(faker.Random.Int(0, int.MaxValue)),
                        new DlmsDoubleLong(faker.Random.Int(0, int.MaxValue)),
                        new DlmsDoubleLong(faker.Random.Int(0, int.MaxValue)),
                        new DlmsDoubleLong(faker.Random.Int(0, int.MaxValue))
                    };
                    attribute.AcquireValue(value);
                }
                else if (attribute is ProverPulsesNumberForFiorentiniSSMIcon250LteAttribute)
                {
                    attribute.AcquireValue(faker.Random.UShort(1, 50));
                }
                else if (attribute is ProverPulseDurationForFiorentiniSSMIcon250LteAttribute)
                {
                    attribute.AcquireValue(faker.Random.UShort(1, ushort.MaxValue));
                }
                else if (attribute is FlowratePressureThresholdsForUniTSFiorentiniSSMIcon250LteAttribute)
                {
                    var value = new DlmsData[] {
                        new DlmsLongUnsigned(faker.Random.UShort(3000, 8000)),
                        new DlmsLongUnsigned(faker.Random.UShort(20000, 60000))
                    };
                    attribute.AcquireValue(value);
                }
                else if (attribute is MonitoringCommunicationDataForUniTS12Attribute)
                {
                    var value = new DlmsData[] {
                        new DlmsDoubleLongUnsigned(faker.Random.UInt(10, 100)),
                        new DlmsDoubleLongUnsigned(faker.Random.UInt(100, 3000)),
                        new DlmsDoubleLongUnsigned(faker.Random.UInt(1, 10)),
                        new DlmsDoubleLongUnsigned(faker.Random.UInt(1, 20)),
                        new DlmsDoubleLongUnsigned(faker.Random.UInt(10, 100)),
                        new DlmsDoubleLongUnsigned(faker.Random.UInt(0, 40)),
                        new DlmsDoubleLongUnsigned(faker.Random.UInt(0, 20)),
                        new DlmsDoubleLongUnsigned(faker.Random.UInt(0, 20)),
                        new DlmsDoubleLongUnsigned(faker.Random.UInt(0, 20)),
                    };
                    attribute.AcquireValue(value);
                }
                else if (attribute is ReadingRemoteCommunicationActivationDateForUniTSFiorentiniSSMIcon250LteAttribute)
                {
                    uint seconds = faker.Random.UInt(1650000000, 1700000000);
                    attribute.AcquireValue(seconds);
                }
                else if (attribute is ValveClosureCauseForUniTSFiorentiniSSMIcon250LteAttribute)
                {
                    var rawValue = faker.PickRandom<DLMSValveClosureCauseFiorentiniSSMIcon250LTECodes>();
                    attribute.AcquireValue(rawValue);
                }
                else if (attribute is PDRForItronLLSCPAttribute)
                {
                    //[TMB-EMA]??
                    //var rawValue = faker.PickRandom<DLMSValveClosureCauseFiorentiniSSMIcon250LTECodes>();
                    //attribute.AcquireValue(rawValue);
                }
                else if (attribute is GasPressureForUniTSFiorentiniSSMIcon250LteAttribute)
                {
                    attribute.AcquireValue(1);
                }
                else if (attribute is NBIoTModeEnabledForUniTSFiorentiniSSMIcon250LteAttribute)
                {
                    attribute.AcquireValue((byte)1);
                }
                else if (attribute is ReadingCommunicationModulePairingForUniTSFiorentiniSSMIcon250LteAttribute)
                {
                    attribute.AcquireValue((ushort)1);
                }
                else if (attribute is AlarmLogbookProfileEntriesForUniTSFiorentiniSSMIcon250LteAttribute)
                {
                    attribute.AcquireValue(0);
                }
                else if (attribute is SacIPForItronLLSCPAttribute)
                {
                    attribute.AcquireValue((uint)128);
                }
                else if (attribute is SacPortForItronLLSCPAttribute)
                {
                    attribute.AcquireValue((ushort)4000);
                }
                else
                {
                    attribute.AcquireValue(Encoding.ASCII.GetBytes(new Lorem().Sentence(2)));
                    Logger.WriteDebug($"Fail on reading attribute: {attribute} - value: {attribute.Value.ValueToString()}");
                    Debug.WriteLine($"Fail on reading attribute: {attribute} - value: {attribute.Value.ValueToString()}");
                }
            }
            catch (OperationCanceledException ex)
            {
                Logger.WriteTrace(b => b.Add($"Read Task Canceled").AddTag(TMLogTag.DeviceCommFlow));
                return new TrnTaskOutcome<List<DLMSFieldBase>>(ex);
            }
            catch (Exception ex)
            {
                Logger.WriteError(b => b.Add($"Fail on reading: {attribute} - value: {attribute.Value.ValueToString()}")
                                        .AddTag(TMLogTag.DeviceCommFlow));
                attribute.AcquireValue(ex);
            }

            return new TrnTaskOutcome<List<DLMSFieldBase>>();
        }
    }
}
#endif
