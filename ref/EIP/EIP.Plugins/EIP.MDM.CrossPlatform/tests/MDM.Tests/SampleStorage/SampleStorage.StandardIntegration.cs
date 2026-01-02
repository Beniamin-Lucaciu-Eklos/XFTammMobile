using AjaxControlToolkit.HTMLEditor.ToolbarButton;
using System;
using System.Text;
using System.Xml.Linq;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Commands;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Companies;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.HesPlugin;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.HesPlugins;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkOrders;
using Terranova.EIP.Plugin.MDM.DAL.Queues.StandardIntegration.Electric.LowVoltageNetwork.Inventory;
using Terranova.EIP.Plugin.MDM.DAL.Queues.StandardIntegration.Electric.Masterfiles.Meters;
using Terranova.EIP.Plugin.MDM.DAL.Queues.StandardIntegration.Electric.Masterfiles.OperationalUnits;
using Terranova.EIP.Plugin.MDM.DAL.Queues.StandardIntegration.Electric.Masterfiles.Operators;
using Terranova.EIP.Plugin.MDM.DAL.Queues.StandardIntegration.Electric.Masterfiles.SupplyPointMeterInventory;
using Terranova.EIP.Plugin.MDM.DAL.Queues.StandardIntegration.Electric.Masterfiles.SupplyPoints;
using Terranova.EIP.Plugin.MDM.DAL.Queues.StandardIntegration.Electric.WorkOrders.CustomerManagementOrders;
using Terranova.EIP.Plugin.MDM.DAL.Queues.StandardIntegration.Electric.WorkOrders.ReadingOrders;
using Terranova.EIP.Plugin.MDM.DAL.Queues.StandardIntegration.Electric.WorkOrders.UnplannedOrders;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.Commands.Hes;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.StandardHesIntegration;

namespace Terranova.EIP.Plugin.MDM.Tests
{
    public static partial class SampleStorage
    {
        public static class SampleStandardHesIntegration
        {
            public static string SampleSupplyPointCode = "IT250E33666475";
            public static string SampleMeterSerialNumber = "06E1E5A2100345381";
            public static string SampleCompanyCode = "0076";
            public static string DefaultDeviceDisplayCode = "DISPCODE1";

            public static string CONN_FACTORY = "ConnectionFactory";
            public static string SERVER_URL = "t3://jsmsvil.asmterni.it:7003";

            public static InternalHesPluginV1 BuildInternalPlugin(CompanyV1 sampleCompany)
            {
                return new InternalHesPluginV1()
                {
                    PrimaryAddress = SERVER_URL,
                    Kind = MdmHesPluginKind.Atlantica,
                    CompanyInternalId = sampleCompany.InternalId,
                };
            }

            public static CommandV1HesStandardIntegrationRepository BuildCommandV1HesStandardIntegrationRepository(CompanyV1 company, IMdmUnitOfWork uow)
            {
                if (company == null || company.InternalId.IsNullOrWhiteSpace())
                    company = SampleDto.BuildSampleCompanyV1(null, uow.Context);

                InternalHesPluginV1 internalPlugin = BuildInternalPlugin(company);

                var repoHesStandardIntegration = new CommandV1HesStandardIntegrationRepository(internalPlugin, uow);

                return repoHesStandardIntegration;
            }

            public static InternalCommandHesV1 BuildInternalCommandHes(string supplyPointCode, string targetExternalId, DateTime? workOrderStartDate, DateTime workOrderDueDate, MdmServiceKind service, string workOrderCode, string commandCode, string content, MdmWorkOrderExecutionMode? workOrderExecutionMode = null, MdmWorkOrderExecutionModeStrategy? workOrderExecutionModeStrategy = null, string supplyPointGroup = null, WorkForceOrderInfoV1 workForceInfo = null)
            {
                return new InternalCommandHesV1()
                {
                    HesTicket = Guid.NewGuid(),
                    SupplyPointCode = supplyPointCode,
                    TargetExternalId = targetExternalId,
                    Service = service,
                    StartDate = workOrderStartDate,
                    DueDate = workOrderDueDate,
                    Code = commandCode,
                    WorkOrderCode = workOrderCode.ParseAsEnum<MdmInternalWorkOrderCode>(true),
                    Content = content,
                    WorkOrderExecutionMode = workOrderExecutionMode,
                    WorkOrderExecutionModeStrategy = workOrderExecutionModeStrategy,
                    WorkForceInfo = workForceInfo,
                    SupplyPointGroup = supplyPointGroup,
                };
            }

            public static string BuildCustomerManagementOrderResponseRawValue(string requestId, bool result, FailureInfoV1 failureInfo = null, string companyCode = null)
            {
                var response = new CustomerManagementOrderResponse()
                {
                    CompanyCode = companyCode,
                    Outcome = result ? MDM.DAL.Queues.StandardIntegration.Electric.WorkOrders.CustomerManagementOrders.OutcomeType.Success : MDM.DAL.Queues.StandardIntegration.Electric.WorkOrders.CustomerManagementOrders.OutcomeType.Failed,
                    RequestId = requestId,
                    MessageId = Guid.NewGuid().ToString(),
                    MessageTimestamp = DateTime.Now,
                    ErrorCode = failureInfo?.Code,
                    ErrorMessage = failureInfo?.Message,
                };

                return response.SerializeAsXml(Encoding.UTF8);
            }

            public static string ConvertToRawValue(UnplannedOrderRequest request)
            {
                return request.SerializeAsXml(Encoding.UTF8);
            }

            public static UnplannedOrderRequest BuildUnplannedOrderRequest(string requestId, bool result, MDM.DAL.Queues.StandardIntegration.Electric.WorkOrders.UnplannedOrders.WorkOrderCode code, string supplyPointCode, string installedDeviceSerialNumber, string removedDeviceSerialNumber, string companyCode = SampleORM.SampleIDN, string removalCause = "RC01", MDM.DAL.Queues.StandardIntegration.Electric.WorkOrders.UnplannedOrders.MeterType meterType = MDM.DAL.Queues.StandardIntegration.Electric.WorkOrders.UnplannedOrders.MeterType.GEMIS)
            {
                var hesRequest = new UnplannedOrderRequest();
                hesRequest.Action = UnplannedOrderRequestAction.Create;
                hesRequest.CompanyCode = companyCode;
                hesRequest.RequestId = requestId;
                hesRequest.RequestTimestamp = DateTime.Now;
                hesRequest.RequestTimestampSpecified = true;

                UnplannedOrderRequestCreateEmergencySubstitution substitution = null;
                UnplannedOrderRequestCreateEmergencyInstallation installation = null;
                UnplannedOrderRequestCreateEmergencyRemoval removal = null;

                hesRequest.Create = new UnplannedOrderRequestCreate()
                {
                    ExecutionMode = MDM.DAL.Queues.StandardIntegration.Electric.WorkOrders.UnplannedOrders.ExecutionModeType.WorkForce,
                    ExecutionTimestamp = DateTime.Now.AddHours(-12),
                    SupplyPointCode = supplyPointCode,
                    WorkForceInfo = new UnplannedOrderRequestCreateWorkForceInfo()
                    {
                        OperationalUnitId = companyCode + "123",
                        OperatorExecutionNotes = "Operators execution notes .....",
                        OperatorId = companyCode + "321",
                        PositionAddress = "Address ....",
                        PositionMunicipality = "Municipality ....",
                    },
                    WorkOrderCode = code,
                    Attachments = new UnplannedOrderRequestCreateAttachment[]
                    {
                        new UnplannedOrderRequestCreateAttachment()
                        {
                            FileName = "filename000001.jpg",
                            Id = "00000001",
                            Type = MDM.DAL.Queues.StandardIntegration.Electric.WorkOrders.UnplannedOrders.AttachmentType.Image
                        },
                        new UnplannedOrderRequestCreateAttachment()
                        {
                            FileName = "filename000002.jpg",
                            Id = "00000002",
                            Type = MDM.DAL.Queues.StandardIntegration.Electric.WorkOrders.UnplannedOrders.AttachmentType.Image
                        }
                    }
                };

                if (result)
                {
                    var readings = new UnplannedOrderRequestCreateReading[] {
                        new UnplannedOrderRequestCreateReading(){
                            MeterSerialNumber = installedDeviceSerialNumber,
                            PhysicalQuantity = MDM.DAL.Queues.StandardIntegration.Electric.WorkOrders.UnplannedOrders.PhysicalQuantityType.ImportedActiveEnergy,
                            Timestamp = new DateTime(DateTime.Now.Year,DateTime.Now.Month,1),
                            Validity = MDM.DAL.Queues.StandardIntegration.Electric.WorkOrders.UnplannedOrders.ValidityType.Valid,
                            Values = "10$10$9$8$7$6$5",
                            Type = MDM.DAL.Queues.StandardIntegration.Electric.WorkOrders.UnplannedOrders.ReadingType.LastBillingPeriod
                        },
                        new UnplannedOrderRequestCreateReading(){
                            MeterSerialNumber = installedDeviceSerialNumber,
                            PhysicalQuantity = MDM.DAL.Queues.StandardIntegration.Electric.WorkOrders.UnplannedOrders.PhysicalQuantityType.ImportedReactiveCapacitiveEnergy,
                            Timestamp = new DateTime(DateTime.Now.Year,DateTime.Now.Month,1),
                            Validity = MDM.DAL.Queues.StandardIntegration.Electric.WorkOrders.UnplannedOrders.ValidityType.Valid,
                            Values = "10$10$9$8$7$6$5",
                            Type = MDM.DAL.Queues.StandardIntegration.Electric.WorkOrders.UnplannedOrders.ReadingType.LastBillingPeriod
                        },
                        new UnplannedOrderRequestCreateReading(){
                            MeterSerialNumber = installedDeviceSerialNumber,
                            PhysicalQuantity = MDM.DAL.Queues.StandardIntegration.Electric.WorkOrders.UnplannedOrders.PhysicalQuantityType.ImportedReactiveInductiveEnergy,
                            Timestamp = new DateTime(DateTime.Now.Year,DateTime.Now.Month,1),
                            Validity = MDM.DAL.Queues.StandardIntegration.Electric.WorkOrders.UnplannedOrders.ValidityType.Valid,
                            Values = "10$10$9$8$7$6$5",
                            Type = MDM.DAL.Queues.StandardIntegration.Electric.WorkOrders.UnplannedOrders.ReadingType.LastBillingPeriod
                        },

                        new UnplannedOrderRequestCreateReading(){
                            MeterSerialNumber = installedDeviceSerialNumber,
                            PhysicalQuantity = MDM.DAL.Queues.StandardIntegration.Electric.WorkOrders.UnplannedOrders.PhysicalQuantityType.ImportedActiveEnergy,
                            Timestamp = DateTime.Now,
                            Validity = MDM.DAL.Queues.StandardIntegration.Electric.WorkOrders.UnplannedOrders.ValidityType.Valid,
                            Values = "10$10$9$8$7$6$5",
                            Type = MDM.DAL.Queues.StandardIntegration.Electric.WorkOrders.UnplannedOrders.ReadingType.Instantaneous
                        },
                        new UnplannedOrderRequestCreateReading(){
                            MeterSerialNumber = installedDeviceSerialNumber,
                            PhysicalQuantity = MDM.DAL.Queues.StandardIntegration.Electric.WorkOrders.UnplannedOrders.PhysicalQuantityType.ImportedReactiveCapacitiveEnergy,
                           Timestamp = DateTime.Now,
                            Validity = MDM.DAL.Queues.StandardIntegration.Electric.WorkOrders.UnplannedOrders.ValidityType.Valid,
                            Values = "10$10$9$8$7$6$5",
                            Type = MDM.DAL.Queues.StandardIntegration.Electric.WorkOrders.UnplannedOrders.ReadingType.Instantaneous
                        },
                        new UnplannedOrderRequestCreateReading(){
                            MeterSerialNumber = installedDeviceSerialNumber,
                            PhysicalQuantity = MDM.DAL.Queues.StandardIntegration.Electric.WorkOrders.UnplannedOrders.PhysicalQuantityType.ImportedReactiveInductiveEnergy,
                            Timestamp = DateTime.Now,
                            Validity = MDM.DAL.Queues.StandardIntegration.Electric.WorkOrders.UnplannedOrders.ValidityType.Valid,
                            Values = "10$10$9$8$7$6$5",
                            Type = MDM.DAL.Queues.StandardIntegration.Electric.WorkOrders.UnplannedOrders.ReadingType.Instantaneous
                        }
                    };

                    switch (code)
                    {
                        case MDM.DAL.Queues.StandardIntegration.Electric.WorkOrders.UnplannedOrders.WorkOrderCode.EmergencySubstitution:
                            {
                                substitution = new UnplannedOrderRequestCreateEmergencySubstitution()
                                {
                                    MeterSerialNumber = installedDeviceSerialNumber,
                                    InstalledMeterType = meterType,
                                    MeterInstallationDate = hesRequest.Create.ExecutionTimestamp,
                                    RemovedMeterSerialNumber = removedDeviceSerialNumber,
                                    MeterRemovalDate = hesRequest.Create.ExecutionTimestamp,
                                    MeterRemovalCause = removalCause,
                                    RemovedMeterInventoryStatus = MDM.DAL.Queues.StandardIntegration.Electric.WorkOrders.UnplannedOrders.MeterInventoryStatusType.Dismissed,
                                    Parameters = new UnplannedOrderRequestCreateEmergencySubstitutionParameters()
                                    {
                                        DisconnectableSupply = true,
                                        ReductionFactor = "100",
                                        SupplyStatus = MDM.DAL.Queues.StandardIntegration.Electric.WorkOrders.UnplannedOrders.SupplyStatusType.Activated,
                                        BidirectionalSupply = false,
                                        Powers = new MDM.DAL.Queues.StandardIntegration.Electric.WorkOrders.UnplannedOrders.Powers()
                                        {
                                            AvailablePowerT1 = 3.3m,
                                            AvailablePowerT2 = 3.3m,
                                            AvailablePowerT3 = 3.3m,
                                            AvailablePowerT4 = 3.3m,
                                            AvailablePowerT5 = 3.3m,
                                            AvailablePowerT6 = 3.3m,
                                            EngagedPowerT1 = 3,
                                            EngagedPowerT2 = 3,
                                            EngagedPowerT3 = 3,
                                            EngagedPowerT4 = 3,
                                            EngagedPowerT5 = 3,
                                            EngagedPowerT6 = 3,
                                        },
                                        Tariffs = new MDM.DAL.Queues.StandardIntegration.Electric.WorkOrders.UnplannedOrders.Tariffs()
                                        {
                                            TariffCode = "TARIFFCODE",
                                        },
                                        Tsen = "1",
                                        CalendarCode = "CALCODE",
                                        ReadingDay = "1",
                                        ReadingMonth = "12",
                                        ReadingRecurrence = "31",
                                        BillingStartDate = DateTime.Now,
                                        BillingPeriodicity = "1",
                                        HwVersion = "1.0",
                                        FixedSwVersion = "1.0",
                                        SwVersion = "1.0",
                                    }
                                };
                            }
                            break;

                        case MDM.DAL.Queues.StandardIntegration.Electric.WorkOrders.UnplannedOrders.WorkOrderCode.EmergencyRemoval:
                            {
                                removal = new UnplannedOrderRequestCreateEmergencyRemoval()
                                {
                                    MeterRemovalDate = hesRequest.Create.ExecutionTimestamp,
                                    MeterRemovalCause = removalCause,
                                    MeterInventoryStatus = MDM.DAL.Queues.StandardIntegration.Electric.WorkOrders.UnplannedOrders.MeterInventoryStatusType.Dismissed,
                                    MeterSerialNumber = removedDeviceSerialNumber,
                                };
                            }
                            break;

                        case MDM.DAL.Queues.StandardIntegration.Electric.WorkOrders.UnplannedOrders.WorkOrderCode.EmergencyInstallation:
                            {
                                installation = new UnplannedOrderRequestCreateEmergencyInstallation()
                                {
                                    MeterSerialNumber = installedDeviceSerialNumber,
                                    InstalledMeterType = meterType,
                                    MeterInstallationDate = hesRequest.Create.ExecutionTimestamp,
                                    Parameters = new UnplannedOrderRequestCreateEmergencyInstallationParameters()
                                    {
                                        DisconnectableSupply = true,
                                        ReductionFactor = "100",
                                        SupplyStatus = MDM.DAL.Queues.StandardIntegration.Electric.WorkOrders.UnplannedOrders.SupplyStatusType.Activated,
                                        BidirectionalSupply = false,
                                        Powers = new MDM.DAL.Queues.StandardIntegration.Electric.WorkOrders.UnplannedOrders.Powers()
                                        {
                                            AvailablePowerT1 = 3.3m,
                                            AvailablePowerT2 = 3.3m,
                                            AvailablePowerT3 = 3.3m,
                                            AvailablePowerT4 = 3.3m,
                                            AvailablePowerT5 = 3.3m,
                                            AvailablePowerT6 = 3.3m,
                                            EngagedPowerT1 = 3,
                                            EngagedPowerT2 = 3,
                                            EngagedPowerT3 = 3,
                                            EngagedPowerT4 = 3,
                                            EngagedPowerT5 = 3,
                                            EngagedPowerT6 = 3,
                                        },
                                        Tariffs = new MDM.DAL.Queues.StandardIntegration.Electric.WorkOrders.UnplannedOrders.Tariffs()
                                        {
                                            TariffCode = "TARIFFCODE",
                                        },
                                        Tsen = "1",
                                        CalendarCode = "CALCODE",
                                        ReadingDay = "1",
                                        ReadingMonth = "12",
                                        ReadingRecurrence = "31",
                                        BillingStartDate = DateTime.Now,
                                        BillingPeriodicity = "1",
                                        HwVersion = "1.0",
                                        FixedSwVersion = "1.0",
                                        SwVersion = "1.0",
                                    }
                                };
                            }
                            break;
                    }

                    hesRequest.Create.Outcome = MDM.DAL.Queues.StandardIntegration.Electric.WorkOrders.UnplannedOrders.OutcomeType.Success;
                    hesRequest.Create.EmergencySubstitution = substitution;
                    hesRequest.Create.EmergencyInstallation = installation;
                    hesRequest.Create.EmergencyRemoval = removal;
                    hesRequest.Create.Readings = readings;
                }
                else
                {
                    hesRequest.Create.Outcome = MDM.DAL.Queues.StandardIntegration.Electric.WorkOrders.UnplannedOrders.OutcomeType.Failed;
                    hesRequest.Create.ErrorCode = StandardHesIntegrationV1GenericErrors.GE01Info.Item1;
                    hesRequest.Create.ErrorMessage = StandardHesIntegrationV1GenericErrors.GE01Info.Item2;
                }

                return hesRequest;
            }

            public static CustomerManagementOrderPublish BuildCustomerManagementOrderPublish(string requestId, bool result, FailureInfoV1 failureInfo, MDM.DAL.Queues.StandardIntegration.Electric.WorkOrders.CustomerManagementOrders.WorkOrderCode woCode, bool includeProgrammingParameter, string serialNumber = null, string removedSerialNumber = null, WorkForceOrderInfoV1 wfoinfo = null, string removalCause = null, uint? primaryElementRatioTransformer = null, uint? secondaryElementRatioTransformer = null, string loadProfileSamples = null)
            {
                CustomerManagementOrderPublishExecutionMeasuresReading[] readings = null;
                CustomerManagementOrderPublishExecutionMeasuresLoadProfile[] loadProfiles = null;

                if (result)
                {
                    switch (woCode)
                    {
                        case MDM.DAL.Queues.StandardIntegration.Electric.WorkOrders.CustomerManagementOrders.WorkOrderCode.Substitution:
                        case MDM.DAL.Queues.StandardIntegration.Electric.WorkOrders.CustomerManagementOrders.WorkOrderCode.Substitution1G2G:
                            {
                                readings = new CustomerManagementOrderPublishExecutionMeasuresReading[]
                                {
                                        new CustomerManagementOrderPublishExecutionMeasuresReading()
                                        {
                                            MeterSerialNumber = removedSerialNumber,
                                            PhysicalQuantity = MDM.DAL.Queues.StandardIntegration.Electric.WorkOrders.CustomerManagementOrders.PhysicalQuantityType.ImportedActiveEnergy,
                                            Timestamp = new DateTime(DateTime.Now.Year,DateTime.Now.Month,1),
                                            Type = MDM.DAL.Queues.StandardIntegration.Electric.WorkOrders.CustomerManagementOrders.ReadingType.BillingPeriod,
                                            Validity = MDM.DAL.Queues.StandardIntegration.Electric.WorkOrders.CustomerManagementOrders.ValidityType.Valid,
                                            Values = "10$10$9$8$7$6$5",
                                        },
                                        new CustomerManagementOrderPublishExecutionMeasuresReading()
                                        {
                                            MeterSerialNumber = removedSerialNumber,
                                            PhysicalQuantity = MDM.DAL.Queues.StandardIntegration.Electric.WorkOrders.CustomerManagementOrders.PhysicalQuantityType.ImportedReactiveInductiveEnergy,
                                            Timestamp = new DateTime(DateTime.Now.Year,DateTime.Now.Month,1),
                                            Type = MDM.DAL.Queues.StandardIntegration.Electric.WorkOrders.CustomerManagementOrders.ReadingType.BillingPeriod,
                                            Validity = MDM.DAL.Queues.StandardIntegration.Electric.WorkOrders.CustomerManagementOrders.ValidityType.Valid,
                                            Values = "10$10$9$8$7$6$5",
                                        },
                                        new CustomerManagementOrderPublishExecutionMeasuresReading()
                                        {
                                            MeterSerialNumber = removedSerialNumber,
                                            PhysicalQuantity = MDM.DAL.Queues.StandardIntegration.Electric.WorkOrders.CustomerManagementOrders.PhysicalQuantityType.ImportedReactiveCapacitiveEnergy,
                                            Timestamp = new DateTime(DateTime.Now.Year,DateTime.Now.Month,1),
                                            Type = MDM.DAL.Queues.StandardIntegration.Electric.WorkOrders.CustomerManagementOrders.ReadingType.BillingPeriod,
                                            Validity = MDM.DAL.Queues.StandardIntegration.Electric.WorkOrders.CustomerManagementOrders.ValidityType.Valid,
                                            Values = "10$10$9$8$7$6$5",
                                        },
                                        new CustomerManagementOrderPublishExecutionMeasuresReading()
                                        {
                                            MeterSerialNumber = serialNumber,
                                            PhysicalQuantity = MDM.DAL.Queues.StandardIntegration.Electric.WorkOrders.CustomerManagementOrders.PhysicalQuantityType.ImportedActiveEnergy,
                                            Timestamp = new DateTime(DateTime.Now.Year,DateTime.Now.Month,1),
                                            Type = MDM.DAL.Queues.StandardIntegration.Electric.WorkOrders.CustomerManagementOrders.ReadingType.BillingPeriod,
                                            Validity = MDM.DAL.Queues.StandardIntegration.Electric.WorkOrders.CustomerManagementOrders.ValidityType.Valid,
                                            Values = "0$0$0$0$0$0$0",
                                        },
                                        new CustomerManagementOrderPublishExecutionMeasuresReading()
                                        {
                                            MeterSerialNumber = serialNumber,
                                            PhysicalQuantity = MDM.DAL.Queues.StandardIntegration.Electric.WorkOrders.CustomerManagementOrders.PhysicalQuantityType.ImportedReactiveInductiveEnergy,
                                            Timestamp = new DateTime(DateTime.Now.Year,DateTime.Now.Month,1),
                                            Type = MDM.DAL.Queues.StandardIntegration.Electric.WorkOrders.CustomerManagementOrders.ReadingType.BillingPeriod,
                                            Validity = MDM.DAL.Queues.StandardIntegration.Electric.WorkOrders.CustomerManagementOrders.ValidityType.Valid,
                                            Values = "0$0$0$0$0$0$0",
                                        },
                                        new CustomerManagementOrderPublishExecutionMeasuresReading()
                                        {
                                            MeterSerialNumber = serialNumber,
                                            PhysicalQuantity = MDM.DAL.Queues.StandardIntegration.Electric.WorkOrders.CustomerManagementOrders.PhysicalQuantityType.ImportedReactiveCapacitiveEnergy,
                                            Timestamp = new DateTime(DateTime.Now.Year,DateTime.Now.Month,1),
                                            Type = MDM.DAL.Queues.StandardIntegration.Electric.WorkOrders.CustomerManagementOrders.ReadingType.BillingPeriod,
                                            Validity = MDM.DAL.Queues.StandardIntegration.Electric.WorkOrders.CustomerManagementOrders.ValidityType.Valid,
                                            Values = "0$0$0$0$0$0$0",
                                        },


                                        new CustomerManagementOrderPublishExecutionMeasuresReading()
                                        {
                                            MeterSerialNumber = removedSerialNumber,
                                            PhysicalQuantity = MDM.DAL.Queues.StandardIntegration.Electric.WorkOrders.CustomerManagementOrders.PhysicalQuantityType.ImportedActiveEnergy,
                                            Timestamp = DateTime.Now,
                                            Type = MDM.DAL.Queues.StandardIntegration.Electric.WorkOrders.CustomerManagementOrders.ReadingType.Instantaneous,
                                            Validity = MDM.DAL.Queues.StandardIntegration.Electric.WorkOrders.CustomerManagementOrders.ValidityType.Valid,
                                            Values = "10$10$9$8$7$6$5",
                                        },
                                        new CustomerManagementOrderPublishExecutionMeasuresReading()
                                        {
                                            MeterSerialNumber = removedSerialNumber,
                                            PhysicalQuantity = MDM.DAL.Queues.StandardIntegration.Electric.WorkOrders.CustomerManagementOrders.PhysicalQuantityType.ImportedReactiveInductiveEnergy,
                                           Timestamp = DateTime.Now,
                                            Type = MDM.DAL.Queues.StandardIntegration.Electric.WorkOrders.CustomerManagementOrders.ReadingType.Instantaneous,
                                            Validity = MDM.DAL.Queues.StandardIntegration.Electric.WorkOrders.CustomerManagementOrders.ValidityType.Valid,
                                            Values = "10$10$9$8$7$6$5",
                                        },
                                        new CustomerManagementOrderPublishExecutionMeasuresReading()
                                        {
                                            MeterSerialNumber = removedSerialNumber,
                                            PhysicalQuantity = MDM.DAL.Queues.StandardIntegration.Electric.WorkOrders.CustomerManagementOrders.PhysicalQuantityType.ImportedReactiveCapacitiveEnergy,
                                           Timestamp = DateTime.Now,
                                            Type = MDM.DAL.Queues.StandardIntegration.Electric.WorkOrders.CustomerManagementOrders.ReadingType.Instantaneous,
                                            Validity = MDM.DAL.Queues.StandardIntegration.Electric.WorkOrders.CustomerManagementOrders.ValidityType.Valid,
                                            Values = "10$10$9$8$7$6$5",
                                        },
                                        new CustomerManagementOrderPublishExecutionMeasuresReading()
                                        {
                                            MeterSerialNumber = serialNumber,
                                            PhysicalQuantity = MDM.DAL.Queues.StandardIntegration.Electric.WorkOrders.CustomerManagementOrders.PhysicalQuantityType.ImportedActiveEnergy,
                                           Timestamp = DateTime.Now,
                                            Type = MDM.DAL.Queues.StandardIntegration.Electric.WorkOrders.CustomerManagementOrders.ReadingType.Instantaneous,
                                            Validity = MDM.DAL.Queues.StandardIntegration.Electric.WorkOrders.CustomerManagementOrders.ValidityType.Valid,
                                            Values = "0$0$0$0$0$0$0",
                                        },
                                        new CustomerManagementOrderPublishExecutionMeasuresReading()
                                        {
                                            MeterSerialNumber = serialNumber,
                                            PhysicalQuantity = MDM.DAL.Queues.StandardIntegration.Electric.WorkOrders.CustomerManagementOrders.PhysicalQuantityType.ImportedReactiveInductiveEnergy,
                                            Timestamp = DateTime.Now,
                                            Type = MDM.DAL.Queues.StandardIntegration.Electric.WorkOrders.CustomerManagementOrders.ReadingType.Instantaneous,
                                            Validity = MDM.DAL.Queues.StandardIntegration.Electric.WorkOrders.CustomerManagementOrders.ValidityType.Valid,
                                            Values = "0$0$0$0$0$0$0",
                                        },
                                        new CustomerManagementOrderPublishExecutionMeasuresReading()
                                        {
                                            MeterSerialNumber = serialNumber,
                                            PhysicalQuantity = MDM.DAL.Queues.StandardIntegration.Electric.WorkOrders.CustomerManagementOrders.PhysicalQuantityType.ImportedReactiveCapacitiveEnergy,
                                            Timestamp = DateTime.Now,
                                            Type = MDM.DAL.Queues.StandardIntegration.Electric.WorkOrders.CustomerManagementOrders.ReadingType.Instantaneous,
                                            Validity = MDM.DAL.Queues.StandardIntegration.Electric.WorkOrders.CustomerManagementOrders.ValidityType.Valid,
                                            Values = "0$0$0$0$0$0$0",
                                        },
                                };
                            }
                            break;

                        default:
                            {
                                readings = new CustomerManagementOrderPublishExecutionMeasuresReading[]
                                {
                                        new CustomerManagementOrderPublishExecutionMeasuresReading()
                                        {
                                            MeterSerialNumber = serialNumber,
                                            PhysicalQuantity = MDM.DAL.Queues.StandardIntegration.Electric.WorkOrders.CustomerManagementOrders.PhysicalQuantityType.ImportedActiveEnergy,
                                            Timestamp = new DateTime(DateTime.Now.Year,DateTime.Now.Month,1),
                                            Type = MDM.DAL.Queues.StandardIntegration.Electric.WorkOrders.CustomerManagementOrders.ReadingType.BillingPeriod,
                                            Validity = MDM.DAL.Queues.StandardIntegration.Electric.WorkOrders.CustomerManagementOrders.ValidityType.Valid,
                                            Values = "10$10$9$8$7$6$5",
                                        },
                                        new CustomerManagementOrderPublishExecutionMeasuresReading()
                                        {
                                            MeterSerialNumber = serialNumber,
                                            PhysicalQuantity = MDM.DAL.Queues.StandardIntegration.Electric.WorkOrders.CustomerManagementOrders.PhysicalQuantityType.ImportedReactiveInductiveEnergy,
                                            Timestamp = new DateTime(DateTime.Now.Year,DateTime.Now.Month,1),
                                            Type = MDM.DAL.Queues.StandardIntegration.Electric.WorkOrders.CustomerManagementOrders.ReadingType.BillingPeriod,
                                            Validity = MDM.DAL.Queues.StandardIntegration.Electric.WorkOrders.CustomerManagementOrders.ValidityType.Valid,
                                            Values = "10$10$9$8$7$6$5",
                                        },
                                        new CustomerManagementOrderPublishExecutionMeasuresReading()
                                        {
                                            MeterSerialNumber = serialNumber,
                                            PhysicalQuantity = MDM.DAL.Queues.StandardIntegration.Electric.WorkOrders.CustomerManagementOrders.PhysicalQuantityType.ImportedReactiveCapacitiveEnergy,
                                            Timestamp = new DateTime(DateTime.Now.Year,DateTime.Now.Month,1),
                                            Type = MDM.DAL.Queues.StandardIntegration.Electric.WorkOrders.CustomerManagementOrders.ReadingType.BillingPeriod,
                                            Validity = MDM.DAL.Queues.StandardIntegration.Electric.WorkOrders.CustomerManagementOrders.ValidityType.Valid,
                                            Values = "10$10$9$8$7$6$5",
                                        },

                                         new CustomerManagementOrderPublishExecutionMeasuresReading()
                                         {
                                             MeterSerialNumber = serialNumber,
                                             PhysicalQuantity = MDM.DAL.Queues.StandardIntegration.Electric.WorkOrders.CustomerManagementOrders.PhysicalQuantityType.ImportedActiveEnergy,
                                             Timestamp = DateTime.Now,
                                             Type = MDM.DAL.Queues.StandardIntegration.Electric.WorkOrders.CustomerManagementOrders.ReadingType.Instantaneous,
                                             Validity = MDM.DAL.Queues.StandardIntegration.Electric.WorkOrders.CustomerManagementOrders.ValidityType.Valid,
                                             Values = "10$10$9$8$7$6$5",
                                         },
                                         new CustomerManagementOrderPublishExecutionMeasuresReading()
                                         {
                                             MeterSerialNumber = serialNumber,
                                             PhysicalQuantity = MDM.DAL.Queues.StandardIntegration.Electric.WorkOrders.CustomerManagementOrders.PhysicalQuantityType.ImportedReactiveInductiveEnergy,
                                             Timestamp = DateTime.Now,
                                             Type = MDM.DAL.Queues.StandardIntegration.Electric.WorkOrders.CustomerManagementOrders.ReadingType.Instantaneous,
                                             Validity = MDM.DAL.Queues.StandardIntegration.Electric.WorkOrders.CustomerManagementOrders.ValidityType.Valid,
                                             Values = "10$10$9$8$7$6$5",
                                         },
                                         new CustomerManagementOrderPublishExecutionMeasuresReading()
                                         {
                                             MeterSerialNumber = serialNumber,
                                             PhysicalQuantity = MDM.DAL.Queues.StandardIntegration.Electric.WorkOrders.CustomerManagementOrders.PhysicalQuantityType.ImportedReactiveCapacitiveEnergy,
                                            Timestamp = DateTime.Now,
                                             Type = MDM.DAL.Queues.StandardIntegration.Electric.WorkOrders.CustomerManagementOrders.ReadingType.Instantaneous,
                                             Validity = MDM.DAL.Queues.StandardIntegration.Electric.WorkOrders.CustomerManagementOrders.ValidityType.Valid,
                                             Values = "10$10$9$8$7$6$5",
                                         },
                                };

                                if (loadProfileSamples != null)
                                {
                                    loadProfiles = new CustomerManagementOrderPublishExecutionMeasuresLoadProfile[]
                                        {
                                            new CustomerManagementOrderPublishExecutionMeasuresLoadProfile()
                                            {
                                                MeterSerialNumber = serialNumber,
                                                Date = DateTime.Now,
                                                PhysicalQuantity = MDM.DAL.Queues.StandardIntegration.Electric.WorkOrders.CustomerManagementOrders.PhysicalQuantityType.ImportedActiveEnergy,
                                                Samples = loadProfileSamples,
                                                SamplingFrequency = "15",
                                            },
                                            new CustomerManagementOrderPublishExecutionMeasuresLoadProfile()
                                            {
                                                MeterSerialNumber = serialNumber,
                                                Date = DateTime.Now,
                                                PhysicalQuantity = MDM.DAL.Queues.StandardIntegration.Electric.WorkOrders.CustomerManagementOrders.PhysicalQuantityType.ExportedActiveEnergy,
                                                Samples = loadProfileSamples,
                                                SamplingFrequency = "15",
                                            },
                                            new CustomerManagementOrderPublishExecutionMeasuresLoadProfile()
                                            {
                                                MeterSerialNumber = serialNumber,
                                                Date = DateTime.Now,
                                                PhysicalQuantity = MDM.DAL.Queues.StandardIntegration.Electric.WorkOrders.CustomerManagementOrders.PhysicalQuantityType.ImportedReactiveInductiveEnergy,
                                                Samples = loadProfileSamples,
                                                SamplingFrequency = "15",
                                            },
                                        };
                                }
                            }
                            break;
                    }
                };

                var publish = new CustomerManagementOrderPublish()
                {
                    Outcome = result ? MDM.DAL.Queues.StandardIntegration.Electric.WorkOrders.CustomerManagementOrders.OutcomeType.Success : MDM.DAL.Queues.StandardIntegration.Electric.WorkOrders.CustomerManagementOrders.OutcomeType.Failed,
                    RequestId = requestId,
                    MessageId = Guid.NewGuid().ToString(),
                    MessageTimestamp = DateTime.Now,
                    ErrorCode = failureInfo?.Code,
                    ErrorMessage = failureInfo?.Message,
                    Execution = new CustomerManagementOrderPublishExecution()
                    {
                        ExecutionMode = MDM.DAL.Queues.StandardIntegration.Electric.WorkOrders.CustomerManagementOrders.ExecutionModeType.WorkForce,
                        ExecutionTimestamp = DateTime.Now,
                        Measures = new CustomerManagementOrderPublishExecutionMeasures()
                        {
                            Readings = readings,
                            LoadProfiles = loadProfiles
                        },
                        MeterSerialNumber = serialNumber,
                        RemovedMeterSerialNumber = removedSerialNumber,
                        RemovedMeterInventoryStatusSpecified = !removedSerialNumber.IsNullOrEmpty(),
                        RemovedMeterInventoryStatus = MDM.DAL.Queues.StandardIntegration.Electric.WorkOrders.CustomerManagementOrders.MeterInventoryStatusType.Verification,
                        MeterRemovalCause = removalCause.IfNullOrEmpty(() => "C01"),
                        Attachments = new CustomerManagementOrderPublishExecutionAttachment[]
                        {
                            new CustomerManagementOrderPublishExecutionAttachment()
                            {
                                FileName = "filename000001.jpg",
                                Id = "00000001",
                                Type = MDM.DAL.Queues.StandardIntegration.Electric.WorkOrders.CustomerManagementOrders.AttachmentType.Image
                            },
                            new CustomerManagementOrderPublishExecutionAttachment()
                            {
                                FileName = "filename000002.jpg",
                                Id = "00000002",
                                Type = MDM.DAL.Queues.StandardIntegration.Electric.WorkOrders.CustomerManagementOrders.AttachmentType.Image
                            }
                        },
                    },
                    WorkOrderInfo = new CustomerManagementOrderPublishWorkOrderInfo()
                    {
                        ExternalId = requestId,
                        SupplyPointCode = "432390423",
                        WorkOrderCode = woCode,
                    },
                };

                if (wfoinfo != null)
                {
                    publish.Execution.WorkForceInfo = new CustomerManagementOrderPublishExecutionWorkForceInfo()
                    {
                        AppointmentDate = wfoinfo.AppointmentDate ?? DateTime.Now,
                        AppointmentDateSpecified = true,
                        CustomerAttending = true,
                        CustomerAttendingSpecified = true,
                        OperationalUnitId = wfoinfo.OperationalUnitExternalId,
                        OperatorExecutionNotes = wfoinfo.Notes,
                        OperatorId = wfoinfo.OperatorExternalId,
                    };
                }                

                if (result && includeProgrammingParameter)
                {
                    publish.Execution.Parameters = new CustomerManagementOrderPublishExecutionParameters();
                    publish.Execution.Parameters.DisconnectableSupply = false;
                    publish.Execution.Parameters.ReductionFactor = "100";
                    publish.Execution.Parameters.SupplyStatus = MDM.DAL.Queues.StandardIntegration.Electric.WorkOrders.CustomerManagementOrders.SupplyStatusType.Activated;
                    publish.Execution.Parameters.BidirectionalSupply = false;
                    publish.Execution.Parameters.Tsen = "1";
                    publish.Execution.Parameters.BillingEndDatePrevious = DateTime.Today;

                    if (primaryElementRatioTransformer != null || secondaryElementRatioTransformer != null)
                    {
                        if (primaryElementRatioTransformer != null)
                        {
                            publish.Execution.Parameters.PrimaryElementRatioTransformer = primaryElementRatioTransformer.Value;
                            publish.Execution.Parameters.PrimaryElementRatioTransformerSpecified = true;
                        }

                        if (secondaryElementRatioTransformer != null)
                        {
                            publish.Execution.Parameters.SecondaryElementRatioTransformer = secondaryElementRatioTransformer.Value;
                            publish.Execution.Parameters.SecondaryElementRatioTransformerSpecified = true;
                        }
                    }
                }

                return publish;
            }

            public static string BuildReadingOrderResponseRawValue(string requestId, bool result, FailureInfoV1 failureInfo = null, string companyCode = null)
            {
                var response = new ReadingOrderResponse()
                {
                    CompanyCode = companyCode,
                    Outcome = result ? MDM.DAL.Queues.StandardIntegration.Electric.WorkOrders.ReadingOrders.OutcomeType.Success : MDM.DAL.Queues.StandardIntegration.Electric.WorkOrders.ReadingOrders.OutcomeType.Failed,
                    RequestId = requestId,
                    MessageId = Guid.NewGuid().ToString(),
                    MessageTimestamp = DateTime.Now,
                    ErrorCode = failureInfo?.Code,
                    ErrorMessage = failureInfo?.Message,
                };

                return response.SerializeAsXml(Encoding.UTF8);
            }

            public static ReadingOrderPublish BuildReadingOrderPublish(string requestId, bool result, string serialNumber, string supplyPointCode, FailureInfoV1 failureInfo = null)
            {
                ReadingOrderPublishExecutionReading[] readings = null;
                ReadingOrderPublishExecution execution = null;

                if (result)
                {
                    readings = new ReadingOrderPublishExecutionReading[]
                    {
                        new ReadingOrderPublishExecutionReading()
                        {
                             PhysicalQuantity = MDM.DAL.Queues.StandardIntegration.Electric.WorkOrders.ReadingOrders.PhysicalQuantityType.ImportedActiveEnergy,
                             Timestamp = new DateTime(DateTime.Now.Year,DateTime.Now.Month,1),
                             Validity = MDM.DAL.Queues.StandardIntegration.Electric.WorkOrders.ReadingOrders.ValidityType.Valid,
                             Values = "10$10$9$8$7$6$5",
                        },
                        new ReadingOrderPublishExecutionReading()
                        {
                            PhysicalQuantity = MDM.DAL.Queues.StandardIntegration.Electric.WorkOrders.ReadingOrders.PhysicalQuantityType.ImportedReactiveCapacitiveEnergy,
                            Timestamp = new DateTime(DateTime.Now.Year,DateTime.Now.Month,1),
                            Validity = MDM.DAL.Queues.StandardIntegration.Electric.WorkOrders.ReadingOrders.ValidityType.Valid,
                            Values = "10$10$9$8$7$6$5",
                        },
                        new ReadingOrderPublishExecutionReading()
                        {
                            PhysicalQuantity = MDM.DAL.Queues.StandardIntegration.Electric.WorkOrders.ReadingOrders.PhysicalQuantityType.ImportedReactiveInductiveEnergy,
                            Timestamp = new DateTime(DateTime.Now.Year,DateTime.Now.Month,1),
                            Validity = MDM.DAL.Queues.StandardIntegration.Electric.WorkOrders.ReadingOrders.ValidityType.Valid,
                            Values = "10$10$9$8$7$6$5",
                        },
                         new ReadingOrderPublishExecutionReading()
                         {
                             PhysicalQuantity = MDM.DAL.Queues.StandardIntegration.Electric.WorkOrders.ReadingOrders.PhysicalQuantityType.ImportedActivePeakPower,
                             Timestamp = new DateTime(DateTime.Now.Year,DateTime.Now.Month,1),
                             Validity = MDM.DAL.Queues.StandardIntegration.Electric.WorkOrders.ReadingOrders.ValidityType.Valid,
                             Values = "10$10$9$8$7$6$5",
                         },
                    };

                    execution = new ReadingOrderPublishExecution
                    {
                        ExecutionTimestamp = DateTime.Now,
                        Readings = readings,
                        ExecutionMode = MDM.DAL.Queues.StandardIntegration.Electric.WorkOrders.ReadingOrders.ExecutionModeType.Remote,
                    };
                };

                var publish = new ReadingOrderPublish()
                {
                    Outcome = result ? MDM.DAL.Queues.StandardIntegration.Electric.WorkOrders.ReadingOrders.OutcomeType.Success : MDM.DAL.Queues.StandardIntegration.Electric.WorkOrders.ReadingOrders.OutcomeType.Failed,
                    RequestId = requestId,
                    MessageId = Guid.NewGuid().ToString(),
                    MessageTimestamp = DateTime.Now,
                    ErrorCode = failureInfo?.Code,
                    ErrorMessage = failureInfo?.Message,
                    ReadingOrderInfo = new ReadingOrderPublishReadingOrderInfo()
                    {
                        MeterSerialNumber = serialNumber,
                        ReadingPeriod = ReadingPeriodType.LastBillingPeriod,
                        SupplyPointCode = supplyPointCode,
                    },
                    Execution = execution,
                };

                return publish;
            }

            public static string BuildSupplyPointResponseRawValue(string requestId, bool result, FailureInfoV1 failureInfo = null, string companyCode = null)
            {
                var response = new SupplyPointResponse()
                {
                    CompanyCode = companyCode,
                    Outcome = result ? MDM.DAL.Queues.StandardIntegration.Electric.Masterfiles.SupplyPoints.OutcomeType.Success : MDM.DAL.Queues.StandardIntegration.Electric.Masterfiles.SupplyPoints.OutcomeType.Failed,
                    RequestId = requestId,
                    MessageId = Guid.NewGuid().ToString(),
                    MessageTimestamp = DateTime.Now,
                    ErrorCode = failureInfo?.Code,
                    ErrorMessage = failureInfo?.Message,
                };

                return response.SerializeAsXml(Encoding.UTF8);
            }

            public static string BuildMeterResponseRawValue(string requestId, bool result, FailureInfoV1 failureInfo = null, string companyCode = null)
            {
                var response = new MeterResponse()
                {
                    CompanyCode = companyCode,
                    Outcome = result ? MDM.DAL.Queues.StandardIntegration.Electric.Masterfiles.Meters.OutcomeType.Success : MDM.DAL.Queues.StandardIntegration.Electric.Masterfiles.Meters.OutcomeType.Failed,
                    RequestId = requestId,
                    MessageId = Guid.NewGuid().ToString(),
                    MessageTimestamp = DateTime.Now,
                    ErrorCode = failureInfo?.Code,
                    ErrorMessage = failureInfo?.Message,
                };

                return response.SerializeAsXml(Encoding.UTF8);
            }

            public static string BuildSupplyPointMeterInventoryResponseRawValue(string requestId, bool result, FailureInfoV1 failureInfo = null, string companyCode = null)
            {
                var response = new SupplyPointMeterInventoryResponse()
                {
                    CompanyCode = companyCode,
                    Outcome = result ? MDM.DAL.Queues.StandardIntegration.Electric.Masterfiles.SupplyPointMeterInventory.OutcomeType.Success : MDM.DAL.Queues.StandardIntegration.Electric.Masterfiles.SupplyPointMeterInventory.OutcomeType.Failed,
                    RequestId = requestId,
                    MessageId = Guid.NewGuid().ToString(),
                    MessageTimestamp = DateTime.Now,
                    ErrorCode = failureInfo?.Code,
                    ErrorMessage = failureInfo?.Message,
                };

                return response.SerializeAsXml(Encoding.UTF8);
            }

            public static string BuildOperatorResponseRawValue(string requestId, bool result, FailureInfoV1 failureInfo = null, string companyCode = null)
            {
                var response = new OperatorResponse()
                {
                    CompanyCode = companyCode,
                    Outcome = result ? MDM.DAL.Queues.StandardIntegration.Electric.Masterfiles.Operators.OutcomeType.Success : MDM.DAL.Queues.StandardIntegration.Electric.Masterfiles.Operators.OutcomeType.Failed,
                    RequestId = requestId,
                    MessageId = Guid.NewGuid().ToString(),
                    MessageTimestamp = DateTime.Now,
                    ErrorCode = failureInfo?.Code,
                    ErrorMessage = failureInfo?.Message,
                };

                return response.SerializeAsXml(Encoding.UTF8);
            }

            public static string BuildOperationalUnitResponseRawValue(string requestId, bool result, FailureInfoV1 failureInfo = null, string companyCode = null)
            {
                var response = new OperationalUnitResponse()
                {
                    CompanyCode = companyCode,
                    Outcome = result ? MDM.DAL.Queues.StandardIntegration.Electric.Masterfiles.OperationalUnits.OutcomeType.Success : MDM.DAL.Queues.StandardIntegration.Electric.Masterfiles.OperationalUnits.OutcomeType.Failed,
                    RequestId = requestId,
                    MessageId = Guid.NewGuid().ToString(),
                    MessageTimestamp = DateTime.Now,
                    ErrorCode = failureInfo?.Code,
                    ErrorMessage = failureInfo?.Message,
                };

                return response.SerializeAsXml(Encoding.UTF8);
            }

            public static string BuildLowVoltageNetworkInventoryResponseRawValue(string requestId, bool result, FailureInfoV1 failureInfo = null, string companyCode = null)
            {
                var response = new LowVoltageNetworkInventoryResponse()
                {
                    CompanyCode = companyCode,
                    Outcome = result ? MDM.DAL.Queues.StandardIntegration.Electric.LowVoltageNetwork.Inventory.OutcomeType.Success : MDM.DAL.Queues.StandardIntegration.Electric.LowVoltageNetwork.Inventory.OutcomeType.Failed,
                    RequestId = requestId,
                    MessageId = Guid.NewGuid().ToString(),
                    MessageTimestamp = DateTime.Now,
                    ErrorCode = failureInfo?.Code,
                    ErrorMessage = failureInfo?.Message,
                };

                return response.SerializeAsXml(Encoding.UTF8);
            }
        }
    }
}