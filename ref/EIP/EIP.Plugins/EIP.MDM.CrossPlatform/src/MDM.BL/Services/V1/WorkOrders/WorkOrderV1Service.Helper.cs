using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.UI.WebControls;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Commands;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Commands.ElectricContents;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Companies;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.HesPlugin;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Readings;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkOrders;
using Terranova.WebApi.Query.V1;

namespace Terranova.EIP.Plugin.MDM.BL.Services.V1.WorkOrders
{
    public partial class WorkOrderV1Service
    {
        private InternalHesPluginV1 LoadPluginByDeviceSerialNumberOrSupplyPointCodeOrCompanyDefault(string deviceSerialNumber, string supplyPointCode, string companyId)
        {
            InternalHesPluginV1 plugin = null;

            if (!deviceSerialNumber.IsNullOrEmpty())
            {
                plugin = UnitOfWork.Masterfiles.LoadHesPluginByDeviceSerialNumberOrCompanyDefault(deviceSerialNumber, companyId);
            }
            else
            {
                plugin = UnitOfWork.Masterfiles.LoadHesPluginBySupplyPointCodeOrCompanyDefault(supplyPointCode, companyId);
            }

            return plugin;
        }

        private List<string> SearchCompanyIdWithCommandContentEnabled()
        {
            var companyIdItems = UnitOfWork.Framework.SearchForCompanyIdsWithModulesEnabled(MdmSwSettingConstants.CommandRawContentModuleCodes.ToArray(), new TrnSearchSettingsV1());

            return companyIdItems;
        }

        private List<string> SearchCompanyIdWithBackofficeCommandsManagementUsingSmprIntegrationModuleEnabled()
        {
            var companyIdItems = SearchCompanyWithModuleEnabled(MdmSwSettingConstants.ModuleCodeForBackofficeCommandsManagementUsingSmprIntegration);
            return companyIdItems;
        }

        private List<string> SearchCompanyWithModuleEnabled(string moduleCode)
        {
            List<string> companyIdItems = new List<string>();

            List<CompanyMainInfoV1> companiesWithModuleEnabled = _repoSwModulesActivationInfo.SearchForCompaniesWithModuleEnabled(moduleCode, new TrnSearchSettingsV1());

            if (companiesWithModuleEnabled != null && companiesWithModuleEnabled.Count > 0)
            {
                companyIdItems = companiesWithModuleEnabled.Select(x => x.Id).ToList();
            }

            return companyIdItems;
        }

        public InternalReadingV1Filters BuildReadingFiltersForDataReadingWorkOrder(InternalWorkOrderV1 iwo)
        {
            var filters = BuildReadingFiltersForDataReadingWorkOrder(iwo.Service, iwo.StartDate, iwo.DueDate, iwo.ExternalContent?.Request?.Content);

            filters.DeviceSerialNumber = new TrnStringArrayFilter(iwo.DeviceSerialNumber);
            filters.SupplyPointCode = new TrnStringArrayFilter(iwo.SupplyPointCode);

            return filters;
        }

        public InternalReadingV1Filters BuildReadingFiltersForDataReadingWorkOrder(MdmServiceKind service, DateTime? startDate, DateTime? dueDate, WorkOrderContentV1 content)
        {
            Func<DateTime?, DateTime> BuildLastBillingPeriodDateTime = (woStartDate) =>
            {
                DateTime computedStartDate = woStartDate ?? DateTime.Now;
                DateTime lastBillingPeriodDateTime = new DateTime(computedStartDate.Year, computedStartDate.Month, 1, 0, 0, 0, DateTimeKind.Local);
                return lastBillingPeriodDateTime;
            };

            Func<DateTime?, DateTime> BuildPreviousBillingPeriodDateTime = (woStartDate) =>
            {
                DateTime computedStartDate = woStartDate ?? DateTime.Now;
                DateTime previousDate = computedStartDate.AddMonths(-1);
                DateTime previousBillingPeriodDateTime = new DateTime(previousDate.Year, previousDate.Month, 1, 0, 0, 0, DateTimeKind.Local);
                return previousBillingPeriodDateTime;
            };

            var workOrderContent = WorkOrderContentV1Extensions.DeserializeWorkOrderContent(service, MdmWorkOrderCode.DataReading, content, UnitOfWork.Context);

            var filters = new InternalReadingV1Filters();

            switch (service)
            {
                case MdmServiceKind.Electric:
                    {
                        var specializedContent = (WorkOrderDataReadingElectricContentExtendedV1)workOrderContent;

                        specializedContent.FillSpecializedContentWithDefaultData(null, startDate, dueDate);

                        switch (specializedContent.Criteria.Value)
                        {
                            case MdmDataReadingFilterMode.Equal:
                                {
                                    filters.Timestamp = new TrnDateTimeFilter(specializedContent.Day);
                                    filters.Timestamp.Mode = TrnFilterMode.Equal;
                                }
                                break;

                            case MdmDataReadingFilterMode.Billing:
                                {
                                    if (specializedContent.BillingPeriod.Value == MdmDataReadingBillingPeriod.Last)
                                    {
                                        DateTime day = BuildLastBillingPeriodDateTime(startDate);
                                        filters.Timestamp = new TrnDateTimeFilter(day);
                                        filters.Timestamp.Mode = TrnFilterMode.Equal;
                                    }
                                    else if (specializedContent.BillingPeriod.Value == MdmDataReadingBillingPeriod.Previous)
                                    {
                                        DateTime day = BuildPreviousBillingPeriodDateTime(startDate);
                                        filters.Timestamp = new TrnDateTimeFilter(day);
                                        filters.Timestamp.Mode = TrnFilterMode.Equal;
                                    }
                                }
                                break;

                            case MdmDataReadingFilterMode.First:
                            case MdmDataReadingFilterMode.Last:
                                filters.Timestamp = new TrnDateTimeFilter(specializedContent.FromPeriod, specializedContent.ToPeriod);
                                filters.Timestamp.Mode = TrnFilterMode.Between;
                                break;

                            default:
                                throw new TrnNotSupportedException($"Search for Readings with Criteria {specializedContent.Criteria.Value} not supported");
                        }

                        filters.PhysicalQuantity = new TrnEnumArrayFilter<MdmReadingMeasureType>(DefaultReadingMeasureTypeForElectricStorageDataReadingSearch);

                        if (specializedContent.Sign.HasValue)
                        {
                            switch (specializedContent.Sign.Value)
                            {
                                case MdmElectricReadingSign.Input:
                                    filters.PhysicalQuantity = new TrnEnumArrayFilter<MdmReadingMeasureType>(MdmReadingMeasureType.Tot_EnActive_Wit, MdmReadingMeasureType.Tot_IndReactiveEn_Wit, MdmReadingMeasureType.PeakPower_Active_Wit);
                                    break;

                                case MdmElectricReadingSign.Output:
                                    filters.PhysicalQuantity = new TrnEnumArrayFilter<MdmReadingMeasureType>(MdmReadingMeasureType.Tot_EnActive_Exc, MdmReadingMeasureType.Tot_IndReactiveEn_Exc, MdmReadingMeasureType.PeakPower_Active_Exc);
                                    break;
                            }
                        }
                    }
                    break;
            }

            return filters;
        }

        private string ExtractExecutionStrategyCode(InternalWorkOrderV1 iwo)
        {
            var service = iwo.Service;
            var code = iwo.Code;

            var executionStrategyCode = ExtractExecutionStrategyCode(service, code, iwo.ExternalContent?.Request?.Content);
            return executionStrategyCode;
        }

        private string ExtractExecutionStrategyCode(MdmServiceKind service, string code, WorkOrderContentV1 content)
        {
            var workOrderContent = WorkOrderContentV1Extensions.DeserializeWorkOrderContent(service, code, content, UnitOfWork.Context);
            switch (service)
            {
                case MdmServiceKind.Electric:
                    {
                        switch (code)
                        {
                            case MdmWorkOrderCode.ContractDataVariations:
                                return ((WorkOrderContractDataVariationsElectricContentExtendedV1)workOrderContent).ExecutionStrategyCode;
                            case MdmWorkOrderCode.AccountTransfer:
                                return ((WorkOrderAccountTransferElectricContentExtendedV1)workOrderContent).ExecutionStrategyCode;
                            case MdmWorkOrderCode.DataReading:
                                return ((WorkOrderDataReadingElectricContentExtendedV1)workOrderContent).ExecutionStrategyCode;
                            case MdmWorkOrderCode.DeviceDataReading:
                                return ((WorkOrderDeviceDataReadingElectricContentExtendedV1)workOrderContent).ExecutionStrategyCode;
                            case MdmWorkOrderCode.DeviceReprogramming:
                                {
                                    var primaryCommand = ((WorkOrderDeviceReprogrammingElectricContentExtendedV1)workOrderContent).Commands.FirstOrDefault();
                                    switch (primaryCommand.Code)
                                    {
                                        case MdmCommandCode.DeviceReprogramming:
                                            {
                                                DeviceReprogrammingElectricCommandContentV1 commandContent = primaryCommand.Raw.DeserializeJson<DeviceReprogrammingElectricCommandContentV1>(UnitOfWork.Context);
                                                return commandContent.ExecutionStrategyCode;
                                            }

                                        case MdmCommandCode.DeviceDisplayLanguageReprogramming:
                                            {
                                                DeviceDisplayLanguageReprogrammingElectricCommandContentV1 commandContent = primaryCommand.Raw.DeserializeJson<DeviceDisplayLanguageReprogrammingElectricCommandContentV1>(UnitOfWork.Context);
                                                return commandContent.ExecutionStrategyCode;
                                            }

                                        case MdmCommandCode.DeviceDisplayReprogramming:
                                            {
                                                DeviceDisplayReprogrammingElectricCommandContentV1 commandContent = primaryCommand.Raw.DeserializeJson<DeviceDisplayReprogrammingElectricCommandContentV1>(UnitOfWork.Context);
                                                return commandContent.ExecutionStrategyCode;
                                            }

                                        case MdmCommandCode.TariffReprogramming:
                                            {
                                                TariffReprogrammingElectricCommandContentV1 commandContent = primaryCommand.Raw.DeserializeJson<TariffReprogrammingElectricCommandContentV1>(UnitOfWork.Context);
                                                return commandContent.ExecutionStrategyCode;
                                            }

                                        default:
                                            return null;
                                    }
                                }
                            case MdmWorkOrderCode.EmergencySubstitution:
                                return ((WorkOrderEmergencySubstitutionElectricContentExtendedV1)workOrderContent).ExecutionStrategyCode;
                            case MdmWorkOrderCode.Installation:
                                return ((WorkOrderInstallationElectricContentExtendedV1)workOrderContent).ExecutionStrategyCode;
                            case MdmWorkOrderCode.Shifting:
                                return ((WorkOrderShiftingElectricContentExtendedV1)workOrderContent).ExecutionStrategyCode;
                            case MdmWorkOrderCode.Substitution:
                            case MdmWorkOrderCode.UnplannedSubstitution:
                            case MdmWorkOrderCode.SubstitutionWithoutReprogramming:
                                return ((IWorkOrderSubstitutionElectricContentExtendedV1)workOrderContent).ExecutionStrategyCode;
                            case MdmWorkOrderCode.SupplyActivation:
                                return ((WorkOrderSupplyActivationElectricContentExtendedV1)workOrderContent).ExecutionStrategyCode;
                            case MdmWorkOrderCode.SupplyActivationPostArrearage:
                                return ((WorkOrderSupplyActivationPostArrearageElectricContentExtendedV1)workOrderContent).ExecutionStrategyCode;
                            case MdmWorkOrderCode.SupplyDisconnection:
                                return ((WorkOrderSupplyDisconnectionElectricContentExtendedV1)workOrderContent).ExecutionStrategyCode;
                            case MdmWorkOrderCode.SupplyDisconnectionForArrearage:
                                return ((WorkOrderSupplyDisconnectionForArrearageElectricContentExtendedV1)workOrderContent).ExecutionStrategyCode;
                            case MdmWorkOrderCode.SupplyReductionForArrearage:
                                return ((WorkOrderSupplyReductionForArrearageElectricContentExtendedV1)workOrderContent).ExecutionStrategyCode;
                            case MdmWorkOrderCode.HesUpdate:
                            case MdmWorkOrderCode.Removal:
                            case MdmWorkOrderCode.EmergencyRemoval:
                            default:
                                return null;
                        }
                    }

                default:
                    return null;
            }
        }

        private string GetDeviceIdForInstallationActivityOrDefault(InternalCommandV1 command, InternalWorkOrderV1 wo)
        {
            if (command != null && wo != null)
            {
                switch (command.Code)
                {
                    case MdmCommandCode.Substitution:
                    case MdmCommandCode.SubstitutionWithoutReprogramming:
                    case MdmCommandCode.UnplannedSubstitution:
                    case MdmCommandCode.EmergencySubstitution:
                    case MdmCommandCode.Shifting:
                        return command.AdditionalDeviceId;

                    default:
                        return wo.DeviceId.IfNullOrEmpty(() => command.DeviceId);
                }
            }

            return wo?.DeviceId;
        }

        private string GetDeviceSerialNumberForInstallationActivityOrDefault(InternalCommandV1 command, InternalWorkOrderV1 wo)
        {
            if (command != null && wo != null)
            {
                switch (command.Code)
                {
                    case MdmCommandCode.Substitution:
                    case MdmCommandCode.SubstitutionWithoutReprogramming:
                    case MdmCommandCode.UnplannedSubstitution:
                    case MdmCommandCode.EmergencySubstitution:
                    case MdmCommandCode.Shifting:
                        return command.AdditionalDeviceSerialNumber;

                    default:
                        return wo.DeviceSerialNumber.IfNullOrEmpty(() => command.DeviceSerialNumber);
                }
            }

            return wo?.DeviceSerialNumber;
        }

        private bool IsCmoCommandForBillingReadings(InternalCommandV1 command, InternalWorkOrderV1 wo)
        {
            if (wo != null && command != null)
            {
                bool isCmoForBillingReadings = IsCustomerManagementOrderForBillingReadings(wo);

                if (isCmoForBillingReadings)
                {
                    var dataReadingCommands = CommandExtensions.Search(wo.Service, MdmCommandCategory.DataReading);

                    if (dataReadingCommands != null && dataReadingCommands.Contains(command.Code))
                    {
                        return true;
                    }
                }
            }

            return false;
        }

        private bool IsCustomerManagementOrderForBillingReadings(InternalWorkOrderV1 wo)
        {
            if (wo != null && wo.Code == MdmWorkOrderCode.DeviceDataReading)
            {
                var content = WorkOrderContentV1Extensions.DeserializeWorkOrderContent(wo.Service, wo.Code, wo.ExternalContent.Request.Content, UnitOfWork.Context);
                var specializedContent = (WorkOrderDeviceDataReadingElectricContentExtendedV1)content;

                if (specializedContent.Code == MdmDataReadingCode.Totalizers && (specializedContent.TotalizersKind == MdmDeviceDataReadingTotalizersKind.LastBillingPeriod || specializedContent.TotalizersKind == MdmDeviceDataReadingTotalizersKind.PreviousBillingPeriod))
                {
                    return true;
                }
            }

            return false;
        }

        private InternalCommandV1 GetPrimaryCommand(InternalWorkOrderV1 iwo, List<InternalCommandV1> commands)
        {
            if (commands.IsNullOrEmpty())
                return null;

            if (commands.Count == 1)
                return commands.First();

            var primaryCommandCode = WorkOrderContentV1Extensions.ComputePrimaryCommandCode(iwo.Service, iwo.Code, iwo.ExternalContent.Request.Content, UnitOfWork.Context);

            var expectedCmds = commands.Where(x => x.Code == primaryCommandCode);
            if (!expectedCmds.IsNullOrEmpty())
                return expectedCmds.First();

            var firstCreatedCommand = commands.OrderBy(x => x.CreationDate).FirstOrDefault();
            return firstCreatedCommand;
        }
    }
}
