using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.CrossPlatform.Core.Abstractions.Security;
using Terranova.EIP.Model.BusinessObject;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.AlarmSettings;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Commands;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Commands.Hes;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Companies;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.DeviceFirmware;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.ErpNotifications;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.QuarterHour;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.SupplyPointMeterNotifications;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.TammMobile.Licenses;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkOrders;
using Terranova.EIP.Plugin.MDM.BL.Services.V1.AlarmSettings;
using Terranova.EIP.Plugin.MDM.BL.Services.V1.Commands;
using Terranova.EIP.Plugin.MDM.BL.Services.V1.DeviceCommunication;
using Terranova.EIP.Plugin.MDM.BL.Services.V1.DeviceData;
using Terranova.EIP.Plugin.MDM.BL.Services.V1.DeviceFirmware;
using Terranova.EIP.Plugin.MDM.BL.Services.V1.ErpNotifications;
using Terranova.EIP.Plugin.MDM.BL.Services.V1.Readings;
using Terranova.EIP.Plugin.MDM.BL.Services.V1.SupplyPointMeterNotifications;
using Terranova.EIP.Plugin.MDM.BL.Services.V1.TammMobile.Licenses;
using Terranova.EIP.Plugin.MDM.BL.Services.V1.WorkOrders;
using Terranova.EIP.Plugin.MDM.DAL.ORM.SINFO;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.Attachments;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.Commands;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.Companies;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.CompanySetting;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.DeviceCommunication;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.DeviceData;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.DeviceFirmware;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.EnelTwoBeat;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.ErpNotifications;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.FileStorage;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.HesPlugin;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.HesProtocols;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.LoadProfiles;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.MdmMMeasures;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.Readings;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.StandardHesIntegration;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.SupplyPointMeter2GEnabling;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.SupplyPointMeterCommissioning;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.SupplyPointMeters;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.SupplyPoints;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.SwModulesActivations;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.SwSettings;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.TammMobile.Licenses;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.TammMobile.WorkOrders;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.TerranovaReadings;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.TerranovaWorkForce;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.WarehouseDevices;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.WarehouseMeters;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.WorkForceOrders;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.WorkOrderLogs;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.WorkOrders;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.WorkOrders.Massive;
using Terranova.EIP.Plugin.MDM.DAL.WebApiClients.TerranovaReadings;
using Terranova.EIP.Plugin.MDM.DAL.WebApiClients.TerranovaWorkForce;
using Terranova.EIP.Plugin.MDM.VirtualServices;
using Terranova.WebApi.Query.V1;

namespace Terranova.EIP.Plugin.MDM
{
    public partial class EIPScheduler : Model.SchedulerPluginFunction
    {
        [SchedulerMethod]
        [Obsolete("Use the latest version")]
        public void WorkOrders_ApplyMassiveWorkOrdersUpdateProceduresV1(int maxItemsPerIteration)
        {
            try
            {
                using (var uow = BuildUnitOfWork())
                {
                    IWorkOrderV1Service workOrderService = BuildWorkOrderService(uow);

                    workOrderService.ApplyMassiveWorkOrdersUpdateProceduresAsync(maxItemsPerIteration, 1000, CancellationToken)
                        .Wait();
                }
            }
            catch (Exception ex)
            {
                TrnLogger.Instance.WriteError(ex);
                throw;
            }
        }

        [SchedulerMethod]
        [Obsolete("Use the latest version")]
        public void WorkOrders_NotifyOutcomeToErpV1()
        {
            try
            {
                using (var uow = BuildUnitOfWork())
                {
                    IWorkOrderV1Service workOrderService = BuildWorkOrderService(uow);

                    workOrderService.NotifyOutcomeToRetiEnergiaAsync(1000, 1000, CancellationToken)
                                        .Wait();
                }
            }
            catch (Exception ex)
            {
                TrnLogger.Instance.WriteError(ex);
                throw;
            }
        }

        [SchedulerMethod]
        [Obsolete("Use WorkOrders_ApplyMassiveWorkOrdersUpdateProceduresV2 scheduler")]
        public void WorkOrders_UnlockToBeNotified(int maxItemsPerIteration)
        {
            try
            {
                using (var uow = BuildUnitOfWork())
                {
                    IWorkOrderV1Service workOrderService = BuildWorkOrderService(uow);

                    workOrderService.ApplyMassiveWorkOrdersUpdateProceduresAsync(maxItemsPerIteration, 1000, CancellationToken)
                        .Wait();
                }
            }
            catch (Exception ex)
            {
                TrnLogger.Instance.WriteError(ex);
                throw;
            }
        }

        [SchedulerMethod]
        [Obsolete("Use WorkOrders_ProcessExpiredV1 scheduler")]
        public void WorkOrders_CheckExpired()
        {
            try
            {
                using (var uow = BuildUnitOfWork())
                {
                    IWorkOrderV1Service workOrderService = BuildWorkOrderService(uow);

                    workOrderService.ApplyStrategyForExpiredWorkOrdersAsync(1000, 1000, CancellationToken)
                        .Wait();
                }
            }
            catch (Exception ex)
            {
                TrnLogger.Instance.WriteError(ex);
                throw;
            }
        }

        [SchedulerMethod]
        [Obsolete("Replace with Virtual Service DeviceDiagnostic")]
        public void DataImport_DeviceDataV1(int maxItemsPerIteration, int maxIterations)
        {
            try
            {
                using (var uow = BuildUnitOfWork())
                {
                    var repoBuff = new DeviceRawDataV1DbRepository() { UnitOfWork = uow };
                    var repo = new DeviceDataV1DbRepository() { UnitOfWork = uow };
                    var wacTerranovaReadings = new TerranovaReadingsV1WebApiClient();
                    var repoTerranovaReadings = new TerranovaReadingsV1Repository(wacTerranovaReadings);
                    var wacTerranovaWorkForce = new TerranovaWorkForceV1WebApiClient();
                    var repoTerranovaWorkForce = new TerranovaWorkForceV1Repository(wacTerranovaWorkForce);

                    var service = new DeviceDataV1Service(repo, repoBuff, repoTerranovaReadings, repoTerranovaWorkForce) { UnitOfWork = uow };

                    service.ImportNewItemsAsync(maxItemsPerIteration, maxIterations, CancellationToken)
                        .Wait();
                }
            }
            catch (Exception ex)
            {
                TrnLogger.Instance.WriteError(ex);
                throw;
            }
        }

        [SchedulerMethod]
        [Obsolete("Replace with Virtual Service DeviceDiagnostic")]
        public void DataImport_DeviceCommunicationSessionStatisticsV1(int maxItemsPerIteration, int maxIterations)
        {
            try
            {
                using (var uow = BuildUnitOfWork())
                {
                    var repoBuff = new DeviceCommunicationSessionStatisticsRawDataV1DbRepository() { UnitOfWork = uow };
                    var repositoryProcessing = new DeviceCommunicationSessionStatisticsProcessingDataV1Repository() { UnitOfWork = uow };
                    var repo = new DeviceCommunicationSessionStatisticsV1DbRepository() { UnitOfWork = uow };
                    var repositoryWarehouse = new WarehouseDeviceV1DbRepository() { UnitOfWork = uow };
                    var repoPlugin = new HesPluginV1DbRepository() { UnitOfWork = uow };
                    var hesFactory = new HesCommandFactoryV1();

                    var service = new DeviceCommunicationSessionStatisticsV1Service(repo, repoBuff, repositoryProcessing, repositoryWarehouse, repoPlugin, hesFactory)
                    { UnitOfWork = uow };

                    service.ImportNewItemsAsync(maxItemsPerIteration, maxIterations, CancellationToken)
                        .Wait();
                }
            }
            catch (Exception ex)
            {
                TrnLogger.Instance.WriteError(ex);
                throw;
            }
        }

        [SchedulerMethod]
        [Obsolete("Replace with Virtual Service MeasurementsVirtualService")]
        public void DataImport_Readings()
        {
            try
            {
                using (var uow = BuildUnitOfWork())
                {
                    var repoReadings = new ReadingV1DbRepository() { UnitOfWork = uow };
                    var repoBufReadings = new ReadingRawDataV1DBRepository() { UnitOfWork = uow };
                    var repoExportReadings = new ReadingExportV1DbRepository() { UnitOfWork = uow };
                    var repoUnknownExportReadings = new UnknownReadingExportV1DbRepository() { UnitOfWork = uow };

                    ReadingV1Service servBufReading = new ReadingV1Service(repoReadings, repoBufReadings, repoExportReadings, repoUnknownExportReadings) { UnitOfWork = uow };

                    servBufReading.ImportNewItemsAsync(MdmConstants.DefaultMaxItemsPerIteration, MdmConstants.DefaultMaxIterations, new CancellationToken())
                        .Wait();
                }
            }
            catch (Exception ex)
            {
                TrnLogger.Instance.WriteError(ex);
                throw;
            }
        }

        [SchedulerMethod]
        [Obsolete("Replace with Virtual Service MeasurementsVirtualService")]
        public void DataImport_QuarterlyHourLoadProfiles()
        {
            try
            {
                throw new NotSupportedException("DataImport_QuarterlyHourLoadProfiles not implemented, use Virtual service");
            }
            catch (Exception ex)
            {
                TrnLogger.Instance.WriteError(ex);
                throw;
            }
        }

        [SchedulerMethod]
        [Obsolete("Replace with Virtual Service McdmIntegrationVirtualService")]
        public void QuarterlyHourLoadProfiles_WorkFlowManagerV1_SendToValidationAndReconstructionModule(int maxItemsPerIteration, int maxIterations)
        {
            try
            {
                throw new NotSupportedException("QuarterlyHourLoadProfiles_WorkFlowManagerV1_SendToValidationAndReconstructionModule not implemented, use Virtual service");
            }
            catch (Exception ex)
            {
                TrnLogger.Instance.WriteError(ex);
                throw;
            }
        }

        [SchedulerMethod]
        [Obsolete("Replace with Virtual Service TammMobileVirtualService")]
        public void TammMobile_LicenseManagerV1(int maxItemsPerIteration, int maxIterations)
        {
            try
            {
                using (var uow = BuildUnitOfWork())
                {
                    ITammMobileLicenseV1Service tammMobileLicenseService = BuildTammMobileLicenseV1Service(uow);

                    tammMobileLicenseService.LicenseManagerAsync(maxItemsPerIteration, maxIterations, CancellationToken)
                        .Wait();
                }
            }
            catch (Exception ex)
            {
                TrnLogger.Instance.WriteError(ex);
                throw;
            }
        }

        [SchedulerMethod]
        [Obsolete("Replace with Virtual Service TammMobileVirtualService")]
        public void WorkForceOrders_WorkFlowManagerV1(int maxItemsPerIteration)
        {
            try
            {
                using (var uow = BuildUnitOfWork())
                {
                    IWorkOrderV1Service workOrderService = BuildWorkOrderService(uow);

                    workOrderService.WorkForceOrdersWorkFlowManagerAsync(maxItemsPerIteration, CancellationToken)
                        .Wait();
                }
            }
            catch (Exception ex)
            {
                TrnLogger.Instance.WriteError(ex);
                throw;
            }
        }

        [SchedulerMethod]
        [Obsolete("Replace with Virtual Service TelemanagementVirtualService")]
        public void WorkOrders_ValidateAndProcessIncomingRequestsV1(int maxItemsPerIteration, int maxIterations)
        {
            try
            {
                using (var uow = BuildUnitOfWork())
                {
                    IWorkOrderV1Service workOrderService = BuildWorkOrderService(uow);

                    workOrderService.ObsoleteValidateAndProcessIncomingRequestsAsync(maxItemsPerIteration, maxIterations, CancellationToken)
                        .Wait();
                }
            }
            catch (Exception ex)
            {
                TrnLogger.Instance.WriteError(ex);
                throw;
            }
        }

        [SchedulerMethod]
        [Obsolete("Replace with Virtual Service TelemanagementVirtualService")]
        public void WorkOrders_WorkFlowManagerV2(int maxItemsPerIteration, int maxIterations)
        {
            try
            {
                using (var uow = BuildUnitOfWork())
                {
                    IWorkOrderV1Service workOrderService = BuildWorkOrderService(uow);

                    workOrderService.WorkFlowManagerAsync(maxItemsPerIteration, maxIterations, CancellationToken)
                        .Wait();
                }
            }
            catch (Exception ex)
            {
                TrnLogger.Instance.WriteError(ex);
                throw;
            }
        }

        [SchedulerMethod]
        [Obsolete("Replace with Virtual Service TelemanagementVirtualService")]
        public void WorkOrders_ProcessExpiredV1(int maxItemsPerIteration, int maxIterations)
        {
            try
            {
                using (var uow = BuildUnitOfWork())
                {
                    IWorkOrderV1Service workOrderService = BuildWorkOrderService(uow);

                    workOrderService.ApplyStrategyForExpiredWorkOrdersAsync(maxItemsPerIteration, maxIterations, CancellationToken)
                        .Wait();
                }
            }
            catch (Exception ex)
            {
                TrnLogger.Instance.WriteError(ex);
                throw;
            }
        }

        [SchedulerMethod]
        [Obsolete("Replace with Virtual Service TelemanagementVirtualService")]
        public void WorkOrders_ApplyMassiveWorkOrdersUpdateProceduresV2(int maxItemsPerIteration, int maxIterations)
        {
            try
            {
                using (var uow = BuildUnitOfWork())
                {
                    IWorkOrderV1Service workOrderService = BuildWorkOrderService(uow);

                    workOrderService.ApplyMassiveWorkOrdersUpdateProceduresAsync(maxItemsPerIteration, maxIterations, CancellationToken)
                        .Wait();
                }
            }
            catch (Exception ex)
            {
                TrnLogger.Instance.WriteError(ex);
                throw;
            }
        }

        [SchedulerMethod]
        [Obsolete("Replace with Virtual Service TelemanagementVirtualService")]
        public async Task WorkOrders_ImportBufferedCommandsAsync()
        {
            try
            {
                using (var uow = BuildUnitOfWork())
                {
                    IWorkOrderV1Service workOrderService = BuildWorkOrderService(uow);

                    await workOrderService.ImportCommandsRawDataAsync(MdmConstants.DefaultMaxItemsPerIteration, MdmConstants.DefaultMaxIterations, CancellationToken)
                            .ConfigureAwait(false);
                }
            }
            catch (Exception ex)
            {
                TrnLogger.Instance.WriteError(ex);
                throw;
            }
        }

        [SchedulerMethod]
        [Obsolete("Replace with Virtual Service TelemanagementVirtualService")]
        public async Task WorkOrders_ImportBufferedCommandsAsync(int maxItemsPerIteration, int maxIterations)
        {
            try
            {
                using (var uow = BuildUnitOfWork())
                {
                    IWorkOrderV1Service workOrderService = BuildWorkOrderService(uow);

                    await workOrderService.ImportCommandsRawDataAsync(maxItemsPerIteration, maxIterations, CancellationToken);
                }
            }
            catch (Exception ex)
            {
                TrnLogger.Instance.WriteError(ex);
                throw;
            }
        }

        [SchedulerMethod]
        [Obsolete("Replace with Virtual Service TelemanagementVirtualService")]
        public void Commands_ProcessStandAloneCommandsV1(int maxItemsPerIteration, int maxIterations)
        {
            try
            {
                using (var uow = BuildCommandV1UnitOfWork())
                {
                    var commandService = BuildCommandV1Service(uow);

                    commandService.ProcessStandAloneCommandsV1Async(maxItemsPerIteration, maxIterations, CancellationToken)
                        .Wait();
                }
            }
            catch (Exception ex)
            {
                TrnLogger.Instance.WriteError(ex);
                throw;
            }
        }

        [SchedulerMethod]
        [Obsolete("Replace with Virtual Service RetiEnergiaVirtualService")]
        public void Commands_NotifyStandAloneCommandsOutcomeToErpV1(int maxItemsPerIteration, int maxIterations)
        {
            try
            {
                using (var uow = BuildCommandV1UnitOfWork())
                {
                    var commandService = BuildCommandV1Service(uow);

                    commandService.NotifyStandAloneCommandsOutcomeToRetiEnergiaV1Async(maxItemsPerIteration, maxIterations, CancellationToken)
                                    .Wait();
                }
            }
            catch (Exception ex)
            {
                TrnLogger.Instance.WriteError(ex);
                throw;
            }
        }

        [SchedulerMethod]
        [Obsolete("Replace with Virtual Service RetiEnergiaVirtualService")]
        public void WorkOrders_NotifyOutcomeToErpV2(int maxItemsPerIteration, int maxIterations)
        {
            try
            {
                using (var uow = BuildUnitOfWork())
                {
                    IWorkOrderV1Service workOrderService = BuildWorkOrderService(uow);

                    workOrderService.NotifyOutcomeToRetiEnergiaAsync(maxItemsPerIteration, maxIterations, CancellationToken)
                                        .Wait();
                }
            }
            catch (Exception ex)
            {
                TrnLogger.Instance.WriteError(ex);
                throw;
            }
        }

        [SchedulerMethod]
        [Obsolete("Replace with Virtual Service RetiEnergiaVirtualService")]
        public void SupplyPointMeters_ApplyCommissioningAlghorithmAndNotifyToErpV1(int maxItemsPerIteration, int maxIterations)
        {
            try
            {
                using (var uow = BuildUnitOfWork())
                {
                    var service = BuildSupplyPointMeterNotificationsService(uow);

                    service.ApplyCommissioningAlghorithmAndNotifyToErpAsync(maxItemsPerIteration, maxIterations, CancellationToken)
                            .Wait();
                }
            }
            catch (Exception ex)
            {
                TrnLogger.Instance.WriteError(ex);
                throw;
            }
        }

        [SchedulerMethod]
        [Obsolete("Replace with Virtual Service RetiEnergiaVirtualService")]
        public void SupplyPointMeters_Apply2GEnablingAlghorithmAndNotifyToErpV1(int maxItemsPerIteration, int maxIterations)
        {
            try
            {
                using (var uow = BuildUnitOfWork())
                {
                    var service = BuildSupplyPointMeterNotificationsService(uow);

                    service.Apply2GEnablingAlghorithmAndNotifyToErpAsync(maxItemsPerIteration, maxIterations, CancellationToken)
                            .Wait();
                }
            }
            catch (Exception ex)
            {
                TrnLogger.Instance.WriteError(ex);
                throw;
            }
        }

        [SchedulerMethod]
        [Obsolete("Replace with Virtual Service RetiEnergiaVirtualService")]
        public void DataExport_SendQuarterHourLoadProfileToErpV1(int maxItemsPerIteration, int maxIterations, uint monthsBackward)
        {
            try
            {
                throw new NotSupportedException("DataExport_SendQuarterHourLoadProfileToErpV1 not implemented, use Virtual service");
            }
            catch (Exception ex)
            {
                TrnLogger.Instance.WriteError(ex);
                throw;
            }
        }

        [SchedulerMethod]
        [Obsolete("Replace with Virtual Service RetiEnergiaVirtualService")]
        public void WorkOrders_ComputePerformanceAndNotifyForRetiEnergia(int maxItemsPerIteration, int maxIterations)
        {
            try
            {
                using (var uow = BuildUnitOfWork())
                {
                    uow.RetiEnergia.ComputeWorkOrderPerformanceAndNotifyForRetiEnergiaAsync(maxItemsPerIteration, maxIterations, CancellationToken)
                            .Wait();
                }
            }
            catch (Exception ex)
            {
                TrnLogger.Instance.WriteError(ex);
                throw;
            }
        }

        [SchedulerMethod]
        [Obsolete("Replace with Virtual Service TerranovaHesIntegrationVirtualService.StartTaskForFirmwareAlignment")]
        public void Firmware_AlignOnHesV1(int maxItemsPerIteration, int maxIterations)
        {
            try
            {
                using (var uow = BuildUnitOfWork())
                {
                    var repoFirmware = new DeviceFirmwareV1DbRepository() { UnitOfWork = uow };
                    var repoHesProtocol = new HesProtocolV1DbRepository() { UnitOfWork = uow };
                    var repoPlugin = new HesPluginV1DbRepository() { UnitOfWork = uow };
                    var repoAttachments = new AttachmentV1DbRepository() { UnitOfWork = uow };
                    var repoFileStorage = new FileStorageV1FileSystemRepository() { UnitOfWork = uow };
                    IDeviceFirmwareV1Service firmwareService = new DeviceFirmwareV1Service(repoFirmware, repoHesProtocol, repoPlugin, repoAttachments, repoFileStorage)
                    { UnitOfWork = uow };

                    firmwareService.AlignOnHesAsync(maxItemsPerIteration, maxIterations, CancellationToken)
                        .Wait();
                }
            }
            catch (Exception ex)
            {
                TrnLogger.Instance.WriteError(ex);
                throw;
            }
        }

        [SchedulerMethod]
        [Obsolete("Replace with single scheduler QuarterlyHourLoadProfiles_WorkFlowManagerV1_PerformPrevalidationBase + QuarterlyHourLoadProfiles_WorkFlowManagerV1_UpdateCuttedOffItemsReadyToBeSent + QuarterlyHourLoadProfiles_WorkFlowManagerV1_SendToValidationAndReconstructionModule")]
        public void QuarterlyHourLoadProfiles_WorkFlowManagerV1(int maxItemsPerIteration, int maxIterations, int cutOffMinutesThresholdForExport)
        {
            try
            {
                throw new NotSupportedException("QuarterlyHourLoadProfiles_WorkFlowManagerV1 not implemented, use Virtual service");

            }
            catch (Exception ex)
            {
                TrnLogger.Instance.WriteError(ex);
                throw;
            }
        }

        [SchedulerMethod]
        [Obsolete("Replace with Virtual Service MeasurementsVirtualService")]
        public void QuarterlyHourLoadProfiles_WorkFlowManagerV1_PerformPrevalidationBase(int maxItemsPerIteration, int maxIterations, int cutOffMinutesThresholdForExport)
        {
            try
            {
                throw new NotSupportedException("QuarterlyHourLoadProfiles_WorkFlowManagerV1_PerformPrevalidationBase not implemented, use Virtual service");
            }
            catch (Exception ex)
            {
                TrnLogger.Instance.WriteError(ex);
                throw;
            }
        }

        [SchedulerMethod]
        [Obsolete("Replace with Virtual Service MeasurementsVirtualService")]
        public void QuarterlyHourLoadProfiles_WorkFlowManagerV1_UpdateCuttedOffItemsReadyToBeSent(int maxItemsPerIteration, int maxIterations, int cutOffMinutesThresholdForExport)
        {
            try
            {
                throw new NotSupportedException("QuarterlyHourLoadProfiles_WorkFlowManagerV1_UpdateCuttedOffItemsReadyToBeSent not implemented, use Virtual service");
            }
            catch (Exception ex)
            {
                TrnLogger.Instance.WriteError(ex);
                throw;
            }
        }

        [SchedulerMethod]
        [Obsolete("Use the latest version WorkOrders_WorkFlowManagerV2")]
        public void WorkOrders_WorkFlowManagerV1(int maxItemsPerIteration)
        {
            try
            {
                using (var uow = BuildUnitOfWork())
                {
                    IWorkOrderV1Service workOrderService = BuildWorkOrderService(uow);

                    workOrderService.WorkFlowManagerAsync(maxItemsPerIteration, 0, CancellationToken)
                        .Wait();
                }
            }
            catch (Exception ex)
            {
                TrnLogger.Instance.WriteError(ex);
                throw;
            }
        }

        [SchedulerMethod]
        [Obsolete("Replace with single scheduler Readings_WorkFlowManager_PerformPrevalidationReadingElaboratedV1 + Readings_WorkFlowManager_SendToValidationAndReconstructionModuleV1")]
        public void Readings_WorkFlowManagerV1(int maxItemsPerIteration, int maxIterations)
        {
            try
            {
                using (var uow = BuildUnitOfWork())
                {
                    var repoReadings = new ReadingV1DbRepository() { UnitOfWork = uow };
                    var repoBufReadings = new ReadingRawDataV1DBRepository() { UnitOfWork = uow };
                    var repoExportReadings = new ReadingExportV1DbRepository() { UnitOfWork = uow };
                    var repoUnknownExportReadings = new UnknownReadingExportV1DbRepository() { UnitOfWork = uow };

                    ReadingV1Service servReading = new ReadingV1Service(repoReadings, repoBufReadings, repoExportReadings, repoUnknownExportReadings) { UnitOfWork = uow };
                    var alarmService = new AlarmSettingsV1Service() { UnitOfWork = uow } ;

                    var measurementAlarmSettings = GetCompaniesMeasurementAlarmSettings(uow);
                    measurementAlarmSettings.LoadIfNecessary(alarmService);

                    servReading.WorkFlowElaboratedManagerAsync(maxItemsPerIteration, maxIterations, measurementAlarmSettings, CancellationToken)
                        .Wait();
                }
            }
            catch (Exception ex)
            {
                TrnLogger.Instance.WriteError(ex);
                throw;
            }
        }

        [SchedulerMethod]
        [Obsolete("Replace with Virtual Service MeasurementsVirtualService")]
        public void Readings_WorkFlowManager_PerformPrevalidationReadingElaboratedV1(int maxItemsPerIteration, int maxIterations)
        {
            try
            {
                using (var uow = BuildUnitOfWork())
                {
                    var repoReadings = new ReadingV1DbRepository() { UnitOfWork = uow };
                    var repoBufReadings = new ReadingRawDataV1DBRepository() { UnitOfWork = uow };
                    var repoExportReadings = new ReadingExportV1DbRepository() { UnitOfWork = uow };
                    var repoUnknownExportReadings = new UnknownReadingExportV1DbRepository() { UnitOfWork = uow };
                    ReadingV1Service servReading = new ReadingV1Service(repoReadings, repoBufReadings, repoExportReadings, repoUnknownExportReadings) { UnitOfWork = uow };

                    servReading.WorkFlowElaboratedManager_PerformPrevalidationReadingElaboratedAsync(maxItemsPerIteration, maxIterations, CancellationToken)
                        .Wait();
                }
            }
            catch (Exception ex)
            {
                TrnLogger.Instance.WriteError(ex);
                throw;
            }
        }

        [SchedulerMethod]
        [Obsolete("Replace with Virtual Service McdmIntegrationVirtualService")]
        public void Readings_WorkFlowManager_SendToValidationAndReconstructionModuleV1(int maxItemsPerIteration, int maxIterations)
        {
            try
            {
                using (var uow = BuildUnitOfWork())
                {
                    var repoReadings = new ReadingV1DbRepository() { UnitOfWork = uow };
                    var repoBufReadings = new ReadingRawDataV1DBRepository() { UnitOfWork = uow };
                    var repoExportReadings = new ReadingExportV1DbRepository() { UnitOfWork = uow };
                    var repoUnknownExportReadings = new UnknownReadingExportV1DbRepository() { UnitOfWork = uow };

                    ReadingV1Service servReading = new ReadingV1Service(repoReadings, repoBufReadings, repoExportReadings, repoUnknownExportReadings) { UnitOfWork = uow };

                    servReading.WorkFlowElaboratedManager_SendToValidationAndReconstructionModuleAsync(maxItemsPerIteration, maxIterations, CancellationToken)
                        .Wait();
                }
            }
            catch (Exception ex)
            {
                TrnLogger.Instance.WriteError(ex);
                throw;
            }
        }

        [SchedulerMethod]
        [Obsolete("Replace with Virtual Service EnelTwoBeatRequestSender1VirtualService + TerranovaHesIntegrationVirtualService")]
        public void WorkOrders_EnqueueForHes()
        {
            try
            {
                using (var uow = BuildUnitOfWork())
                {
                    var repoWorkOrders = new WorkOrderV1DbRepository() { UnitOfWork = uow };
                    var repoWorkOrderLog = new WorkOrderLogV1DbRepository() { UnitOfWork = uow };
                    var repoCommands = new CommandV1DbRepository() { UnitOfWork = uow };
                    var repoMassiveWorkOrders = new MassiveWorkOrderV1DbRepository() { UnitOfWork = uow };
                    var repoBufferedReadings = new ReadingRawDataV1DBRepository() { UnitOfWork = uow };
                    var repoReadings = new ReadingV1DbRepository() { UnitOfWork = uow };
                    var repoLoadProfiles = new LoadProfileV1DbRepository() { UnitOfWork = uow };
                    var repoTammMobileWorkOrders = new TammMobileWorkOrderV1Repository() { UnitOfWork = uow };
                    var wacTerranovaReadings = new TerranovaReadingsV1WebApiClient();
                    var repoMdmM = new MdmMMeasuresV1Repository(wacTerranovaReadings) { UnitOfWork = uow };
                    var repoCompanySettings = new CompanySettingV1DbRepository() { UnitOfWork = uow };
                    var repoWarehouseMeters = new WarehouseMeterV1DbRepository() { UnitOfWork = uow };
                    var repoSupplyPointMeters = new SupplyPointMeterV1DbRepository() { UnitOfWork = uow };
                    var repoSupplyPoints = new SupplyPointV1DbRepository() { UnitOfWork = uow };
                    var repoCompanies = new CompanyV1DbRepository() { UnitOfWork = uow };
                    var repoEnelTwoBeatXml = new EnelTwoBeatV1XmlRepository() { UnitOfWork = uow };
                    var repoPlugins = new HesPluginV1DbRepository() { UnitOfWork = uow };
                    var repoBufferedCommands = new CommandRawDataV1DbRepository() { UnitOfWork = uow };
                    var repoDeviceFirmware = new DeviceFirmwareV1DbRepository() { UnitOfWork = uow };
                    var repoSwModuleActivationInfo = new SwModuleActivationInfoV1DbRepository() { UnitOfWork = uow };
                    var repoWorkForceOrders = new WorkForceOrdersV1DbRepository() { UnitOfWork = uow };
                    var repoSwSettings = new SwSettingV1DbRepository() { UnitOfWork = uow };
                    var repoEnelTwoBeatSecurity = new EnelTwoBeatV1SecurityMaterialRepository() { UnitOfWork = uow };
                    var repoStandardHesIntegrationXml = new StandardHesIntegrationV1XmlRepository() { UnitOfWork = uow };

                    IWorkOrderV1Service workOrderService = new WorkOrderV1Service(repoWorkOrders, repoWorkOrderLog, repoCommands, repoMassiveWorkOrders, repoBufferedReadings, repoReadings, repoLoadProfiles, repoTammMobileWorkOrders, repoMdmM, repoCompanySettings, repoWarehouseMeters, repoSupplyPointMeters, repoSupplyPoints, repoCompanies, repoEnelTwoBeatXml, repoPlugins, repoBufferedCommands, repoDeviceFirmware, repoSwModuleActivationInfo, repoWorkForceOrders, repoSwSettings, repoEnelTwoBeatSecurity, repoStandardHesIntegrationXml)
                    { UnitOfWork = uow };

                    List<QueueCommandV1> queueCommands = workOrderService.EnqueueForHes();

                    foreach (var queueCommand in queueCommands)
                    {
                        var queueMessage = queueCommand.EnqueuingResponse?.HesQueueMessage;

                        if (queueMessage == null)
                            continue;

                        if (queueMessage.CompanyInternalId.IsNullOrWhiteSpace()
                            || queueMessage.QueueName.IsNullOrWhiteSpace()
                            || queueMessage.Value.IsNullOrWhiteSpace())
                            continue;

                        EnelTwoBeatQueuesSender1Service.EnqueueHesCommand(queueCommand);
                    }
                }
            }
            catch (Exception ex)
            {
                TrnLogger.Instance.WriteError(ex);
                throw;
            }
        }

        [SchedulerMethod]
        [Obsolete("Replace with Virtual Service RetiEnergiaVirtualService")]
        public void ErpNotifications_SendGeneralPurposeNotificationsToErpV1(int maxItemsPerIteration, int maxIterations)
        {
            try
            {
                using (var uow = BuildUnitOfWork())
                {
                    var repoBuff = new DeviceRawDataV1DbRepository() { UnitOfWork = uow };
                    var repo = new DeviceDataV1DbRepository() { UnitOfWork = uow };
                    var wacTerranovaReadings = new TerranovaReadingsV1WebApiClient();
                    var repoTerranovaReadings = new TerranovaReadingsV1Repository(wacTerranovaReadings);
                    var wacTerranovaWorkForce = new TerranovaWorkForceV1WebApiClient();
                    var repoTerranovaWorkForce = new TerranovaWorkForceV1Repository(wacTerranovaWorkForce);

                    var deviceDataService = new DeviceDataV1Service(repo, repoBuff, repoTerranovaReadings, repoTerranovaWorkForce) { UnitOfWork = uow };

                    deviceDataService.SendDeviceDataToRetiEnergiaV1Async(maxItemsPerIteration, maxIterations, CancellationToken)
                        .Wait();
                }
            }
            catch (Exception ex)
            {
                TrnLogger.Instance.WriteError(ex);
                throw;
            }
        }

        private ITammMobileLicenseV1Service BuildTammMobileLicenseV1Service(IMdmUnitOfWork uow)
        {
            var repoTammMobileLicense = new TammMobileLicenseV1DbRepository() { UnitOfWork = uow };

            ITammMobileLicenseV1Service service = new TammMobileLicenseV1Service(repoTammMobileLicense) { UnitOfWork = uow };

            return service;
        }

        private IQuarterHourLoadProfileV1UnitOfWork BuildQuarterHourLoadProfile1VUnitOfWork()
        {
            IMdmContext context = GetContext();
            return DependencyResolverV1.GetQuarterHourLoadProfileV1UnitOfWork(context);
        }

        private IWorkOrderV1Service BuildWorkOrderService(IMdmUnitOfWork uow)
        {
            var repoWorkOrders = new WorkOrderV1DbRepository() { UnitOfWork = uow };
            var repoWorkOrderLog = new WorkOrderLogV1DbRepository() { UnitOfWork = uow };
            var repoCommands = new CommandV1DbRepository() { UnitOfWork = uow };
            var repoMassiveWorkOrders = new MassiveWorkOrderV1DbRepository() { UnitOfWork = uow };
            var repoBufferedReadings = new ReadingRawDataV1DBRepository() { UnitOfWork = uow };
            var repoReadings = new ReadingV1DbRepository() { UnitOfWork = uow };
            var repoLoadProfiles = new LoadProfileV1DbRepository() { UnitOfWork = uow };
            var repoTammMobileWorkOrders = new TammMobileWorkOrderV1Repository() { UnitOfWork = uow };
            var wacTerranovaReadings = new TerranovaReadingsV1WebApiClient();
            var repoMdmM = new MdmMMeasuresV1Repository(wacTerranovaReadings) { UnitOfWork = uow };
            var repoCompanySettings = new CompanySettingV1DbRepository() { UnitOfWork = uow };
            var repoWarehouseMeters = new WarehouseMeterV1DbRepository() { UnitOfWork = uow };
            var repoSupplyPointMeters = new SupplyPointMeterV1DbRepository() { UnitOfWork = uow };
            var repoSupplyPoints = new SupplyPointV1DbRepository() { UnitOfWork = uow };
            var repoCompanies = new CompanyV1DbRepository() { UnitOfWork = uow };
            var repoEnelTwoBeatXml = new EnelTwoBeatV1XmlRepository() { UnitOfWork = uow };
            var repoPlugins = new HesPluginV1DbRepository() { UnitOfWork = uow };
            var repoBufferedCommands = new CommandRawDataV1DbRepository() { UnitOfWork = uow };
            var repoDeviceFirmware = new DeviceFirmwareV1DbRepository() { UnitOfWork = uow };
            var repoSwModuleActivationInfo = new SwModuleActivationInfoV1DbRepository() { UnitOfWork = uow };
            var repoWorkForceOrders = new WorkForceOrdersV1DbRepository() { UnitOfWork = uow };
            var repoSwSettings = new SwSettingV1DbRepository() { UnitOfWork = uow };
            var repoEnelTwoBeatSecurity = new EnelTwoBeatV1SecurityMaterialRepository() { UnitOfWork = uow };
            var repoStandardHesIntegrationXml = new StandardHesIntegrationV1XmlRepository() { UnitOfWork = uow };

            IWorkOrderV1Service workOrderService = new WorkOrderV1Service(repoWorkOrders, repoWorkOrderLog, repoCommands, repoMassiveWorkOrders, repoBufferedReadings, repoReadings, repoLoadProfiles, repoTammMobileWorkOrders, repoMdmM, repoCompanySettings, repoWarehouseMeters, repoSupplyPointMeters, repoSupplyPoints, repoCompanies, repoEnelTwoBeatXml, repoPlugins, repoBufferedCommands, repoDeviceFirmware, repoSwModuleActivationInfo, repoWorkForceOrders, repoSwSettings, repoEnelTwoBeatSecurity, repoStandardHesIntegrationXml)
            { UnitOfWork = uow };

            return workOrderService;
        }

        private ISupplyPointMeterNotificationsV1Service BuildSupplyPointMeterNotificationsService(IMdmUnitOfWork uow)
        {
            var repoErpNotifications = new ErpNotificationV1DbRepository() { UnitOfWork = uow };
            var repoSupplyPointMeterCommissioningMdmm = new SupplyPointMeterCommissioningV1MdmMRepository() { UnitOfWork = uow };
            var repoCompanySettings = new CompanySettingV1DbRepository() { UnitOfWork = uow };
            var repoSupplyPointMeter2GEnablingMdmW = new SupplyPointMeter2GEnablingV1MdmWRepository() { UnitOfWork = uow };

            var service = new SupplyPointMeterNotificationsV1Service(repoErpNotifications, repoSupplyPointMeterCommissioningMdmm, repoCompanySettings, repoSupplyPointMeter2GEnablingMdmW)
            { UnitOfWork = uow };
            return service;
        }

        private CommandV1UnitOfWork BuildCommandV1UnitOfWork()
        {
            IMdmContext context = GetContext();
            return DependencyResolverV1.GetCommandV1UnitOfWork(context);
        }

        private ICommandV1Service BuildCommandV1Service(ICommandV1UnitOfWork uow)
        {
            var wacTerranovaWorkForce = new TerranovaWorkForceV1WebApiClient();

            var repoBufferedCommand = new CommandRawDataV1DbRepository() { UnitOfWork = uow };
            var repoCommand = new CommandV1DbRepository() { UnitOfWork = uow };
            var repoTammMobile = new TammMobileWorkOrderV1Repository() { UnitOfWork = uow };
            var repoSwSettings = new SwSettingV1DbRepository() { UnitOfWork = uow };
            var repoReadings = new ReadingV1DbRepository() { UnitOfWork = uow };
            var repoEnelTwoBeatXml = new EnelTwoBeatV1XmlRepository() { UnitOfWork = uow };
            var repoStandardHesIntegrationXml = new StandardHesIntegrationV1XmlRepository() { UnitOfWork = uow };
            var repoTerranovaWorkForce = new TerranovaWorkForceV1Repository(wacTerranovaWorkForce) { UnitOfWork = uow };

            ICommandV1Service svcCommand = new CommandV1Service(repoCommand, repoBufferedCommand, repoTammMobile, repoSwSettings, repoReadings, repoEnelTwoBeatXml, repoStandardHesIntegrationXml, repoTerranovaWorkForce) { UnitOfWork = uow };

            return svcCommand;
        }

        private IErpNotificationsV1Service BuildErpNotificationV1Service(IMdmUnitOfWork uow)
        {
            var wacTerranovaReadings = new TerranovaReadingsV1WebApiClient();

            var repoTerranovaReadings = new TerranovaReadingsV1Repository(wacTerranovaReadings) { UnitOfWork = uow };
            var repoErpNotifications = new ErpNotificationV1DbRepository() { UnitOfWork = uow };

            var service = new ErpNotificationsV1Service(repoErpNotifications, repoTerranovaReadings) { UnitOfWork = uow };
            return service;
        }

        private MeasurementAlarmSettingsHelperV1 GetCompaniesMeasurementAlarmSettings(IMdmUnitOfWork uow)
        {
            var result = new MeasurementAlarmSettingsHelperV1(
                            () => uow.Framework.SearchCompanies(false, new CompanyV1Filters(), new TrnSearchSettingsV1()),
                            (companyId, settingService) => settingService.LoadMeasurementAlarmElectricSettings(companyId),
                            (companyId) => TrnModelKey.FromId<SINFOKEY>(companyId, uow.Encryptor).IDN);
            return result;
        }
    }
}