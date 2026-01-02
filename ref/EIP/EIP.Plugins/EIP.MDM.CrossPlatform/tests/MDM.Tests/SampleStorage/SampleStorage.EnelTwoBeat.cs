using System;
using System.Collections.Generic;
using System.Globalization;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Commands;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Commands.ElectricContents;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Companies;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.EndDevice;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.HesPlugin;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.HesPlugins;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.LoadProfiles;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Readings;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkOrders;
using Terranova.EIP.Plugin.MDM.DAL.JMS.EnelTwoBeat;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.Commands.Hes;

namespace Terranova.EIP.Plugin.MDM.Tests
{
    public static partial class SampleStorage
    {
        public static class SampleEnelTwoBeat
        {
            public static string SampleSupplyPointCode = "IT250E33666475";
            public static string SampleMeterSerialNumber = "06E1E5A2100345381";
            public static string SampleCompanyCode = "edyna";

            public static string CONN_FACTORY_2BCF = "jms/foreign/EMSConnFactory";
            public static string SERVER_URL_2BUR = "t3://atwdlas01d.met.edyna.net:4201";
            //public static string KEY_WEB_SERVICE_2BKW = "http://atwdlas01d.met.edyna.net:4201/AMMServicesWeb/services/QueryMeterKeyService";

            public static int MAX_HOURS = 720;

            public static long MAX_QUEUE_RECEIVE_TIMEOUT = 10000;
            public static long MAX_QUEUE_SEARCH_ATTEMPTS = 5;

            public static string DefaultCalendarCode = "it_cal";

            public static InternalHesPluginV1 BuildInternalPlugin(CompanyV1 sampleCompany)
            {
                return new InternalHesPluginV1()
                {
                    PrimaryAddress = SERVER_URL_2BUR,
                    Kind = MdmHesPluginKind.EnelTwoBeat,
                    CompanyInternalId = sampleCompany.InternalId,
                };
            }

            //public static JmsConnectionInfo CreateJmsConnection()
            //{
            //    return new JmsConnectionInfo(SERVER_URL_2BUR, CONN_FACTORY_2BCF);
            //}

            public static CommandV1HesEnelTwoBeatRepository BuildCommandV1HesEnelTwoBeatRepository(CompanyV1 company, IMdmUnitOfWork uow)
            {
                if (company == null || company.InternalId.IsNullOrWhiteSpace())
                    company = SampleDto.BuildSampleCompanyV1(null, uow.Context);

                //JmsConnectionInfo jmsConnection = CreateJmsConnection();
                //JmsConnectionManager.Instance.Touch(company.InternalId, jmsConnection);

                InternalHesPluginV1 internalPlugin = BuildInternalPlugin(company);

                CommandV1HesEnelTwoBeatRepository repoCommandEnelTwoBeat = new CommandV1HesEnelTwoBeatRepository(internalPlugin, uow);

                return repoCommandEnelTwoBeat;
            }

            public static InternalCommandHesV1 BuildInternalCommandHes(string supplyPointCode, string meterSerialNumber, DateTime? workOrderStartDate, DateTime workOrderDueDate, MdmServiceKind service, string workOrderCode, string commandCode, string content)
            {
                return new InternalCommandHesV1()
                {
                    HesTicket = Guid.NewGuid(),
                    SupplyPointCode = supplyPointCode,
                    DeviceSerialNumber = meterSerialNumber,
                    Service = service,
                    StartDate = workOrderStartDate,
                    DueDate = workOrderDueDate,
                    Code = commandCode,
                    WorkOrderCode = workOrderCode.ParseAsEnum<MdmInternalWorkOrderCode>(true),
                    Content = content
                };
            }

            public static WorkOrderRequestV1 BuildWorkOrderRequest(string requestId, string erpCode, string supplyPointCode, string meterSerialNumber, string externalCompanyCode, string code, string content, MdmWorkOrderExecutionMode executionMode)
            {
                return new WorkOrderRequestV1()
                {
                    RequestId = requestId,
                    ExternalCompanyCode = externalCompanyCode,
                    ExecutionMode = executionMode,
                    Code = code,
                    SupplyPointCode = supplyPointCode,
                    DeviceSerialNumber = meterSerialNumber,
                    ErpCode = erpCode,
                    Service = MdmServiceKind.Electric,
                    StartDate = DateTime.Now,
                    DueDate = DateTime.Today.AddDays(5),
                    OperatorDescription = "TEST",
                    Content = new WorkOrderContentV1()
                    {
                        Format = TrnStringRawContentFormat.Json,
                        Raw = content
                    }
                };
            }

            public static WorkOrderContractDataVariationsElectricContentV1 BuildWorkOrder_ContractDataVariationsElectric()
            {
                WorkOrderContractDataVariationsElectricContentV1 vdc = new WorkOrderContractDataVariationsElectricContentV1()
                {
                    AvailablePowerT1 = 1,
                    AvailablePowerT2 = 1,
                    AvailablePowerT3 = 1,
                    AvailablePowerT4 = 1,
                    AvailablePowerT5 = 1,
                    AvailablePowerT6 = 1,
                    DisconnectableSupply = true,
                    EngagedPowerT1 = 1,
                    EngagedPowerT2 = 1,
                    EngagedPowerT3 = 1,
                    EngagedPowerT4 = 1,
                    EngagedPowerT5 = 1,
                    EngagedPowerT6 = 1,
                    BidirectionalSupply = false,
                    ReadingDay = 31,
                    ReadingMonth = 1,
                    ReadingRecurrence = 1,
                    TariffCode = TariffCode.EDYM3FM.ToString(),
                    CalendarCode = SampleEnelTwoBeat.DefaultCalendarCode,
                    LoadProfileSamplingFrequency = 15,
                    PrimaryElementRatioTransformer = 1,
                    SecondaryElementRatioTransformer = 1,
                    MaximumProducedPower = 2
                };

                return vdc;
            }

            public static WorkOrderAccountTransferElectricContentV1 BuildWorkOrder_AccountTransferElectric()
            {
                WorkOrderAccountTransferElectricContentV1 vol = new WorkOrderAccountTransferElectricContentV1()
                {
                    AvailablePowerT1 = 1,
                    AvailablePowerT2 = 1,
                    AvailablePowerT3 = 1,
                    AvailablePowerT4 = 1,
                    AvailablePowerT5 = 1,
                    AvailablePowerT6 = 1,
                    DisconnectableSupply = true,
                    EngagedPowerT1 = 1,
                    EngagedPowerT2 = 1,
                    EngagedPowerT3 = 1,
                    EngagedPowerT4 = 1,
                    EngagedPowerT5 = 1,
                    EngagedPowerT6 = 1,
                    BidirectionalSupply = true,
                    MaximumProducedPower = 2,
                    ReadingDay = 31,
                    ReadingMonth = 1,
                    ReadingRecurrence = 1,
                    TariffCode = TariffCode.EDYM3FM.ToString()
                };

                return vol;
            }

            public static WorkOrderSupplyActivationElectricContentV1 BuildWorkOrder_SupplyActivationElectric()
            {
                WorkOrderSupplyActivationElectricContentV1 vol = new WorkOrderSupplyActivationElectricContentV1()
                {
                    AvailablePowerT1 = 1,
                    AvailablePowerT2 = 1,
                    AvailablePowerT3 = 1,
                    AvailablePowerT4 = 1,
                    AvailablePowerT5 = 1,
                    AvailablePowerT6 = 1,
                    DisconnectableSupply = true,
                    EngagedPowerT1 = 1,
                    EngagedPowerT2 = 1,
                    EngagedPowerT3 = 1,
                    EngagedPowerT4 = 1,
                    EngagedPowerT5 = 1,
                    EngagedPowerT6 = 1,
                    BidirectionalSupply = false,
                    ReadingDay = 31,
                    ReadingMonth = 1,
                    ReadingRecurrence = 1,
                    TariffCode = TariffCode.EDYM3FM.ToString(),
                    CalendarCode = SampleEnelTwoBeat.DefaultCalendarCode,
                    LoadProfileSamplingFrequency = 15,
                    PrimaryElementRatioTransformer = 1,
                    SecondaryElementRatioTransformer = 1,
                    MaximumProducedPower = 2
                };

                return vol;
            }

            public static WorkOrderSupplyDisconnectionElectricContentV1 BuildWorkOrder_SupplyDisconnectionElectric()
            {
                WorkOrderSupplyDisconnectionElectricContentV1 vol = new WorkOrderSupplyDisconnectionElectricContentV1()
                {
                    AvailablePowerT1 = 1,
                    AvailablePowerT2 = 1,
                    AvailablePowerT3 = 1,
                    AvailablePowerT4 = 1,
                    AvailablePowerT5 = 1,
                    AvailablePowerT6 = 1,
                    DisconnectableSupply = true,
                    EngagedPowerT1 = 1,
                    EngagedPowerT2 = 1,
                    EngagedPowerT3 = 1,
                    EngagedPowerT4 = 1,
                    EngagedPowerT5 = 1,
                    EngagedPowerT6 = 1,
                    BidirectionalSupply = false,
                    ReadingDay = 31,
                    ReadingMonth = 1,
                    ReadingRecurrence = 1,
                    TariffCode = TariffCode.EDYM3FM.ToString(),
                };

                return vol;
            }

            public static WorkOrderSupplyDisconnectionForArrearageElectricContentV1 BuildWorkOrder_SupplyDisconnectionForArrearageElectric()
            {
                WorkOrderSupplyDisconnectionForArrearageElectricContentV1 vol = new WorkOrderSupplyDisconnectionForArrearageElectricContentV1()
                {
                    AvailablePowerT1 = 1,
                    AvailablePowerT2 = 1,
                    AvailablePowerT3 = 1,
                    AvailablePowerT4 = 1,
                    AvailablePowerT5 = 1,
                    AvailablePowerT6 = 1,
                    DisconnectableSupply = true,
                    EngagedPowerT1 = 1,
                    EngagedPowerT2 = 1,
                    EngagedPowerT3 = 1,
                    EngagedPowerT4 = 1,
                    EngagedPowerT5 = 1,
                    EngagedPowerT6 = 1,
                    BidirectionalSupply = false,
                    ReadingDay = 31,
                    ReadingMonth = 1,
                    ReadingRecurrence = 1,
                    TariffCode = TariffCode.EDYM3FM.ToString(),
                };

                return vol;
            }

            public static WorkOrderSupplyActivationPostArrearageElectricContentV1 BuildWorkOrder_SupplyActivationPostArrearageElectric()
            {
                WorkOrderSupplyActivationPostArrearageElectricContentV1 vol = new WorkOrderSupplyActivationPostArrearageElectricContentV1()
                {
                    AvailablePowerT1 = 1,
                    AvailablePowerT2 = 1,
                    AvailablePowerT3 = 1,
                    AvailablePowerT4 = 1,
                    AvailablePowerT5 = 1,
                    AvailablePowerT6 = 1,
                    DisconnectableSupply = true,
                    EngagedPowerT1 = 1,
                    EngagedPowerT2 = 1,
                    EngagedPowerT3 = 1,
                    EngagedPowerT4 = 1,
                    EngagedPowerT5 = 1,
                    EngagedPowerT6 = 1,
                    BidirectionalSupply = false,
                    ReadingDay = 31,
                    ReadingMonth = 1,
                    ReadingRecurrence = 1,
                    TariffCode = TariffCode.EDYM3FM.ToString(),
                };

                return vol;
            }

            public static WorkOrderSupplyReductionForArrearageElectricContentV1 BuildWorkOrder_SupplyReductionForArrearageElectric()
            {
                WorkOrderSupplyReductionForArrearageElectricContentV1 rpm = new WorkOrderSupplyReductionForArrearageElectricContentV1()
                {
                    AvailablePowerT1 = 1,
                    AvailablePowerT2 = 1,
                    AvailablePowerT3 = 1,
                    AvailablePowerT4 = 1,
                    AvailablePowerT5 = 1,
                    AvailablePowerT6 = 1,
                    DisconnectableSupply = true,
                    EngagedPowerT1 = 1,
                    EngagedPowerT2 = 1,
                    EngagedPowerT3 = 1,
                    EngagedPowerT4 = 1,
                    EngagedPowerT5 = 1,
                    EngagedPowerT6 = 1,
                    BidirectionalSupply = false,
                    ReadingDay = 31,
                    ReadingMonth = 1,
                    ReadingRecurrence = 1,
                    ReductionFactor = 15,
                    TariffCode = TariffCode.EDYM3FM.ToString()
                };

                return rpm;
            }

            public static WorkOrderDataReadingElectricContentV1 BuildWorkOrder_DataReading(string code, DateTime from, DateTime? to)
            {
                WorkOrderDataReadingElectricContentV1 dre = new WorkOrderDataReadingElectricContentV1()
                {
                    Code = code,
                    Criteria = to.HasValue ? MdmDataReadingFilterMode.First : MdmDataReadingFilterMode.Equal,
                    FromPeriod = to.HasValue ? from : (DateTime?)null,
                    ToPeriod = to.HasValue ? to : (DateTime?)null,
                    Day = to.HasValue ? (DateTime?)null : from,
                    NumberOfTokenValidityDays = 100,
                    //Sign = 
                };

                return dre;
            }

            public static WorkOrderEndDeviceConfigurationElectricContentV1 BuildWorkOrder_EndDeviceConfiguration(string code, DateTime from, DateTime? to)
            {
                WorkOrderEndDeviceConfigurationElectricContentV1 edc = new WorkOrderEndDeviceConfigurationElectricContentV1()
                {
                    Code = code,
                    ProfileCode = MdmEndDeviceConfigurationProfileCode.ECD_P1,
                    Configurations = new List<EndDeviceConfigurationV1>()
                    {
                        new EndDeviceConfigurationV1()
                        {
                            Kind = MdmEndDeviceConfigurationKind.InitializationKey,
                            RawValue = "TestInitializationKey"
                        },
                        new EndDeviceConfigurationV1()
                        {
                            Kind = MdmEndDeviceConfigurationKind.ManagementKey,
                            RawValue = "TestManagementKey"
                        },
                        new EndDeviceConfigurationV1()
                        {
                            Kind = MdmEndDeviceConfigurationKind.MacAddress,
                            RawValue = "TestMacAddress"
                        },
                        new EndDeviceConfigurationV1()
                        {
                            Kind = MdmEndDeviceConfigurationKind.SystemTitle,
                            RawValue = "TestSystemTitle"
                        },
                    }
                };

                return edc;
            }

            public static LoadProfileReprogrammingElectricCommandContentV1 BuildWorkOrder_LoadProfileReprogramming(DateTime from, DateTime? to)
            {
                LoadProfileReprogrammingElectricCommandContentV1 lpr = new LoadProfileReprogrammingElectricCommandContentV1()
                {
                    StartDate = from,
                    EndDate = to,
                    Measures = new List<MdmQuarterHourLoadProfileMeasureType>()
                {
                    MdmQuarterHourLoadProfileMeasureType.Active_Energy_Import,
                    MdmQuarterHourLoadProfileMeasureType.Reactive_Energy_Inductive_Import,
                    MdmQuarterHourLoadProfileMeasureType.Reactive_Energy_Capacitive_Import
                }
                };

                return lpr;
            }

            public static WorkOrderDeviceReprogrammingElectricContentV1 BuildWorkOrder_DeviceReprogrammingElectric_LoadProfiles(ITrnContext context)
            {
                var loadProfiles = BuildWorkOrder_LoadProfileReprogramming(DateTime.Now, null);

                WorkOrderDeviceReprogrammingElectricContentV1 rpm = new WorkOrderDeviceReprogrammingElectricContentV1()
                {
                    Commands = new List<CommandContentV1>()
                {
                    new CommandContentV1() { Code = MdmCommandCode.LoadProfileReprogramming, Raw = loadProfiles.SerializeAsJson(context) }
                }
                };

                return rpm;
            }

            public static DailyClosureReprogrammingElectricCommandContentV1 BuildWorkOrder_DailyClosureReprogramming(DateTime from, DateTime? to)
            {
                DailyClosureReprogrammingElectricCommandContentV1 dc = new DailyClosureReprogrammingElectricCommandContentV1()
                {
                    StartDate = from,
                    EndDate = to,
                    Measures = new List<MdmReadingMeasureType>()
                {
                    MdmReadingMeasureType.Tot_EnActive_Wit,
                    MdmReadingMeasureType.Tot_EnActive_Exc,
                    MdmReadingMeasureType.Tot_IndReactiveEn_Exc,
                    MdmReadingMeasureType.Tot_IndReactiveEn_Wit
                }
                };

                return dc;
            }

            public static MeasurementReprogrammingElectricCommandContentV1 BuildWorkOrder_MeasurementReprogramming(DateTime from, DateTime? to)
            {
                MeasurementReprogrammingElectricCommandContentV1 measurements = new MeasurementReprogrammingElectricCommandContentV1()
                {
                    Kind = new List<MdmMeasurementReprogrammingKind>() { MdmMeasurementReprogrammingKind.LoadProfile, MdmMeasurementReprogrammingKind.DailyClosure },
                    LoadProfileReprogramming = BuildWorkOrder_LoadProfileReprogramming(from, to),
                    DailyClosureReprogramming = BuildWorkOrder_DailyClosureReprogramming(from, to)
                };

                return measurements;
            }

            public static WorkOrderDeviceReprogrammingElectricContentV1 BuildWorkOrder_DeviceReprogrammingElectric_Measurements(ITrnContext context)
            {
                var measurements = BuildWorkOrder_MeasurementReprogramming(DateTime.Now, null);

                WorkOrderDeviceReprogrammingElectricContentV1 rpm = new WorkOrderDeviceReprogrammingElectricContentV1()
                {
                    Commands = new List<CommandContentV1>()
                {
                    new CommandContentV1() { Code = MdmCommandCode.MeasurementReprogramming, Raw = measurements.SerializeAsJson(context) }
                }
                };

                return rpm;
            }

            public static WorkOrderDeviceReprogrammingElectricContentV1 BuildWorkOrder_DeviceReprogrammingElectric_Generic(ITrnContext context)
            {
                DeviceReprogrammingElectricCommandContentV1 cmd = new DeviceReprogrammingElectricCommandContentV1()
                {
                    EngagedPowerT1 = 1,
                    EngagedPowerT2 = 1,
                    EngagedPowerT3 = 1,
                    EngagedPowerT4 = 1,
                    EngagedPowerT5 = 1,
                    EngagedPowerT6 = 1,
                    CurrentEngagedPowerT1 = 1,
                    CurrentEngagedPowerT2 = 1,
                    CurrentEngagedPowerT3 = 1,
                    CurrentEngagedPowerT4 = 1,
                    CurrentEngagedPowerT5 = 1,
                    CurrentEngagedPowerT6 = 1,
                    AvailablePowerT1 = 1,
                    AvailablePowerT2 = 1,
                    AvailablePowerT3 = 1,
                    AvailablePowerT4 = 1,
                    AvailablePowerT5 = 1,
                    AvailablePowerT6 = 1,
                    CurrentAvailablePowerT1 = 1,
                    CurrentAvailablePowerT2 = 1,
                    CurrentAvailablePowerT3 = 1,
                    CurrentAvailablePowerT4 = 1,
                    CurrentAvailablePowerT5 = 1,
                    CurrentAvailablePowerT6 = 1,
                    DisconnectableSupply = false,
                    BidirectionalSupply = false,
                    CurrentBidirectionalSupply = false,
                    ReductionFactor = 15,
                    DeviceSizeClass = MdmExternalSizeClassKind.SinglePhase,
                    CurrentDeviceSizeClass = MdmExternalSizeClassKind.SinglePhase,
                    SupplyPointRole = MdmPhysicalDeliveryPointsCategory.ElectricOutput,
                    CurrentSupplyPointRole = MdmPhysicalDeliveryPointsCategory.ElectricOutput,
                    BillingStartDate = DateTime.Now.AddMinutes(-10),
                    BillingPeriodicity = 1,
                    DeviceDisplayCode = "DISP",
                    CurrentSupplyStatus = MdmSupplyStatus.Activated
                };

                WorkOrderDeviceReprogrammingElectricContentV1 rpm = new WorkOrderDeviceReprogrammingElectricContentV1()
                {
                    Commands = new List<CommandContentV1>()
                {
                    new CommandContentV1() { Code = MdmCommandCode.DeviceReprogramming, Raw = cmd.SerializeAsJson(context) }
                }
                };

                return rpm;
            }

            public static WorkOrderInstallationElectricContentV1 BuildWorkOrder_InstallationElectric()
            {
                WorkOrderInstallationElectricContentV1 rpm = new WorkOrderInstallationElectricContentV1()
                {
                    PrimaryElementRatioTransformer = 1,
                    SecondaryElementRatioTransformer = 2,
                    EngagedPowerT1 = 1,
                    EngagedPowerT2 = 1,
                    EngagedPowerT3 = 1,
                    EngagedPowerT4 = 1,
                    EngagedPowerT5 = 1,
                    EngagedPowerT6 = 1,
                    AvailablePowerT1 = 1,
                    AvailablePowerT2 = 1,
                    AvailablePowerT3 = 1,
                    AvailablePowerT4 = 1,
                    AvailablePowerT5 = 1,
                    AvailablePowerT6 = 1,
                    MaximumProducedPower = 10,
                    DisconnectableSupply = true,
                    LoadProfileSamplingFrequency = 0,
                    TariffCode = TariffCode.EDYM3FM.ToString(),
                    CalendarCode = SampleEnelTwoBeat.DefaultCalendarCode,
                    ReadingDay = 31,
                    ReadingMonth = 1,
                    ReadingRecurrence = 1,
                    BidirectionalSupply = false,
                    ReductionFactor = 1,
                    NumberOfTokenValidityDays = 5,
                    BillingStartDate = DateTime.Now.AddMinutes(-10),
                    BillingPeriodicity = 1,
                    DeviceDisplayCode = "DISP",
                    CurrentBidirectionalSupply = false,
                };

                return rpm;
            }

            public static string CreateXMLPublishCmo(Guid hesTicket, bool result, string woType, string supplyPointCode, string deviceSerialNumber, DateTime? dt = null)
            {
                string res = result ? "OK" : "FAILED";

                string timestamp = dt != null ? dt.Value.ToString("yyyy-MM-ddTHH:mm:ss.fff", CultureInfo.InvariantCulture) : "2019-08-05T15:45:15.456";

                var xml = $"<?xml version=\"1.0\" encoding=\"UTF-8\" standalone=\"yes\"?><ns2:publishCmoList xmlns:ns2=\"http://twobeat.enel.com/publishcmo/types/1.0\" ns2:responseListIdentifier=\"{hesTicket}\" ns2:numberOfRecords=\"1\" ns2:currentDate=\"{timestamp}+02:00\"><ns2:publishCmo ns2:replyId=\"{hesTicket}\" ns2:itemId=\"1\" ns2:result=\"{res}\" ns2:timestamp=\"{timestamp}+02:00\" ns2:workOrderTypeCode=\"{woType}\" ns2:supplyPointId=\"{supplyPointCode}\" ns2:status=\"EXE\" ns2:normalStatusWord=\"1000010011001001\" ns2:extendedStatusWord=\"0100000000000000\" ns2:executionDate=\"{timestamp}+02:00\" ns2:executionStatus=\"O\" ns2:meterSerialNumber=\"{deviceSerialNumber}\" ns2:partialProgramming=\"false\"><ns2:billingData ns2:billingDate=\"{timestamp}+02:00\"><ns2:importedActive ns2:t1=\"0.0\" ns2:t2=\"0.0\" ns2:t3=\"0.0\" ns2:t4=\"0.0\" ns2:total=\"0.0\"/><ns2:importedReactive/><ns2:importedReactiveCapacitive/><ns2:importedReactiveInductive ns2:t1=\"0.0\" ns2:t2=\"0.0\" ns2:t3=\"0.0\" ns2:t4=\"0.0\" ns2:total=\"0.0\"/><ns2:importedMaxPower ns2:t1=\"0.0\" ns2:t2=\"0.0\" ns2:t3=\"0.0\" ns2:t4=\"0.0\"/></ns2:billingData></ns2:publishCmo></ns2:publishCmoList>";
                return xml;
            }

            public static string CreateXMLResponseCmo(Guid hesTicket, bool result)
            {
                string res = result ? "OK" : "FAILED";

                string xml = $"<?xml version=\"1.0\" encoding=\"utf-8\"?><ns2:enterCmoResponseList xmlns:ns2=\"http://twobeat.enel.com/entercmo/types/1.1\" ns2:requestListIdentifier=\"{hesTicket}\" ns2:responseStatus=\"{res}\"><ns2:enterCmoResponse ns2:replyId=\"{hesTicket}\" ns2:itemId=\"0\" ns2:result=\"{res}\"/></ns2:enterCmoResponseList>";
                return xml;
            }

            public static string CreateXMLResponseCmoCancellation(Guid hesTicket, bool result)
            {
                string xml = null;

                if (result)
                {
                    xml = $"<?xml version=\"1.0\" encoding=\"UTF-8\" standalone=\"yes\"?><ns2:WorkOrderActivityCancellationRequestReply xmlns:ns2=\"http://xmlns.enel.com/schema/beat/2018/03/06/WorkOrderActivityCancellationRequestReply.xsd\"><ns2:Header><ns2:MessageID>86042695420abe06</ns2:MessageID><ns2:Source>TwoBeat</ns2:Source><ns2:CorrelationID>{hesTicket}</ns2:CorrelationID><ns2:Target>ExtSys</ns2:Target><ns2:Verb>Reply</ns2:Verb><ns2:Noun>WorkOrderActivityCancellationRequestReply</ns2:Noun><ns2:Revision>1.0</ns2:Revision><ns2:Timestamp>2021-10-19T11:17:19.144+02:00</ns2:Timestamp><ns2:User><ns2:Organization>edyna</ns2:Organization></ns2:User></ns2:Header><ns2:Reply><ns2:Result>OK</ns2:Result></ns2:Reply><ns2:Payload><ns2:WorkOrderActivityCancellationRequestReply><ns2:RequestId>736a0563-d771-4eeb-8a29-b4b8d954a1e9</ns2:RequestId><ns2:WorkOrder><ns2:ActivityId>736a0563-d771-4eeb-8a29-b4b8d954a1e9</ns2:ActivityId><ns2:ResultCode>OK</ns2:ResultCode></ns2:WorkOrder></ns2:WorkOrderActivityCancellationRequestReply></ns2:Payload></ns2:WorkOrderActivityCancellationRequestReply>";

                }
                else
                {
                    xml = $"<?xml version=\"1.0\" encoding=\"UTF-8\" standalone=\"yes\"?><ns2:WorkOrderActivityCancellationRequestReply xmlns:ns2=\"http://xmlns.enel.com/schema/beat/2018/03/06/WorkOrderActivityCancellationRequestReply.xsd\"><ns2:Header><ns2:MessageID>86042695420abe06</ns2:MessageID><ns2:Source>TwoBeat</ns2:Source><ns2:CorrelationID>{hesTicket}</ns2:CorrelationID><ns2:Target>ExtSys</ns2:Target><ns2:Verb>Reply</ns2:Verb><ns2:Noun>WorkOrderActivityCancellationRequestReply</ns2:Noun><ns2:Revision>1.0</ns2:Revision><ns2:Timestamp>2021-10-19T11:17:19.144+02:00</ns2:Timestamp><ns2:User><ns2:Organization>edyna</ns2:Organization></ns2:User></ns2:Header><ns2:Reply><ns2:Result>KO</ns2:Result><ns2:ResultCode>E1</ns2:ResultCode><ns2:ErrorDescription>Error description</ns2:ErrorDescription></ns2:Reply><ns2:Payload><ns2:WorkOrderActivityCancellationRequestReply><ns2:RequestId>736a0563-d771-4eeb-8a29-b4b8d954a1e9</ns2:RequestId><ns2:WorkOrder><ns2:ActivityId>736a0563-d771-4eeb-8a29-b4b8d954a1e9</ns2:ActivityId><ns2:ResultCode>KO</ns2:ResultCode></ns2:WorkOrder><ns2:Error><ns2:ErrorCode>E1</ns2:ErrorCode><ns2:ErrorDescription>Error description</ns2:ErrorDescription></ns2:Error></ns2:WorkOrderActivityCancellationRequestReply></ns2:Payload></ns2:WorkOrderActivityCancellationRequestReply>";
                }               
                
                return xml;
            }
        }
    }
}