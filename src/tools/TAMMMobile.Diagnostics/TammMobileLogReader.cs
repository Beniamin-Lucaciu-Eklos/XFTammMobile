using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using System.Threading.Tasks;
using TammMobile;
using TammMobile.Core;
using TammMobile.Core.App;
using TammMobile.Core.Data;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Diagnostics;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.TammMobile.Devices;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.TammMobile.WorkOrders;

namespace TAMMMobile.Diagnostics
{
    public static class TammMobileLogReader
    {
        public static async Task<List<AppToAppIncomingData>> FilterOnlyAppToAppIncomingDatasAsync(string logFilePath)
        {
            var rows = await System.IO.File.ReadAllLinesAsync(logFilePath);
            var appToAppIncomingDatas = FilterOnlyAppToAppIncomingDatas(rows);
            return appToAppIncomingDatas;
        }

        private static List<AppToAppIncomingData> FilterOnlyAppToAppIncomingDatas(string[] rows)
        {
            var appToAppIncomingDatas = new List<AppToAppIncomingData>();

            foreach (var row in rows)
            {
                var content = GetRowContent(row);

                switch (content?.Entry?.Cat)
                {
                    case TMLogTag.ApplicationStart:

                        //currentStory = new Story { TimeStamp = content.Timestamp.Value };
                        //stories.Add(currentStory);

                        break;

                    case TMLogTag.ThirdParty:
                        if (content.Entry.Det == TMLogDetail.Request)
                        {
                            string payLoadRequestJson = content.Entry.Pld?.ToString();
                            if (!payLoadRequestJson.IsNullOrWhiteSpace())
                            {
                               //var currentStory = new Story { TimeStamp = content.Timestamp ?? DateTime.MinValue };
                               // stories.Add(currentStory);

                                AppToAppIncomingData incomingData = ExtractIncomingApp(payLoadRequestJson);
                                appToAppIncomingDatas.Add(incomingData);
                                //currentStory.Incoming = incomingData;
                            }
                        }
                        else if (content.Entry.Det == TMLogDetail.Response)
                        {
                            string jsonResponse = content.Entry.Pld?.ToString();
                            if (!jsonResponse.IsNullOrWhiteSpace())
                            {

                            }
                        }
                        break;

                    //case  RowKind.AppToAppIncomingWorkOrderStart:
                    //    nextRowExpectedKind = RowKind.AppToAppIncomingWorkOrder;
                    //    currentEpisode = new Episode { Origin = WorkForceActivityOrigin.AppToApp, Timestamp = content.Timestamp.Value };
                    //    break;

                    //case RowKind.AppToAppIncomingWorkOrder:
                    //    if (nextRowExpectedKind == RowKind.AppToAppIncomingWorkOrder && currentEpisode != null)
                    //    {
                    //        //currentEpisode.WorkOrder = (TammMobileWorkOrderV1)content.Content;
                    //        //if (currentStory == null)
                    //        //    currentStory = new Story();
                    //        //currentStory.Add(currentEpisode);
                    //        //currentEpisode = null;
                    //    }
                    //    else
                    //    {
                    //        if (currentStory != null)
                    //            stories.Add(currentStory);
                    //        currentStory = null;
                    //    }
                    //    break;

                    //case RowKind.InvokeSMPRStart:
                    //    nextRowExpectedKind = RowKind.InvokeSMPR;
                    //    break;

                    //case RowKind.InvokeSMPR:
                    //    nextRowExpectedKind = null;
                    //    break;

                    default:
                        break;
                }
            }

            return appToAppIncomingDatas;
        }

        private static AppToAppIncomingData ExtractIncomingApp(string jsonString)
        {
            var incoming = new AppToAppIncomingData(WorkForceActivityOrigin.AppToApp);

            bool guardClause = jsonString.IsNullOrWhiteSpace();
            if (guardClause)
                return incoming;

            JObject anonymousObject = JObject.Parse(jsonString);
            guardClause |= anonymousObject == null;
            if (guardClause)
                return incoming;

            //extract data using JSONPath. ErrorWhenNoMatch false parameter , not throw when there is found the element.

            //Bundle bundleWorkOrder = bundle.GetBundle("EXECUTION_SETTINGS");
            incoming.SkipActivityOutcomeConfirmationFromUser = ((bool?)anonymousObject.SelectToken("$['EXECUTION_SETTINGS']['SKIP_ACTIVITY_OUTCOME_CONFIRMATION_FROM_USER']", false) ?? false);
            incoming.EnableDeviceSecurityKeysDownload = ((bool?)anonymousObject.SelectToken("$['EXECUTION_SETTINGS']['ENABLE_DEVICE_SECURITY_KEYS_DOWNLOAD']") ?? false);

            //Bundle bundleWorkOrder = bundle.GetBundle("SECURITY");
            incoming.WFMCode = (string)anonymousObject.SelectToken("$['SECURITY']['WFM_CODE']", false);
            incoming.UserName = (string)anonymousObject.SelectToken("$['SECURITY']['USERNAME']", false);
            incoming.Password = (string)anonymousObject.SelectToken("$['SECURITY']['PASSWORD']", false);
            incoming.ExternalCompanyId = (string)anonymousObject.SelectToken("$['SECURITY']['EXTERNAL_COMPANY_CODE']", false);

            //Bundle bundleWorkOrder = bundle.GetBundle("WORK_ORDER");
            var workOrder = anonymousObject.SelectToken("$['WORK_ORDER']", false);
            if (workOrder != null)
            {
                try
                {

                    JArray arrayRawContent = JArray.Parse(anonymousObject.SelectToken("$['WORK_ORDER']['RAW_CONTENT']", false)?.ToString());
                    incoming.RawContent = new byte[arrayRawContent.Count];
                    for (int i = 0; i < arrayRawContent.Count; i++)
                    {
                        incoming.RawContent[i] = (byte)arrayRawContent[i];
                    }
                }
                catch (Exception)
                {                 
                }

                incoming.ActivityCode = workOrder.Value<string>("ACTIVITY_CODE");
                incoming.ExternalId = workOrder.Value<string>("EXTERNAL_ID");
                if (incoming.RawContent != null)
                {
                    string jsonWorkOrder = Encoding.UTF8.GetString(incoming.RawContent);
                    incoming.WorkOrder = jsonWorkOrder.TryDeserializeJson<TammMobileWorkOrderV1>(TrnJsonSettings.Default, TrnLogger.Instance);
                }
            }
            else
            {
                bool isOnlyWorkOrderJson = anonymousObject.ContainsKey(nameof(TammMobileWorkOrderV1.ActivityCodes).ToCamelCase())
                      || anonymousObject.ContainsKey(nameof(TammMobileWorkOrderV1.Device).ToCamelCase())
                      || anonymousObject.ContainsKey(nameof(TammMobileWorkOrderV1.AdditionalDevice).ToCamelCase())
                      || anonymousObject.ContainsKey(nameof(TammMobileWorkOrderV1.ExecutionData).ToCamelCase())
                      || anonymousObject.ContainsKey(nameof(TammMobileWorkOrderV1.AdditionalExecutionData).ToCamelCase());

                if (isOnlyWorkOrderJson)
                {                   
                    string jsonWorkOrder = anonymousObject.ToString();
                    incoming.WorkOrder = jsonWorkOrder.TryDeserializeJson<TammMobileWorkOrderV1>(TrnJsonSettings.Default, TrnLogger.Instance);
                    incoming.RawContent = Encoding.UTF8.GetBytes(jsonWorkOrder);
                }
            }

            //Bundle bundleDevice = bundle.GetBundle("DEVICE");
            incoming.SerialNumber = (string)anonymousObject.SelectToken("$['DEVICE']['SERIAL_NUMBER']", false);
            incoming.HesProtocolCode = (string)anonymousObject.SelectToken("$['DEVICE']['HES_PROTOCOL_CODE']", false);

            //Bundle bundleRemovedDevice = bundle.GetBundle("REMOVED_DEVICE");
            incoming.RemovedDeviceInfo.SerialNumber = (string)anonymousObject.SelectToken("$['REMOVED_DEVICE']['SERIAL_NUMBER']", false);
            //    Bundle bundleRemovalReadings = bundleRemovedDevice.GetBundle("REMOVAL_READINGS");

            var jCurrentReadings = anonymousObject.SelectToken("$['REMOVAL_READINGS']");
            if (jCurrentReadings != null)
            {
                FillReadings(jCurrentReadings, incoming.RemovedDeviceInfo.CurrentReadings);
            }

            //    if (bundleRemovalReadings != null)
            //        incoming.RemovedDeviceInfo.CurrentReadings = ExtractDeviceCurrentReadings(bundleRemovalReadings);

            //    Bundle bundleLastBillingReadings = bundleRemovedDevice.GetBundle("LAST_BILLING_READINGS");
            var jLastBillingReadings = anonymousObject.SelectToken("$['LAST_BILLING_READINGS']");
            if (jLastBillingReadings != null)
            {
                FillReadings(jLastBillingReadings, incoming.RemovedDeviceInfo.LastBillingReadings);
            }
            //    if (bundleLastBillingReadings != null)
            //        incoming.RemovedDeviceInfo.LastBillingReadings = ExtractDeviceBillingReadings(bundleLastBillingReadings);
            //}

            //Bundle bundleProgrammingParameters = bundle.GetBundle("PROGRAMMING_PARAMETERS");

            incoming.AllowancePower = (uint?)anonymousObject.SelectToken("$['PROGRAMMING_PARAMETERS']['ALLOWANCE_POWER']", false);
            incoming.EngagedPowerT1 = (uint?)anonymousObject.SelectToken("$['PROGRAMMING_PARAMETERS']['ENGAGED_POWER_T1']", false);
            incoming.EngagedPowerT2 = (uint?)anonymousObject.SelectToken("$['PROGRAMMING_PARAMETERS']['ENGAGED_POWER_T2']", false);
            incoming.EngagedPowerT3 = (uint?)anonymousObject.SelectToken("$['PROGRAMMING_PARAMETERS']['ENGAGED_POWER_T3']", false);
            incoming.EngagedPowerT4 = (uint?)anonymousObject.SelectToken("$['PROGRAMMING_PARAMETERS']['ENGAGED_POWER_T4']", false);
            incoming.EngagedPowerT5 = (uint?)anonymousObject.SelectToken("$['PROGRAMMING_PARAMETERS']['ENGAGED_POWER_T5']", false);

            incoming.AvailablePowerT1 = (uint?)anonymousObject.SelectToken("$['PROGRAMMING_PARAMETERS']['AVAILABLE_POWER_T1']", false);
            incoming.AvailablePowerT2 = (uint?)anonymousObject.SelectToken("$['PROGRAMMING_PARAMETERS']['AVAILABLE_POWER_T2']", false);
            incoming.AvailablePowerT3 = (uint?)anonymousObject.SelectToken("$['PROGRAMMING_PARAMETERS']['AVAILABLE_POWER_T3']", false);
            incoming.AvailablePowerT4 = (uint?)anonymousObject.SelectToken("$['PROGRAMMING_PARAMETERS']['AVAILABLE_POWER_T4']", false);
            incoming.AvailablePowerT5 = (uint?)anonymousObject.SelectToken("$['PROGRAMMING_PARAMETERS']['AVAILABLE_POWER_T5']", false);
            incoming.AvailablePowerT6 = (uint?)anonymousObject.SelectToken("$['PROGRAMMING_PARAMETERS']['AVAILABLE_POWER_T6']", false);

            incoming.SupplyPointCode = (string)anonymousObject.SelectToken("$['PROGRAMMING_PARAMETERS']['SUPPLY_POINT_CODE']", false);

            return incoming;
        }

        private static void FillReadings(JToken jDeviceReadingsBundle, TammMobileDeviceReadingsV1 reading)
        {
            reading.Timestamp = ((string)jDeviceReadingsBundle.SelectToken("$['TIMESTAMP']", false)).TryUnPackDateTimeyyyyMMddHHmmss();

            reading.ActiveEnergyT1 = (double?)jDeviceReadingsBundle.SelectToken("$['ACTIVE_ENERGY_T1");
            reading.ReactiveEnergyT1 = (double?)jDeviceReadingsBundle.SelectToken("$['REACTIVE_ENERGY_T1']", false);
            reading.ActivePeakPowerT1 = (double?)jDeviceReadingsBundle.SelectToken("$['ACTIVE_PEAK_POWER_T1']", false);
            reading.ActivePeakPowerT1Timestamp = ((string)jDeviceReadingsBundle.SelectToken("$['ACTIVE_PEAK_POWER_T1_TIMESTAMP']", false)).TryUnPackDateTimeyyyyMMddHHmmss();
            reading.ActiveEnergyT2 = (double?)jDeviceReadingsBundle.SelectToken("$['ACTIVE_ENERGY_T2']", false);
            reading.ReactiveEnergyT2 = (double?)jDeviceReadingsBundle.SelectToken("$['REACTIVE_ENERGY_T2']", false);
            reading.ActivePeakPowerT2 = (double?)jDeviceReadingsBundle.SelectToken("$['ACTIVE_PEAK_POWER_T2']", false);
            reading.ActivePeakPowerT2Timestamp = ((string)jDeviceReadingsBundle.SelectToken("ACTIVE_PEAK_POWER_T2_TIMESTAMP']", false)).TryUnPackDateTimeyyyyMMddHHmmss();
            reading.ActiveEnergyT3 = (double?)jDeviceReadingsBundle.SelectToken("$['ACTIVE_ENERGY_T3']", false);
            reading.ReactiveEnergyT3 = (double?)jDeviceReadingsBundle.SelectToken("$['REACTIVE_ENERGY_T3']", false);
            reading.ActivePeakPowerT3 = (double?)jDeviceReadingsBundle.SelectToken("$['ACTIVE_PEAK_POWER_T3']", false);
            reading.ActivePeakPowerT3Timestamp = ((string)jDeviceReadingsBundle.SelectToken("ACTIVE_PEAK_POWER_T3_TIMESTAMP']", false)).TryUnPackDateTimeyyyyMMddHHmmss();
            reading.ActiveEnergyT4 = (double?)jDeviceReadingsBundle.SelectToken("$['ACTIVE_ENERGY_T4']", false);
            reading.ReactiveEnergyT4 = (double?)jDeviceReadingsBundle.SelectToken("$['REACTIVE_ENERGY_T4']", false);
            reading.ActivePeakPowerT4 = (double?)jDeviceReadingsBundle.SelectToken("$['ACTIVE_PEAK_POWER_T4']", false);
            reading.ActivePeakPowerT4Timestamp = ((string)jDeviceReadingsBundle.SelectToken("ACTIVE_PEAK_POWER_T4_TIMESTAMP']", false)).TryUnPackDateTimeyyyyMMddHHmmss();
            reading.ActiveEnergyT5 = (double?)jDeviceReadingsBundle.SelectToken("$['ACTIVE_ENERGY_T5']", false);
            reading.ReactiveEnergyT5 = (double?)jDeviceReadingsBundle.SelectToken("$['REACTIVE_ENERGY_T5']", false);
            reading.ActivePeakPowerT5 = (double?)jDeviceReadingsBundle.SelectToken("$['ACTIVE_PEAK_POWER_T5']", false);
            reading.ActivePeakPowerT5Timestamp = ((string)jDeviceReadingsBundle.SelectToken("ACTIVE_PEAK_POWER_T5_TIMESTAMP']", false)).TryUnPackDateTimeyyyyMMddHHmmss();
            reading.ActiveEnergyT6 = (double?)jDeviceReadingsBundle.SelectToken("$['ACTIVE_ENERGY_T6']", false);
            reading.ReactiveEnergyT6 = (double?)jDeviceReadingsBundle.SelectToken("$['REACTIVE_ENERGY_T6']", false);
            reading.ActivePeakPowerT6 = (double?)jDeviceReadingsBundle.SelectToken("$['ACTIVE_PEAK_POWER_T6']", false);
            reading.ActivePeakPowerT6Timestamp = ((string)jDeviceReadingsBundle.SelectToken("ACTIVE_PEAK_POWER_T6_TIMESTAMP']", false)).TryUnPackDateTimeyyyyMMddHHmmss();
            reading.ActiveEnergyOutputT1 = (double?)jDeviceReadingsBundle.SelectToken("$['ACTIVE_ENERGY_OUTPUT_T1']", false);
            reading.ReactiveEnergyOutputT1 = (double?)jDeviceReadingsBundle.SelectToken("$['REACTIVE_ENERGY_OUTPUT_T1']", false);
            reading.ActivePeakPowerOutputT1 = (double?)jDeviceReadingsBundle.SelectToken("$['ACTIVE_PEAK_POWER_OUTPUT_T1']", false);
            reading.ActivePeakPowerOutputT1Timestamp = ((string)jDeviceReadingsBundle.SelectToken("ACTIVE_PEAK_POWER_OUTPUT_T1_TIMESTAMP']", false)).TryUnPackDateTimeyyyyMMddHHmmss();
            reading.ActiveEnergyOutputT2 = (double?)jDeviceReadingsBundle.SelectToken("$['ACTIVE_ENERGY_OUTPUT_T2']", false);
            reading.ReactiveEnergyOutputT2 = (double?)jDeviceReadingsBundle.SelectToken("$['REACTIVE_ENERGY_OUTPUT_T2']", false);
            reading.ActivePeakPowerOutputT2 = (double?)jDeviceReadingsBundle.SelectToken("$['ACTIVE_PEAK_POWER_OUTPUT_T2']", false);
            reading.ActivePeakPowerOutputT2Timestamp = ((string)jDeviceReadingsBundle.SelectToken("ACTIVE_PEAK_POWER_OUTPUT_T2_TIMESTAMP']", false)).TryUnPackDateTimeyyyyMMddHHmmss();
            reading.ActiveEnergyOutputT3 = (double?)jDeviceReadingsBundle.SelectToken("$['ACTIVE_ENERGY_OUTPUT_T3']", false);
            reading.ReactiveEnergyOutputT3 = (double?)jDeviceReadingsBundle.SelectToken("$['REACTIVE_ENERGY_OUTPUT_T3']", false);
            reading.ActivePeakPowerOutputT3 = (double?)jDeviceReadingsBundle.SelectToken("$['ACTIVE_PEAK_POWER_OUTPUT_T3']", false);
            reading.ActivePeakPowerOutputT3Timestamp = ((string)jDeviceReadingsBundle.SelectToken("ACTIVE_PEAK_POWER_OUTPUT_T3_TIMESTAMP']", false)).TryUnPackDateTimeyyyyMMddHHmmss();
            reading.ActiveEnergyOutputT4 = (double?)jDeviceReadingsBundle.SelectToken("$['ACTIVE_ENERGY_OUTPUT_T4']", false);
            reading.ReactiveEnergyOutputT4 = (double?)jDeviceReadingsBundle.SelectToken("$['REACTIVE_ENERGY_OUTPUT_T4']", false);
            reading.ActivePeakPowerOutputT4 = (double?)jDeviceReadingsBundle.SelectToken("$['ACTIVE_PEAK_POWER_OUTPUT_T4']", false);
            reading.ActivePeakPowerOutputT4Timestamp = ((string)jDeviceReadingsBundle.SelectToken("ACTIVE_PEAK_POWER_OUTPUT_T4_TIMESTAMP']", false)).TryUnPackDateTimeyyyyMMddHHmmss();
            reading.ActiveEnergyOutputT5 = (double?)jDeviceReadingsBundle.SelectToken("$['ACTIVE_ENERGY_OUTPUT_T5']", false);
            reading.ReactiveEnergyOutputT5 = (double?)jDeviceReadingsBundle.SelectToken("$['REACTIVE_ENERGY_OUTPUT_T5']", false);
            reading.ActivePeakPowerOutputT5 = (double?)jDeviceReadingsBundle.SelectToken("$['ACTIVE_PEAK_POWER_OUTPUT_T5']", false);
            reading.ActivePeakPowerOutputT5Timestamp = ((string)jDeviceReadingsBundle.SelectToken("ACTIVE_PEAK_POWER_OUTPUT_T5_TIMESTAMP']", false)).TryUnPackDateTimeyyyyMMddHHmmss();
            reading.ActiveEnergyOutputT6 = (double?)jDeviceReadingsBundle.SelectToken("$['ACTIVE_ENERGY_OUTPUT_T6']", false);
            reading.ReactiveEnergyOutputT6 = (double?)jDeviceReadingsBundle.SelectToken("$['REACTIVE_ENERGY_OUTPUT_T6']", false);
            reading.ActivePeakPowerOutputT6 = (double?)jDeviceReadingsBundle.SelectToken("$['ACTIVE_PEAK_POWER_OUTPUT_T6']", false);
            reading.ActivePeakPowerOutputT6Timestamp = ((string)jDeviceReadingsBundle.SelectToken("ACTIVE_PEAK_POWER_OUTPUT_T6_TIMESTAMP']", false)).TryUnPackDateTimeyyyyMMddHHmmss();
            reading.ActiveEnergy = (double?)jDeviceReadingsBundle.SelectToken("$['ACTIVE_ENERGY']", false);
            reading.ReactiveEnergy = (double?)jDeviceReadingsBundle.SelectToken("$['REACTIVE_ENERGY']", false);
            reading.ActivePeakPower = (double?)jDeviceReadingsBundle.SelectToken("$['ACTIVE_PEAK_POWER']", false);
            reading.ActivePeakPowerTimestamp = ((string)jDeviceReadingsBundle.SelectToken("ACTIVE_PEAK_POWER_TIMESTAMP']", false)).TryUnPackDateTimeyyyyMMddHHmmss();
            reading.ActiveEnergyOutput = (double?)jDeviceReadingsBundle.SelectToken("$['ACTIVE_ENERGY_OUTPUT']", false);
            reading.ReactiveEnergyOutput = (double?)jDeviceReadingsBundle.SelectToken("$['REACTIVE_ENERGY_OUTPUT']", false);
            reading.ActivePeakPowerOutput = (double?)jDeviceReadingsBundle.SelectToken("$['ACTIVE_PEAK_POWER_OUTPUT']", false);
            reading.ActivePeakPowerOutputTimestamp = ((string)jDeviceReadingsBundle.SelectToken("ACTIVE_PEAK_POWER_OUTPUT_TIMESTAMP']", false)).TryUnPackDateTimeyyyyMMddHHmmss();
            reading.ConvertedVolumesT1 = (double?)jDeviceReadingsBundle.SelectToken("$['CONVERTED_VOLUMES_T1']", false);
            reading.MeasuredVolumes = (double?)jDeviceReadingsBundle.SelectToken("$['MEASURED_VOLUMES']", false);
            reading.ConvertedVolumes = (double?)jDeviceReadingsBundle.SelectToken("$['CONVERTED_VOLUMES']", false);
        }

        private static LogRowContent GetRowContent(string row)
        {
            if (row != null)
            {
                var timestamp = GetRowTimestamp(row);

                if (timestamp != null)
                {
                    var content = new LogRowContent { Timestamp = timestamp };

                    var indexOfEntry = row.IndexOf("{\"trnLogEntry\"");

                    var payload = row.SubstringSafe(indexOfEntry, row.Length);

                    if (!payload.IsNullOrWhiteSpace() && indexOfEntry > 0)
                    {
                        var containerObject = new { TrnLogEntry = new TMLogEntry() };
                        var container = payload.TryDeserializeJsonAnonymousType(containerObject, TrnJsonSettings.Default);

                        var tMLogEntry = container?.TrnLogEntry ?? new TMLogEntry { Cat = TMLogTag.None, Pld = payload };
                        content.Entry = tMLogEntry;
                    }
                    else
                    {
                        var tMLogEntry = new TMLogEntry { Cat = TMLogTag.None, Pld = payload };
                        content.Entry = tMLogEntry;
                    }

                    return content;
                }
            }

            return null;
        }

        private static DateTime? GetRowTimestamp(string row)
        {
            //2020 - 12 - 23 17:53:34.4953
            string dateText = row.SubstringSafe(0, 24);
            if (DateTime.TryParseExact(dateText, "yyyy-MM-dd HH:mm:ss.ffff", CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime rowDateTime))
            {
                return rowDateTime;
            }
            else
                return null;
        }

        public class LogRowContent
        {
            public DateTime? Timestamp { get; set; }
            public TMLogEntry Entry { get; set; }

            public override string ToString()
            {
                return new TrnStringBuilder(this);
            }
        }

        public class Episode
        {
            public WorkForceActivityOrigin Origin { get; set; }
            public DateTime Timestamp { get; set; }
            public TammMobileWorkOrderV1 WorkOrder { get; set; }

            public override string ToString()
            {
                return new TrnStringBuilder(Origin).Add(Timestamp).Add(WorkOrder);
            }
        }

        public class Story
        {
            public DateTime TimeStamp { get; set; }
            public bool Closed { get; set; }

            public AppToAppIncomingData Incoming { get; set; }

        }

        //public class SMPRRequest
        //{
        //    public SMPRRequest()
        //    {
        //        MEASUREMENT_POINT_REQ = new MEASUREMENTPOINTREQ();
        //        TARIFF = new TARIFF();
        //        TRADER = new TRADER();
        //        SUBSTITUTION = new SUBSTITUTION();
        //        SUPPLY_REQ = new SUPPLYREQ();
        //        EXTRA = new EXTRA();
        //    }

        //    public MEASUREMENTPOINTREQ MEASUREMENT_POINT_REQ { get; set; }
        //    public TARIFF TARIFF { get; set; }
        //    public TRADER TRADER { get; set; }
        //    public SUBSTITUTION SUBSTITUTION { get; set; }
        //    public SUPPLYREQ SUPPLY_REQ { get; set; }
        //    public EXTRA EXTRA { get; set; }
        //    public string JWT_TOKEN { get; set; }
        //    public string COMMAND { get; set; }
        //    public string SEND_DATA_TO { get; set; }

        //    public Func<Terranova.CrossPlatform.Core.Abstractions.Collections.ITrnBundle> BuildSMPRBundle { get; }
        //}

        //public class MEASUREMENTPOINTREQ
        //{
        //    public string SUPPLY_POINT_ID { get; set; }
        //    public double POWER_AVAILABLE_1 { get; set; }
        //    public double POWER_AVAILABLE_2 { get; set; }
        //    public double POWER_AVAILABLE_3 { get; set; }
        //    public double POWER_AVAILABLE_4 { get; set; }
        //    public double POWER_AVAILABLE_5 { get; set; }
        //    public double POWER_AVAILABLE_6 { get; set; }
        //    public string CUST_ID_INFORCE { get; set; }
        //    public double POWER_CONTRACTUAL_1 { get; set; }
        //    public double POWER_CONTRACTUAL_2 { get; set; }
        //    public double POWER_CONTRACTUAL_3 { get; set; }
        //    public double POWER_CONTRACTUAL_4 { get; set; }
        //    public double POWER_CONTRACTUAL_5 { get; set; }
        //    public double POWER_CONTRACTUAL_6 { get; set; }
        //}

        //public class TARIFF
        //{
        //    public string TARIFF_CODE { get; set; }
        //    public Terranova.EIP.Plugin.MDM.Abstractions.V1.TammMobile.Devices.TammMobileDeviceElectricSupplyKind? SUPPLY_DIR { get; set; }
        //}

        //public class TRADER
        //{
        //    public string MESSAGE_1 { get; set; }
        //    public string MESSAGE_2 { get; set; }
        //    public string MESSAGE_3 { get; set; }
        //    public string MESSAGE_4 { get; set; }
        //    public string MESSAGE_5 { get; set; }
        //    public string TRADER_NAME { get; set; }
        //    public string TRADER_PHONE { get; set; }
        //    public string EID_CUSTOMER { get; set; }
        //    public DateTime? CONTRACT_START_DATE { get; set; }
        //}

        //public class SUBSTITUTION
        //{
        //    public uint? RIM_A1_CUR { get; set; }
        //    public uint? RIM_A2_CUR { get; set; }
        //    public uint? RIM_A3_CUR { get; set; }
        //    public uint? RIM_A4_CUR { get; set; }
        //    public uint? RIM_A5_CUR { get; set; }
        //    public uint? RIM_A6_CUR { get; set; }

        //    public uint? RIM_A1_PRE { get; set; }
        //    public uint? RIM_A2_PRE { get; set; }
        //    public uint? RIM_A3_PRE { get; set; }
        //    public uint? RIM_A4_PRE { get; set; }
        //    public uint? RIM_A5_PRE { get; set; }
        //    public uint? RIM_A6_PRE { get; set; }

        //    public DateTime? RIM_TS_PRE { get; set; }
        //    public DateTime? RIM_TS_CUR { get; set; }
        //}

        //public class SUPPLYREQ
        //{
        //    public int REDUCTION_FACTOR { get; set; }
        //    public Core.Devices.TMDisconnectableSupply FLG_BREAKER { get; set; }
        //}

        //public class EXTRA
        //{
        //    public string PEGI_CODE { get; set; }
        //    public Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkOrders.MdmSupplyStatus STATUS { get; set; }
        //    public string DISPLAY_CODE { get; set; }
        //    public uint? TSEN { get; set; }
        //    public uint? SAMPLE_FREQUENCY { get; set; }
        //    public string CALENDAR_CODE { get; set; }
        //    public uint? PERIODICITY { get; set; }
        //    public DateTime? INITIAL_DATE { get; set; }
        //    public DateTime? DEACTIVATION_DATE { get; set; }
        //    public DateTime? ACTIVATION_DATE { get; set; }
        //}

        public class SMPRResponse
        {
            public string MT_PACKAGE_VERSION { get; set; }
            public string MT_PACKAGE_NAME { get; set; }
            public METER METER { get; set; }
            public string esito { get; set; }
            public string MT_BUNDLE_DATA_TYPE { get; set; }
            public string EXECUTION_DATE { get; set; }
            public string COMMAND { get; set; }
            public TammMobile.Comm.Enel.SMPR.SMPRResultCode? MT_RESULT_CODE { get; set; }
        }

        public class METER
        {
            public int? BIDIR { get; set; }
            public string GROUP_TYPE { get; set; }
            public string COEFF_K_INFORCE { get; set; }
            public string CUST_ID_FUTURE { get; set; }
            public string DT_W6_CURRENT { get; set; }
            public string DT_W_PRODOTTA_T3_CURRENT { get; set; }
            public string W_PRODOTTA_T_CURRENT { get; set; }
            public string ERI_PROD_CURRENT { get; set; }
            public string W2_CURRENT { get; set; }
            public string ET_CURRENT { get; set; }
            public string ERC4_CURRENT { get; set; }
            public string RAT2_CURRENT { get; set; }
            public string CANTDECODE { get; set; }
            public string ERC2_PROD_CURRENT { get; set; }
            public string OLU { get; set; }
            public string DRAM { get; set; }
            public string W_PRODOTTA_T6_CURRENT { get; set; }
            public string CUSTOMERNAME_INFORCE_POD { get; set; }
            public string CAPACITY { get; set; }
            public string ET1_CURRENT { get; set; }
            public string DISI_INFORCE { get; set; }
            public string RAT5_CURRENT { get; set; }
            public string HARDWARE_VERSION { get; set; }
            public string PDAT6_IPRE6_INFORCE { get; set; }
            public string PDAT4_IPRE4_FUTURE { get; set; }
            public string CUST_ID_INFORCE { get; set; }
            public string ERC1_CURRENT { get; set; }
            public string MAG { get; set; }
            public string W6_CURRENT { get; set; }
            public string ET6_CURRENT { get; set; }
            public string DT_W2_CURRENT { get; set; }
            public string W_PRODOTTA_T2_CURRENT { get; set; }
            public string ERI4_PROD_CURRENT { get; set; }
            public int? ID_DEVICE { get; set; }
            public string DT_W_PRODOTTA_T6_CURRENT { get; set; }
            public string ERI3_PROD_CURRENT { get; set; }
            public string EXTENDED_STATUS_WORD { get; set; }
            public string BASIC_CURRENT { get; set; }
            public string W1_CURRENT { get; set; }
            public string END_DATE_FUTURE { get; set; }
            public string W_PRODOTTA_T3_CURRENT { get; set; }
            public string ENABLINGDESABLE_0F_PREPAYMENT_MODE_FUTURE { get; set; }
            public string MANUFACTURING_YEAR { get; set; }
            public string E_PLUS { get; set; }
            public string ENELTEL_INFORCE { get; set; }
            public string DT_W_PRODOTTA_T4_CURRENT { get; set; }
            public string TSEN { get; set; }
            public string ONSI { get; set; }
            public string ERC1_PROD_CURRENT { get; set; }
            public string ENABLINGDESABLE_0F_PREPAYMENT_MODE_INFORCE { get; set; }
            public string DMIS { get; set; }
            public string ERC3_CURRENT { get; set; }
            public string ERC3_PROD_CURRENT { get; set; }
            public string ET4_CURRENT { get; set; }
            public string RAT1_CURRENT { get; set; }
            public string ET_NEG_CURRENT { get; set; }
            public string CUSTOMERNAME_FUTURE_POD { get; set; }
            public string IPTS_FUTURE { get; set; }
            public string PDAT3_IPRE3_FUTURE { get; set; }
            public string DFLA { get; set; }
            public string DT_W1_CURRENT { get; set; }
            public string PDAT1_IPRE1_INFORCE { get; set; }
            public string PIC { get; set; }
            public string MANUFACTURER { get; set; }
            public string NORMAL_STATUS_WORD { get; set; }
            public string ERC5_PROD_CURRENT { get; set; }
            public string WOG { get; set; }
            public string INTA { get; set; }
            public string PAD { get; set; }
            public string ENABLING_OF_PLUS_TYPE_TARIFFS_FUTURE { get; set; }
            public string DT_W5_CURRENT { get; set; }
            public string SOFTWARE_VERSION { get; set; }
            public string APP2_SOFTWARE_VERSION { get; set; }
            public string VRSW_MODEM { get; set; }
            public string SGR { get; set; }
            public string W5_CURRENT { get; set; }
            public string FVP { get; set; }
            public string ALL { get; set; }
            public string DT_W_PRODOTTA_T5_CURRENT { get; set; }
            public string ERI6_PROD_CURRENT { get; set; }
            public string EXTENDED_STATUS_WORD_2 { get; set; }
            public string EXTENDED_STATUS_WORD_3 { get; set; }
            public string ERC6_CURRENT { get; set; }
            public string POWER_LIMIT_FUTURE { get; set; }
            public string W_PRODOTTA_T4_CURRENT { get; set; }
            public string PDAT4_IPRE4_INFORCE { get; set; }
            public string STATUS { get; set; }
            public string DT_W_PRODOTTA_T_CURRENT { get; set; }
            public string ERC2_CURRENT { get; set; }
            public string RAT4_CURRENT { get; set; }
            public string ET3_CURRENT { get; set; }
            public string METER_TYPE { get; set; }
            public string DT_W_PRODOTTA_T1_CURRENT { get; set; }
            public string SERIAL_NUM_CE { get; set; }
            public string DEPA_FUTURE { get; set; }
            public string NAMEPLATE_VOLTAGE { get; set; }
            public string PDAT6_IPRE6_FUTURE { get; set; }
            public string PDAT2_IPRE2_FUTURE { get; set; }
            public string DZCR { get; set; }
            public string EMR { get; set; }
            public string PDAT3_IPRE3_INFORCE { get; set; }
            public string TSP { get; set; }
            public string DATE { get; set; }
            public string ERI1_PROD_CURRENT { get; set; }
            public string W4_CURRENT { get; set; }
            public string ERI5_PROD_CURRENT { get; set; }
            public string W_CURRENT { get; set; }
            public string POWER_LIMIT_INFORCE { get; set; }
            public string DISI { get; set; }
            public string ERI2_PROD_CURRENT { get; set; }
            public string ERC_PROD_CURRENT { get; set; }
            public string STARTDATE_INFORCE { get; set; }
            public string AFC { get; set; }
            public string DT_W4_CURRENT { get; set; }
            public string ORD { get; set; }
            public string REVISION { get; set; }
            public string METER_CODE { get; set; }
            public string DDSP { get; set; }
            public string W_PRODOTTA_T5_CURRENT { get; set; }
            public string ET3_NEG_CURRENT { get; set; }
            public string ET5_NEG_CURRENT { get; set; }
            public string CPF4 { get; set; }
            public string CPF3 { get; set; }
            public string CPF2 { get; set; }
            public string DT_W_CURRENT { get; set; }
            public string METER_SERIAL_NUMBER { get; set; }
            public string CPF1 { get; set; }
            public string ET2_NEG_CURRENT { get; set; }
            public string ET6_NEG_CURRENT { get; set; }
            public string W3_CURRENT { get; set; }
            public string ERC_CURRENT { get; set; }
            public string NOTIFICATION_STATUS_WORD_2 { get; set; }
            public string ET1_NEG_CURRENT { get; set; }
            public string PDAT2_IPRE2_INFORCE { get; set; }
            public string CAPE { get; set; }
            public string SWVRFIXED { get; set; }
            public string PDAT5_IPRE5_INFORCE { get; set; }
            public string DEPA_INFORCE { get; set; }
            public string RAT3_CURRENT { get; set; }
            public string COEFF_K_FUTURE { get; set; }
            public string ERC5_CURRENT { get; set; }
            public string IPTS_INFORCE { get; set; }
            public string DT_W_PRODOTTA_T2_CURRENT { get; set; }
            public string ADCE { get; set; }
            public string PDAT1_IPRE1_FUTURE { get; set; }
            public string ET2_CURRENT { get; set; }
            public string TK_TYPE_OF_REDUCTION { get; set; }
            public string ET4_NEG_CURRENT { get; set; }
            public string TIPO_CE { get; set; }
            public string ERC6_PROD_CURRENT { get; set; }
            public string END_DATE_INFORCE { get; set; }
            public string PUP { get; set; }
            public string TIME { get; set; }
            public string ERC4_PROD_CURRENT { get; set; }
            public string RAT6_CURRENT { get; set; }
            public string STARTDATE_FUTURE { get; set; }
            public string PDAT5_IPRE5_FUTURE { get; set; }
            public string ET5_CURRENT { get; set; }
            public string DT_W3_CURRENT { get; set; }
            public string DEEP { get; set; }
            public string DKI_START_ACTIVATION_DATE { get; set; }
            public string SCE1 { get; set; }
            public string ENABLING_OF_PLUS_TYPE_TARIFFS_INFORCE { get; set; }
            public string SCE2 { get; set; }
            public string DKF_END_ACTIVATION_DATE { get; set; }
            public string IORL_TIME_AND_DATE_OF_SYNCRONIZATION { get; set; }
            public string NOTIFICATION_STATUS_WORD { get; set; }
            public string RAT_CURRENT { get; set; }
            public string W_PRODOTTA_T1_CURRENT { get; set; }
        }
    }
}
