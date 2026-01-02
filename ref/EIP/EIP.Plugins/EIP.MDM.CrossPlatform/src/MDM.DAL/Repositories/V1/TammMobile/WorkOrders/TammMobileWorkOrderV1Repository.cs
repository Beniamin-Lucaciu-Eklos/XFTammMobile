using System;
using System.Collections.Generic;
using System.Linq;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.Repositories;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Commands;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Commands.ElectricContents;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Devices.Security;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.QuarterHour;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Readings;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.TammMobile;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.TammMobile.Devices;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.TammMobile.WorkOrders;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkOrders;
using Terranova.Tamm.Abstractions.Devices.TammMobile;

namespace Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.TammMobile.WorkOrders
{
    public class TammMobileWorkOrderV1Repository : MdmV1Repository<IMdmUnitOfWork>, ITammMobileWorkOrderV1Repository
    {
        public TammMobileWorkOrderV1 Build(string workOrderId, string companyId, WorkOrderRequestBaseInfoV1 request, WorkOrderSupplyActivationElectricContentExtendedV1 specializedContent, TammMobileDeviceV1 device, DeviceSecurityKeysV1 deviceKeys)
        {
            TammMobileWorkOrderV1 mobWorkOrder = BuildCoreData(workOrderId, companyId, request, device, deviceKeys, null, null, null);
            mobWorkOrder.Device.SerialNumber = request.DeviceSerialNumber;

            TammMobileWorkOrderProgrammingParametersV1 parameters = new TammMobileWorkOrderProgrammingParametersV1();
            TammMobileWorkOrderV1MappingHelper.FillProgrammingParametersFromRequest(parameters, request, specializedContent);

            TammMobileWorkOrderExecutionDataV1 executiondata = new TammMobileWorkOrderExecutionDataV1();
            executiondata.ProgrammingParameters = parameters;
            executiondata.ExecutionStrategyCode = specializedContent.ExecutionStrategyCode;

            mobWorkOrder.ExecutionData = executiondata;

            return mobWorkOrder;
        }

        public TammMobileWorkOrderV1 Build(string workOrderId, string companyId, WorkOrderRequestBaseInfoV1 request, WorkOrderSupplyDisconnectionElectricContentExtendedV1 specializedContent, TammMobileDeviceV1 device, DeviceSecurityKeysV1 deviceKeys)
        {
            TammMobileWorkOrderV1 mobWorkOrder = BuildCoreData(workOrderId, companyId, request, device, deviceKeys, null, null, null);
            mobWorkOrder.Device.SerialNumber = request.DeviceSerialNumber;

            TammMobileWorkOrderProgrammingParametersV1 parameters = new TammMobileWorkOrderProgrammingParametersV1();
            TammMobileWorkOrderV1MappingHelper.FillProgrammingParametersFromRequest(parameters, request, specializedContent);

            TammMobileWorkOrderExecutionDataV1 executiondata = new TammMobileWorkOrderExecutionDataV1();
            executiondata.ProgrammingParameters = parameters;
            executiondata.ExecutionStrategyCode = specializedContent.ExecutionStrategyCode;

            mobWorkOrder.ExecutionData = executiondata;

            return mobWorkOrder;
        }

        public TammMobileWorkOrderV1 Build(string workOrderId, string companyId, WorkOrderRequestBaseInfoV1 request, WorkOrderContractDataVariationsElectricContentExtendedV1 specializedContent, TammMobileDeviceV1 device, DeviceSecurityKeysV1 deviceKeys)
        {
            TammMobileWorkOrderV1 mobWorkOrder = BuildCoreData(workOrderId, companyId, request, device, deviceKeys, null, null, null);
            mobWorkOrder.Device.SerialNumber = request.DeviceSerialNumber;

            TammMobileWorkOrderProgrammingParametersV1 parameters = new TammMobileWorkOrderProgrammingParametersV1();
            TammMobileWorkOrderV1MappingHelper.FillProgrammingParametersFromRequest(parameters, request, specializedContent);

            TammMobileWorkOrderExecutionDataV1 executiondata = new TammMobileWorkOrderExecutionDataV1();
            executiondata.ProgrammingParameters = parameters;
            executiondata.ExecutionStrategyCode = specializedContent.ExecutionStrategyCode;

            mobWorkOrder.ExecutionData = executiondata;

            return mobWorkOrder;
        }

        public TammMobileWorkOrderV1 Build(string workOrderId, string companyId, WorkOrderRequestBaseInfoV1 request, WorkOrderAccountTransferElectricContentExtendedV1 specializedContent, TammMobileDeviceV1 device, DeviceSecurityKeysV1 deviceKeys)
        {
            TammMobileWorkOrderV1 mobWorkOrder = BuildCoreData(workOrderId, companyId, request, device, deviceKeys, null, null, null);
            mobWorkOrder.Device.SerialNumber = request.DeviceSerialNumber;

            TammMobileWorkOrderProgrammingParametersV1 parameters = new TammMobileWorkOrderProgrammingParametersV1();
            TammMobileWorkOrderV1MappingHelper.FillProgrammingParametersFromRequest(parameters, request, specializedContent);

            TammMobileWorkOrderExecutionDataV1 executiondata = new TammMobileWorkOrderExecutionDataV1();
            executiondata.ProgrammingParameters = parameters;
            executiondata.ExecutionStrategyCode = specializedContent.ExecutionStrategyCode;

            mobWorkOrder.ExecutionData = executiondata;

            return mobWorkOrder;
        }

        public TammMobileWorkOrderV1 Build(string workOrderId, string companyId, WorkOrderRequestBaseInfoV1 request, WorkOrderDeviceReprogrammingElectricContentExtendedV1 specializedContent, DeviceReprogrammingElectricCommandContentExtendedV1 specializedCommandContent, TammMobileDeviceV1 device, DeviceSecurityKeysV1 deviceKeys)
        {
            TammMobileWorkOrderV1 mobWorkOrder = BuildCoreData(workOrderId, companyId, request, device, deviceKeys, null, null, MdmCommandCode.DeviceReprogramming);
            mobWorkOrder.Device.SerialNumber = request.DeviceSerialNumber;

            TammMobileWorkOrderProgrammingParametersV1 parameters = new TammMobileWorkOrderProgrammingParametersV1();
            TammMobileWorkOrderV1MappingHelper.FillProgrammingParametersFromRequest(parameters, request, specializedContent, specializedCommandContent);

            TammMobileWorkOrderExecutionDataV1 executiondata = new TammMobileWorkOrderExecutionDataV1();
            executiondata.ProgrammingParameters = parameters;
            executiondata.ExecutionStrategyCode = specializedCommandContent.ExecutionStrategyCode;

            mobWorkOrder.ExecutionData = executiondata;

            return mobWorkOrder;
        }

        public TammMobileWorkOrderV1 Build(string workOrderId, string companyId, WorkOrderRequestBaseInfoV1 request, WorkOrderDeviceReprogrammingElectricContentExtendedV1 specializedContent, DiagnosticsResetElectricCommandContentExtendedV1 specializedCommandContent, TammMobileDeviceV1 device, DeviceSecurityKeysV1 deviceKeys)
        {
            TammMobileWorkOrderV1 mobWorkOrder = BuildCoreData(workOrderId, companyId, request, device, deviceKeys, null, null, MdmCommandCode.DiagnosticsReset);
            mobWorkOrder.Device.SerialNumber = request.DeviceSerialNumber;

            TammMobileWorkOrderProgrammingParametersV1 parameters = new TammMobileWorkOrderProgrammingParametersV1();
            TammMobileWorkOrderV1MappingHelper.FillProgrammingParametersFromRequest(parameters, request, specializedContent, specializedCommandContent);

            TammMobileWorkOrderExecutionDataV1 executiondata = new TammMobileWorkOrderExecutionDataV1();
            executiondata.ProgrammingParameters = parameters;

            mobWorkOrder.ExecutionData = executiondata;

            return mobWorkOrder;
        }

        public TammMobileWorkOrderV1 Build(string workOrderId, string companyId, WorkOrderRequestBaseInfoV1 request, WorkOrderDeviceReprogrammingElectricContentExtendedV1 specializedContent, DeviceDisplayReprogrammingElectricCommandContentExtendedV1 specializedCommandContent, TammMobileDeviceV1 device, DeviceSecurityKeysV1 deviceKeys)
        {
            TammMobileWorkOrderV1 mobWorkOrder = BuildCoreData(workOrderId, companyId, request, device, deviceKeys, null, null, MdmCommandCode.DeviceDisplayReprogramming);
            mobWorkOrder.Device.SerialNumber = request.DeviceSerialNumber;

            TammMobileWorkOrderProgrammingParametersV1 parameters = new TammMobileWorkOrderProgrammingParametersV1();
            TammMobileWorkOrderV1MappingHelper.FillProgrammingParametersFromRequest(parameters, request, specializedContent, specializedCommandContent);

            TammMobileWorkOrderExecutionDataV1 executiondata = new TammMobileWorkOrderExecutionDataV1();
            executiondata.ProgrammingParameters = parameters;
            executiondata.ExecutionStrategyCode = specializedCommandContent.ExecutionStrategyCode;

            mobWorkOrder.ExecutionData = executiondata;

            return mobWorkOrder;
        }

        public TammMobileWorkOrderV1 Build(string workOrderId, string companyId, WorkOrderRequestBaseInfoV1 request, WorkOrderDeviceReprogrammingElectricContentExtendedV1 specializedContent, DeviceDisplayLanguageReprogrammingElectricCommandContentExtendedV1 specializedCommandContent, TammMobileDeviceV1 device, DeviceSecurityKeysV1 deviceKeys)
        {
            TammMobileWorkOrderV1 mobWorkOrder = BuildCoreData(workOrderId, companyId, request, device, deviceKeys, null, null, MdmCommandCode.DeviceDisplayLanguageReprogramming);
            mobWorkOrder.Device.SerialNumber = request.DeviceSerialNumber;

            TammMobileWorkOrderProgrammingParametersV1 parameters = new TammMobileWorkOrderProgrammingParametersV1();
            TammMobileWorkOrderV1MappingHelper.FillProgrammingParametersFromRequest(parameters, request, specializedContent, specializedCommandContent);

            TammMobileWorkOrderExecutionDataV1 executiondata = new TammMobileWorkOrderExecutionDataV1();
            executiondata.ProgrammingParameters = parameters;
            executiondata.ExecutionStrategyCode = specializedCommandContent.ExecutionStrategyCode;

            mobWorkOrder.ExecutionData = executiondata;

            return mobWorkOrder;
        }

        public TammMobileWorkOrderV1 Build(string workOrderId, string companyId, WorkOrderRequestBaseInfoV1 request, WorkOrderDeviceReprogrammingElectricContentExtendedV1 specializedContent, TariffReprogrammingElectricCommandContentExtendedV1 specializedCommandContent, TammMobileDeviceV1 device, DeviceSecurityKeysV1 deviceKeys)
        {
            TammMobileWorkOrderV1 mobWorkOrder = BuildCoreData(workOrderId, companyId, request, device, deviceKeys, null, null, MdmCommandCode.TariffReprogramming);
            mobWorkOrder.Device.SerialNumber = request.DeviceSerialNumber;

            TammMobileWorkOrderProgrammingParametersV1 parameters = new TammMobileWorkOrderProgrammingParametersV1();
            TammMobileWorkOrderV1MappingHelper.FillProgrammingParametersFromRequest(parameters, request, specializedContent, specializedCommandContent);

            TammMobileWorkOrderExecutionDataV1 executiondata = new TammMobileWorkOrderExecutionDataV1();
            executiondata.ProgrammingParameters = parameters;
            executiondata.ExecutionStrategyCode = specializedCommandContent.ExecutionStrategyCode;

            mobWorkOrder.ExecutionData = executiondata;

            return mobWorkOrder;
        }

        public TammMobileWorkOrderV1 Build(string workOrderId, string companyId, WorkOrderRequestBaseInfoV1 request, WorkOrderDataReadingElectricContentExtendedV1 specializedContent, TammMobileDeviceV1 device, DeviceSecurityKeysV1 deviceKeys)
        {
            TammMobileWorkOrderV1 mobWorkOrder = BuildCoreData(workOrderId, companyId, request, device, deviceKeys, null, null, null);
            mobWorkOrder.Device.SerialNumber = request.DeviceSerialNumber;

            var readingInfo = new TammMobileWorkOrderReadingParameterInfoV1() { Code = specializedContent.Code };

            if (specializedContent.Criteria.HasValue)
            {
                var criteria = specializedContent.Criteria.Value;
                if (criteria == MdmDataReadingFilterMode.Billing)
                {
                    readingInfo.Kind = (specializedContent.BillingPeriod ?? MdmDataReadingBillingPeriod.Last) == MdmDataReadingBillingPeriod.Last ? TammMobileWorkOrderReadingKind.LastBillingPeriod : TammMobileWorkOrderReadingKind.PreviousBillingPeriod;
                }
                else if (criteria == MdmDataReadingFilterMode.Equal && specializedContent.Day.HasValue && specializedContent.Day.Value.Day == 1)
                {
                    DateTime day = specializedContent.Day.Value;
                    DateTime dtPrevious = DateTime.Now.AddMonths(-1);
                    bool isPreviousMonth = day.Year == dtPrevious.Year && day.Month == dtPrevious.Month;

                    readingInfo.Kind = isPreviousMonth ? TammMobileWorkOrderReadingKind.PreviousBillingPeriod : TammMobileWorkOrderReadingKind.LastBillingPeriod;
                }
                else if (criteria == MdmDataReadingFilterMode.Current)
                {
                    readingInfo.Kind = TammMobileWorkOrderReadingKind.Current;
                }
                else
                {
                    readingInfo.Kind = TammMobileWorkOrderReadingKind.LastBillingPeriod;
                }
            }
            else
            {
                switch (specializedContent.Code)
                {
                    case MdmDataReadingCode.Totalizers:
                    default:
                        readingInfo.Kind = TammMobileWorkOrderReadingKind.LastBillingPeriod;
                        break;
                }
            }

            TammMobileWorkOrderReadingParametersV1 readingParameters = new TammMobileWorkOrderReadingParametersV1();
            readingParameters.Informations = new List<TammMobileWorkOrderReadingParameterInfoV1>();
            readingParameters.Informations.Add(readingInfo);


            TammMobileWorkOrderExecutionDataV1 executiondata = new TammMobileWorkOrderExecutionDataV1();
            executiondata.ReadingParameters = readingParameters;

            mobWorkOrder.ExecutionData = executiondata;

            return mobWorkOrder;
        }

        public TammMobileWorkOrderV1 Build(string workOrderId, string companyId, WorkOrderRequestBaseInfoV1 request, WorkOrderDeviceDataReadingElectricContentExtendedV1 specializedContent, TammMobileDeviceV1 device, DeviceSecurityKeysV1 deviceKeys)
        {
            TammMobileWorkOrderV1 mobWorkOrder = BuildCoreData(workOrderId, companyId, request, device, deviceKeys, null, null, null);
            mobWorkOrder.Device.SerialNumber = request.DeviceSerialNumber;

            var readingInfo = new TammMobileWorkOrderReadingParameterInfoV1() { Code = specializedContent.Code };

            switch (specializedContent.Code)
            {
                case MdmDataReadingCode.Totalizers:
                default:
                    {
                        var readingKind = TammMobileWorkOrderReadingKind.LastBillingPeriod;

                        if (specializedContent.TotalizersKind.HasValue)
                        {
                            switch (specializedContent.TotalizersKind.Value)
                            {
                                case MdmDeviceDataReadingTotalizersKind.Instantaneous:
                                    {
                                        readingKind = TammMobileWorkOrderReadingKind.Current;
                                    }
                                    break;

                                case MdmDeviceDataReadingTotalizersKind.LastBillingPeriod:
                                    {
                                        readingKind = TammMobileWorkOrderReadingKind.LastBillingPeriod;
                                    }
                                    break;

                                case MdmDeviceDataReadingTotalizersKind.PreviousBillingPeriod:
                                    {
                                        readingKind = TammMobileWorkOrderReadingKind.PreviousBillingPeriod;
                                    }
                                    break;
                            }
                        }

                        readingInfo.Kind = readingKind;
                    }
                    break;

                case MdmDataReadingCode.LoadProfiles:
                    {
                        readingInfo.Kind = TammMobileWorkOrderReadingKind.Daily;
                        readingInfo.Criteria = TammMobileWorkOrderReadingCriteria.Period;
                        readingInfo.From = specializedContent.FromPeriod;
                        readingInfo.To = specializedContent.ToPeriod;
                        readingInfo.Depth = specializedContent.DepthDays;
                        readingInfo.LoadProfileSamplingKind = TammMobileWorkOrderLoadProfileSamplingKind.QuarterHour;
                        readingInfo.QuarterHourLoadProfilePhysicalQuantities = specializedContent.LoadProfilePhysicalQuantities;
                    }
                    break;
            }

            TammMobileWorkOrderReadingParametersV1 readingParameters = new TammMobileWorkOrderReadingParametersV1();
            readingParameters.Informations = new List<TammMobileWorkOrderReadingParameterInfoV1>();
            readingParameters.Informations.Add(readingInfo);


            TammMobileWorkOrderExecutionDataV1 executiondata = new TammMobileWorkOrderExecutionDataV1();
            executiondata.ReadingParameters = readingParameters;

            mobWorkOrder.ExecutionData = executiondata;

            return mobWorkOrder;
        }

        public TammMobileWorkOrderV1 Build(string workOrderId, string companyId, WorkOrderRequestBaseInfoV1 request, WorkOrderSupplyReductionForArrearageElectricContentExtendedV1 specializedContent, TammMobileDeviceV1 device, DeviceSecurityKeysV1 deviceKeys)
        {
            TammMobileWorkOrderV1 mobWorkOrder = BuildCoreData(workOrderId, companyId, request, device, deviceKeys, null, null, null);
            mobWorkOrder.Device.SerialNumber = request.DeviceSerialNumber;

            TammMobileWorkOrderProgrammingParametersV1 parameters = new TammMobileWorkOrderProgrammingParametersV1();
            TammMobileWorkOrderV1MappingHelper.FillProgrammingParametersFromRequest(parameters, request, specializedContent);

            TammMobileWorkOrderExecutionDataV1 executiondata = new TammMobileWorkOrderExecutionDataV1();
            executiondata.ProgrammingParameters = parameters;
            executiondata.ExecutionStrategyCode = specializedContent.ExecutionStrategyCode;


            mobWorkOrder.ExecutionData = executiondata;

            return mobWorkOrder;
        }

        public TammMobileWorkOrderV1 Build(string workOrderId, string companyId, WorkOrderRequestBaseInfoV1 request, WorkOrderSupplyDisconnectionForArrearageElectricContentExtendedV1 specializedContent, TammMobileDeviceV1 device, DeviceSecurityKeysV1 deviceKeys)
        {
            TammMobileWorkOrderV1 mobWorkOrder = BuildCoreData(workOrderId, companyId, request, device, deviceKeys, null, null, null);
            mobWorkOrder.Device.SerialNumber = request.DeviceSerialNumber;

            TammMobileWorkOrderProgrammingParametersV1 parameters = new TammMobileWorkOrderProgrammingParametersV1();
            TammMobileWorkOrderV1MappingHelper.FillProgrammingParametersFromRequest(parameters, request, specializedContent);

            TammMobileWorkOrderExecutionDataV1 executiondata = new TammMobileWorkOrderExecutionDataV1();
            executiondata.ProgrammingParameters = parameters;
            executiondata.ExecutionStrategyCode = specializedContent.ExecutionStrategyCode;

            mobWorkOrder.ExecutionData = executiondata;

            return mobWorkOrder;
        }

        public TammMobileWorkOrderV1 Build(string workOrderId, string companyId, WorkOrderRequestBaseInfoV1 request, WorkOrderSupplyActivationPostArrearageElectricContentExtendedV1 specializedContent, TammMobileDeviceV1 device, DeviceSecurityKeysV1 deviceKeys)
        {
            TammMobileWorkOrderV1 mobWorkOrder = BuildCoreData(workOrderId, companyId, request, device, deviceKeys, null, null, null);
            mobWorkOrder.Device.SerialNumber = request.DeviceSerialNumber;

            TammMobileWorkOrderProgrammingParametersV1 parameters = new TammMobileWorkOrderProgrammingParametersV1();
            TammMobileWorkOrderV1MappingHelper.FillProgrammingParametersFromRequest(parameters, request, specializedContent);

            TammMobileWorkOrderExecutionDataV1 executiondata = new TammMobileWorkOrderExecutionDataV1();
            executiondata.ProgrammingParameters = parameters;
            executiondata.ExecutionStrategyCode = specializedContent.ExecutionStrategyCode;

            mobWorkOrder.ExecutionData = executiondata;

            return mobWorkOrder;
        }

        public TammMobileWorkOrderV1 Build(string workOrderId, string companyId, WorkOrderRequestBaseInfoV1 request, WorkOrderInstallationElectricContentExtendedV1 specializedContent, TammMobileDeviceV1 additionalDevice, DeviceSecurityKeysV1 additionalDeviceKeys)
        {
            TammMobileWorkOrderV1 mobWorkOrder = BuildCoreData(workOrderId, companyId, request, null, null, additionalDevice, additionalDeviceKeys, null);
            mobWorkOrder.AdditionalDevice.SerialNumber = request.DeviceSerialNumber;

            TammMobileWorkOrderProgrammingParametersV1 parameters = new TammMobileWorkOrderProgrammingParametersV1();
            TammMobileWorkOrderV1MappingHelper.FillProgrammingParametersFromRequest(parameters, request, specializedContent);

            TammMobileWorkOrderExecutionDataV1 additionalExecutiondata = new TammMobileWorkOrderExecutionDataV1();
            additionalExecutiondata.ProgrammingParameters = parameters;
            additionalExecutiondata.ExecutionStrategyCode = specializedContent.ExecutionStrategyCode;

            mobWorkOrder.AdditionalExecutionData = additionalExecutiondata;

            return mobWorkOrder;
        }

        public TammMobileWorkOrderV1 Build(string workOrderId, string companyId, WorkOrderRequestBaseInfoV1 request, WorkOrderRemovalElectricContentExtendedV1 specializedContent, TammMobileDeviceV1 device, DeviceSecurityKeysV1 deviceKeys)
        {
            TammMobileWorkOrderV1 mobWorkOrder = BuildCoreData(workOrderId, companyId, request, device, deviceKeys, null, null, null);
            mobWorkOrder.Device.SerialNumber = request.DeviceSerialNumber;

            TammMobileWorkOrderProgrammingParametersV1 parameters = new TammMobileWorkOrderProgrammingParametersV1();
            TammMobileWorkOrderV1MappingHelper.FillProgrammingParametersFromRequest(parameters, request, specializedContent);

            TammMobileWorkOrderExecutionDataV1 additionalExecutiondata = new TammMobileWorkOrderExecutionDataV1();
            additionalExecutiondata.ProgrammingParameters = parameters;

            return mobWorkOrder;
        }

        public TammMobileWorkOrderV1 Build(string workOrderId, string companyId, WorkOrderRequestBaseInfoV1 request, WorkOrderShiftingElectricContentExtendedV1 specializedContent, TammMobileDeviceV1 device, DeviceSecurityKeysV1 deviceKeys)
        {
            TammMobileWorkOrderV1 mobWorkOrder = BuildCoreData(workOrderId, companyId, request, device, deviceKeys, device, deviceKeys, null);
            mobWorkOrder.Device.SerialNumber = request.DeviceSerialNumber;
            mobWorkOrder.AdditionalDevice.SerialNumber = request.DeviceSerialNumber;

            TammMobileWorkOrderProgrammingParametersV1 installationParameters = new TammMobileWorkOrderProgrammingParametersV1();
            TammMobileWorkOrderV1MappingHelper.FillProgrammingParametersFromRequest(installationParameters, request, specializedContent);

            TammMobileWorkOrderExecutionDataV1 additionalExecutionData = new TammMobileWorkOrderExecutionDataV1();
            additionalExecutionData.ProgrammingParameters = installationParameters;
            additionalExecutionData.ExecutionStrategyCode = specializedContent.ExecutionStrategyCode;

            mobWorkOrder.AdditionalExecutionData = additionalExecutionData;

            return mobWorkOrder;
        }

        public TammMobileWorkOrderV1 Build(string workOrderId, string companyId, WorkOrderRequestBaseInfoV1 request, IWorkOrderSubstitutionElectricContentExtendedV1 specializedContent, TammMobileDeviceV1 device, DeviceSecurityKeysV1 deviceKeys, TammMobileDeviceV1 additionalDevice, DeviceSecurityKeysV1 additionalDeviceKeys)
        {
            TammMobileWorkOrderV1 mobWorkOrder = BuildCoreData(workOrderId, companyId, request, device, deviceKeys, additionalDevice, additionalDeviceKeys, null);
            mobWorkOrder.Device.SerialNumber = request.DeviceSerialNumber;

            TammMobileWorkOrderProgrammingParametersV1 installationParameters = new TammMobileWorkOrderProgrammingParametersV1();
            TammMobileWorkOrderV1MappingHelper.FillProgrammingParametersFromRequest(installationParameters, request, specializedContent);

            TammMobileWorkOrderExecutionDataV1 additionalExecutionData = new TammMobileWorkOrderExecutionDataV1();
            additionalExecutionData.ProgrammingParameters = installationParameters;
            additionalExecutionData.ExecutionStrategyCode = specializedContent.ExecutionStrategyCode;

            mobWorkOrder.AdditionalExecutionData = additionalExecutionData;

            return mobWorkOrder;
        }

        public TammMobileWorkOrderV1 Build(string workOrderId, string companyId, WorkOrderRequestBaseInfoV1 request, WorkOrderEmergencySubstitutionElectricContentExtendedV1 specializedContent, TammMobileDeviceV1 additionalDevice, DeviceSecurityKeysV1 additionalDeviceKeys)
        {
            TammMobileWorkOrderV1 mobWorkOrder = BuildCoreData(workOrderId, companyId, request, null, null, additionalDevice, additionalDeviceKeys, null);
            mobWorkOrder.AdditionalDevice.SerialNumber = request.DeviceSerialNumber;

            return mobWorkOrder;
        }

        private TammMobileWorkOrderV1 BuildCoreData(string workOrderId, string companyId, WorkOrderRequestBaseInfoV1 request, TammMobileDeviceV1 device, DeviceSecurityKeysV1 deviceKeys, TammMobileDeviceV1 additionalDevice, DeviceSecurityKeysV1 additionalDeviceKeys, string activityCode)
        {
            TammMobileWorkOrderV1 mobWorkOrder = new TammMobileWorkOrderV1();

            TammMobileWorkOrderDeviceV1 mobDevice = new TammMobileWorkOrderDeviceV1();
            TammMobileDeviceSecurityKeysV1 mobSecurityKeys = new TammMobileDeviceSecurityKeysV1();
            TammMobileWorkOrderDeviceV1 mobAdditionalDevice = new TammMobileWorkOrderDeviceV1();
            TammMobileDeviceSecurityKeysV1 mobAdditionalSecurityKeys = new TammMobileDeviceSecurityKeysV1();

            mobWorkOrder.Id = workOrderId;
            mobWorkOrder.CompanyId = companyId;

            if (!activityCode.IsNullOrWhiteSpace())
            {
                var activityCodes = new List<string>();
                activityCodes.Add(activityCode);

                mobWorkOrder.ActivityCodes = activityCodes;
            }

            if (request != null)
            {
                mobWorkOrder.ExternalCompanyCode = request.ExternalCompanyCode;
                mobWorkOrder.ExternalId = request.ExternalId;
                mobWorkOrder.ExternalActivityCode = request.ExternalActivityCode;
                mobWorkOrder.Code = TammMobileWorkOrderV1MappingHelper.MapMdmWorkOrderCodeToTammMobileWorkOrderCode(request.Code);
                mobWorkOrder.SupplyPointCode = request.SupplyPointCode;
                mobWorkOrder.Service = request.Service;
            }


            TammMobileWorkOrderV1MappingHelper.FillDeviceData(mobDevice, device);
            TammMobileWorkOrderV1MappingHelper.FillDeviceKeysData(mobSecurityKeys, deviceKeys);
            mobDevice.SecurityKeys = mobSecurityKeys;

            TammMobileWorkOrderV1MappingHelper.FillDeviceData(mobAdditionalDevice, additionalDevice);
            TammMobileWorkOrderV1MappingHelper.FillDeviceKeysData(mobAdditionalSecurityKeys, additionalDeviceKeys);
            mobAdditionalDevice.SecurityKeys = mobAdditionalSecurityKeys;


            if(request?.Service != null)
            {
                mobDevice.Service = request.Service.Value;
                mobAdditionalDevice.Service = request.Service.Value;
            }

            mobWorkOrder.Device = mobDevice;
            mobWorkOrder.AdditionalDevice = mobAdditionalDevice;

            return mobWorkOrder;
        }

        public bool HasKeys(TammMobileWorkOrderV1 workOrder, TammMobileDeviceManufacturerKind manufacturer)
        {
            bool hasKeys;

            if (manufacturer == TammMobileDeviceManufacturerKind.Enel)
            {
                var device = workOrder.Device;
                var additionalDevice = workOrder.AdditionalDevice;

                switch (workOrder.Code)
                {
                    case MdmWorkOrderCode.Installation:
                    case MdmWorkOrderCode.EmergencySubstitution:
                    case MdmWorkOrderCode.EmergencyInstallation:
                        hasKeys = !(additionalDevice?.SecurityKeys?.Token).IsNullOrWhiteSpace();
                        break;

                    default:
                        hasKeys = !(device?.SecurityKeys?.Token).IsNullOrWhiteSpace() && (!(device?.SecurityKeys?.InstallerKey).IsNullOrWhiteSpace() || !(device?.SecurityKeys?.K2).IsNullOrWhiteSpace());
                        break;
                }
            }
            else
                hasKeys = true;

            return hasKeys;
        }

        public CommandRequestContentV1 ExtractCommandRequestContent(TammMobileActivityOutcomeV1 activityOutcome)
        {
            CommandRequestContentV1 requestContent = null;

            if (activityOutcome != null && activityOutcome.DeviceCommunicationSession != null)
            {
                requestContent = new CommandRequestContentV1();

                var session = activityOutcome.DeviceCommunicationSession;
                switch (session.Protocol)
                {
                    case TammMobileDeviceProtocolKind.EnelSmpr:
                    default:
                        {
                            requestContent.Target = MdmCommandRequestTarget.EnelSmpr;
                            var deviceCommunicationRawValues = session.DeviceCommunications.Where(x => x.RequestRawContent != null && !x.RequestRawContent.Value.IsNullOrEmpty()).Select(x => x.RequestRawContent.Value);
                            requestContent.Raw = TammMobileWorkOrderV1MappingHelper.MapDeviceCommunicationRawValuesToMdmRawValue(deviceCommunicationRawValues, UnitOfWork.Context);
                        }
                        break;
                }
            }

            return requestContent;
        }

        public CommandOutcomeContentV1 ExtractCommandOutcomeContent(TammMobileActivityOutcomeV1 activityOutcome)
        {
            CommandOutcomeContentV1 outcomeContent = null;

            if (activityOutcome != null && activityOutcome.DeviceCommunicationSession != null)
            {
                outcomeContent = new CommandOutcomeContentV1();

                var session = activityOutcome.DeviceCommunicationSession;
                switch (session.Protocol)
                {
                    case TammMobileDeviceProtocolKind.EnelSmpr:
                        {
                            outcomeContent.Source = MdmCommandOutcomeSource.EnelSmpr;
                            var deviceCommunicationRawValues = session.DeviceCommunications.Where(x => x.ResponseRawContent != null && !x.ResponseRawContent.Value.IsNullOrEmpty()).Select(x => x.ResponseRawContent.Value);
                            outcomeContent.Raw = TammMobileWorkOrderV1MappingHelper.MapDeviceCommunicationRawValuesToMdmRawValue(deviceCommunicationRawValues, UnitOfWork.Context);
                        }
                        break;

                    default:
                        //Nothing todo yet
                        break;

                }
            }

            return outcomeContent;
        }

        [Obsolete]
        public List<ReadingV1> TryExtractReadings(TammMobileActivityOutcomeV1 activityOutcome, DateTime? receivingDate)
        {
            var readings = new List<ReadingV1>();

            try
            {
                readings = TammMobileWorkOrderV1MappingHelper.MapToReadingV1(activityOutcome, receivingDate, UnitOfWork.Context);
            }
            catch (Exception ex)
            {
                _ = ex;
                UnitOfWork.Logger.WriteError(ex);
            }

            return readings;
        }

        public List<InternalReadingRawDataV1> TryExtractRawReadings(TammMobileActivityOutcomeV1 activityOutcome)
        {
            var rawReadings = new List<InternalReadingRawDataV1>();

            try
            {
                rawReadings = TammMobileActivityOutcomeV1Helper.ExtractRawReadings(activityOutcome);
            }
            catch (Exception ex)
            {
                _ = ex;
                UnitOfWork.Logger.WriteError(ex);
            }

            return rawReadings;
        }

        public List<InternalQuarterHourLoadProfileRawDataV1> TryExtractRawQuarterHourLoadProfiles(TammMobileActivityOutcomeV1 activityOutcome)
        {
            var rawLoadProfiles = new List<InternalQuarterHourLoadProfileRawDataV1>();

            try
            {
                rawLoadProfiles = TammMobileActivityOutcomeV1Helper.ExtractRawQuarterHourLoadProfiles(activityOutcome);
            }
            catch (Exception ex)
            {
                _ = ex;
                UnitOfWork.Logger.WriteError(ex);
            }

            return rawLoadProfiles;
        }

        public TammMobileWorkOrderV1 Build(string workOrderId, string companyId, WorkOrderRequestBaseInfoV1 request, WorkOrderValveClosingGasContentExtendedV1 specializedContent, TammMobileDeviceV1 device, DeviceSecurityKeysV1 deviceKeys)
        {
            TammMobileWorkOrderV1 mobWorkOrder = BuildCoreData(workOrderId, companyId, request, device, deviceKeys, null, null, null);
            mobWorkOrder.Device.SerialNumber = request.DeviceSerialNumber;

            var parameters = new TammMobileWorkOrderProgrammingParametersV1();

            TammMobileWorkOrderExecutionDataV1 executiondata = new TammMobileWorkOrderExecutionDataV1();
            executiondata.ProgrammingParameters = parameters;

            mobWorkOrder.ExecutionData = executiondata;

            return mobWorkOrder;
        }

        public TammMobileWorkOrderV1 Build(string workOrderId, string companyId, WorkOrderRequestBaseInfoV1 request, WorkOrderValveOpeningAuthorizationGasContentExtendedV1 specializedContent, TammMobileDeviceV1 device, DeviceSecurityKeysV1 deviceKeys)
        {
            TammMobileWorkOrderV1 mobWorkOrder = BuildCoreData(workOrderId, companyId, request, device, deviceKeys, null, null, null);
            mobWorkOrder.Device.SerialNumber = request.DeviceSerialNumber;

            var parameters = new TammMobileWorkOrderProgrammingParametersV1();

            TammMobileWorkOrderExecutionDataV1 executiondata = new TammMobileWorkOrderExecutionDataV1();
            executiondata.ProgrammingParameters = parameters;

            mobWorkOrder.ExecutionData = executiondata;

            return mobWorkOrder;
        }

        public TammMobileWorkOrderV1 Build(string workOrderId, string companyId, WorkOrderRequestBaseInfoV1 request, WorkOrderTotalizersReading269GasContentExtendedV1 specializedContent, TammMobileDeviceV1 device, DeviceSecurityKeysV1 deviceKeys)
        {
            TammMobileWorkOrderV1 mobWorkOrder = BuildCoreData(workOrderId, companyId, request, device, deviceKeys, null, null, null);
            mobWorkOrder.Device.SerialNumber = request.DeviceSerialNumber;

            var parameters = new TammMobileWorkOrderProgrammingParametersV1();

            TammMobileWorkOrderExecutionDataV1 executiondata = new TammMobileWorkOrderExecutionDataV1();
            executiondata.ProgrammingParameters = parameters;

            mobWorkOrder.ExecutionData = executiondata;

            return mobWorkOrder;
        }
    }
}
