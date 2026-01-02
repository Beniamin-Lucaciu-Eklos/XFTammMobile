using System;
using System.Collections.Generic;
using System.Linq;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.Services;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Commands;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Commands.ElectricContents;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Devices.Security;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Security;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.TammMobile.WorkOrders;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.WarehouseDevices;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkOrders;
using Terranova.Tamm.Abstractions;
using Terranova.Tamm.Abstractions.Devices.TammMobile;
using Terranova.Tamm.Abstractions.V1.Commands.Tariff;
using Terranova.WebApi.Query.V1;

namespace Terranova.EIP.Plugin.MDM.BL.Services.V1.TammMobile.WorkOrders
{
    public class TammMobileWorkOrderV1Service : MdmV1Service<IMdmUnitOfWork>, ITammMobileWorkOrderV1Service
    {
        private readonly ITammMobileWorkOrderV1Repository _tammMobileRepository;

        public TammMobileWorkOrderV1Service(ITammMobileWorkOrderV1Repository repoTammMobileWorkOrder)
        {
            _tammMobileRepository = repoTammMobileWorkOrder;
        }

        protected override void OnUnitOfWorkChange()
        {
            base.OnUnitOfWorkChange();

            _tammMobileRepository.UnitOfWork = UnitOfWork;
        }

        public InternalTammMobileWorkOrderV1 BuildWorkForceOrder(string workOrderId, string companyId, WorkOrderRequestBaseInfoV1 request)
        {
            TammMobileWorkOrderV1 tammMobileWorkOrder = null;
            bool? hasKeys = null;
            DeviceSecurityKeysSearchOutcomeV1 deviceKeysSearchOutcome = null;

            object workOrderContent = WorkOrderContentV1Extensions.DeserializeWorkOrderContent(request.Service.Value, request.Code, request.Content, UnitOfWork.Context);

            //TODO: utilizzare plugin per discriminare enel da altro
            if (request.Service.Value == MdmServiceKind.Electric)
            {
                TammMobileDeviceV1 installedDevice = null;

                if (!request.DeviceSerialNumber.IsNullOrEmpty())
                {
                    installedDevice = SafeTammMobileDeviceSearch(request.Service.Value, request.DeviceSerialNumber);
                }

                var defaultWoSettings = UnitOfWork.Framework.LoadDefaultCommandSettings(companyId);

                switch (request.Code)
                {
                    case MdmWorkOrderCode.SupplyActivation:
                        {
                            var specializedContent = (WorkOrderSupplyActivationElectricContentExtendedV1)workOrderContent;

                            FillSpecializedContentWithSupplyPointTariffConfigurationIfNeeded(specializedContent, request.SupplyPointCode, request.Service.Value);
                            specializedContent.FillSpecializedContentWithDefaultData(defaultWoSettings);

                            uint numberOfTokenValidityDays = specializedContent.NumberOfTokenValidityDays ?? MdmConstants.NumberOfTokenValidityDaysForMainWorkOrder;
                            deviceKeysSearchOutcome = BuildSecurityKeysForEnelMeter(companyId, request.SupplyPointCode, request.DeviceSerialNumber, numberOfTokenValidityDays, true);

                            tammMobileWorkOrder = _tammMobileRepository.Build(workOrderId, companyId, request, specializedContent, installedDevice, deviceKeysSearchOutcome?.DeviceSecurityKeys);
                        }
                        break;

                    case MdmWorkOrderCode.ContractDataVariations:
                        {
                            var specializedContent = (WorkOrderContractDataVariationsElectricContentExtendedV1)workOrderContent;

                            FillSpecializedContentWithSupplyPointTariffConfigurationIfNeeded(specializedContent, request.SupplyPointCode, request.Service.Value);
                            specializedContent.FillSpecializedContentWithDefaultData(defaultWoSettings);

                            uint numberOfTokenValidityDays = specializedContent.NumberOfTokenValidityDays ?? MdmConstants.NumberOfTokenValidityDaysForMainWorkOrder;
                            deviceKeysSearchOutcome = BuildSecurityKeysForEnelMeter(companyId, request.SupplyPointCode, request.DeviceSerialNumber, numberOfTokenValidityDays, true);

                            tammMobileWorkOrder = _tammMobileRepository.Build(workOrderId, companyId, request, specializedContent, installedDevice, deviceKeysSearchOutcome?.DeviceSecurityKeys);
                        }
                        break;

                    case MdmWorkOrderCode.SupplyDisconnection:
                        {
                            var specializedContent = (WorkOrderSupplyDisconnectionElectricContentExtendedV1)workOrderContent;

                            FillSpecializedContentWithSupplyPointTariffConfigurationIfNeeded(specializedContent, request.SupplyPointCode, request.Service.Value);
                            specializedContent.FillSpecializedContentWithDefaultData(defaultWoSettings);

                            uint numberOfTokenValidityDays = specializedContent.NumberOfTokenValidityDays ?? MdmConstants.NumberOfTokenValidityDaysForMainWorkOrder;
                            deviceKeysSearchOutcome = BuildSecurityKeysForEnelMeter(companyId, request.SupplyPointCode, request.DeviceSerialNumber, numberOfTokenValidityDays, true);

                            tammMobileWorkOrder = _tammMobileRepository.Build(workOrderId, companyId, request, specializedContent, installedDevice, deviceKeysSearchOutcome?.DeviceSecurityKeys);
                        }
                        break;


                    case MdmWorkOrderCode.AccountTransfer:
                        {
                            var specializedContent = (WorkOrderAccountTransferElectricContentExtendedV1)workOrderContent;

                            specializedContent.FillSpecializedContentWithDefaultData(defaultWoSettings);

                            uint numberOfTokenValidityDays = specializedContent.NumberOfTokenValidityDays ?? MdmConstants.NumberOfTokenValidityDaysForMainWorkOrder;
                            deviceKeysSearchOutcome = BuildSecurityKeysForEnelMeter(companyId, request.SupplyPointCode, request.DeviceSerialNumber, numberOfTokenValidityDays, true);

                            tammMobileWorkOrder = _tammMobileRepository.Build(workOrderId, companyId, request, specializedContent, installedDevice, deviceKeysSearchOutcome?.DeviceSecurityKeys);
                        }
                        break;

                    case MdmWorkOrderCode.DeviceReprogramming:
                        {

                            var specializedContent = (WorkOrderDeviceReprogrammingElectricContentExtendedV1)workOrderContent;
                            uint numberOfTokenValidityDays = specializedContent.NumberOfTokenValidityDays ?? MdmConstants.NumberOfTokenValidityDaysForMainWorkOrder;
                            deviceKeysSearchOutcome = BuildSecurityKeysForEnelMeter(companyId, request.SupplyPointCode, request.DeviceSerialNumber, numberOfTokenValidityDays, true);

                            if (specializedContent.Commands != null && specializedContent.Commands.Count > 0)
                            {
                                CommandContentV1 command = specializedContent.Commands.FirstOrDefault();

                                switch (command.Code)
                                {
                                    case MdmCommandCode.DeviceReprogramming:
                                        {
                                            var commandContent = command.Raw.DeserializeJson<DeviceReprogrammingElectricCommandContentExtendedV1>(UnitOfWork.Context);

                                            FillSpecializedContentWithSupplyPointTariffConfigurationIfNeeded(commandContent, request.SupplyPointCode, request.Service.Value);
                                            commandContent.FillSpecializedContentWithDefaultData(defaultWoSettings);

                                            tammMobileWorkOrder = _tammMobileRepository.Build(workOrderId, companyId, request, specializedContent, commandContent, installedDevice, deviceKeysSearchOutcome?.DeviceSecurityKeys);
                                        }
                                        break;

                                    case MdmCommandCode.DeviceDisplayReprogramming:
                                        {
                                            var commandContent = command.Raw.DeserializeJson<DeviceDisplayReprogrammingElectricCommandContentExtendedV1>(UnitOfWork.Context);

                                            FillSpecializedContentWithSupplyPointTariffConfigurationIfNeeded(commandContent, request.SupplyPointCode, request.Service.Value);
                                            commandContent.FillSpecializedContentWithDefaultData(defaultWoSettings);

                                            tammMobileWorkOrder = _tammMobileRepository.Build(workOrderId, companyId, request, specializedContent, commandContent, installedDevice, deviceKeysSearchOutcome?.DeviceSecurityKeys);
                                        }
                                        break;

                                    case MdmCommandCode.DeviceDisplayLanguageReprogramming:
                                        {
                                            var commandContent = command.Raw.DeserializeJson<DeviceDisplayLanguageReprogrammingElectricCommandContentExtendedV1>(UnitOfWork.Context);

                                            commandContent.FillSpecializedContentWithDefaultData(defaultWoSettings);

                                            tammMobileWorkOrder = _tammMobileRepository.Build(workOrderId, companyId, request, specializedContent, commandContent, installedDevice, deviceKeysSearchOutcome?.DeviceSecurityKeys);
                                        }
                                        break;

                                    case MdmCommandCode.TariffReprogramming:
                                        {
                                            var commandContent = command.Raw.DeserializeJson<TariffReprogrammingElectricCommandContentExtendedV1>(UnitOfWork.Context);

                                            FillSpecializedContentWithSupplyPointTariffConfigurationIfNeeded(commandContent, request.SupplyPointCode, request.Service.Value);
                                            commandContent.FillSpecializedContentWithDefaultData(defaultWoSettings);

                                            tammMobileWorkOrder = _tammMobileRepository.Build(workOrderId, companyId, request, specializedContent, commandContent, installedDevice, deviceKeysSearchOutcome?.DeviceSecurityKeys);
                                        }
                                        break;

                                    case MdmCommandCode.DiagnosticsReset:
                                        {
                                            var commandContent = command.Raw.DeserializeJson<DiagnosticsResetElectricCommandContentExtendedV1>(UnitOfWork.Context);

                                            tammMobileWorkOrder = _tammMobileRepository.Build(workOrderId, companyId, request, specializedContent, commandContent, installedDevice, deviceKeysSearchOutcome?.DeviceSecurityKeys);
                                        }
                                        break;

                                    default:
                                        throw new TrnNotSupportedException($"Unable to build work force order: code {request.Code} with command code {command.Code} for Service {request.Service} not implemented yet!");
                                }
                            }

                        }
                        break;

                    case MdmWorkOrderCode.DataReading:
                        {
                            var specializedContent = (WorkOrderDataReadingElectricContentExtendedV1)workOrderContent;

                            uint numberOfTokenValidityDays = specializedContent.NumberOfTokenValidityDays ?? MdmConstants.NumberOfTokenValidityDaysForMainWorkOrder;
                            deviceKeysSearchOutcome = BuildSecurityKeysForEnelMeter(companyId, request.SupplyPointCode, request.DeviceSerialNumber, numberOfTokenValidityDays, true);

                            tammMobileWorkOrder = _tammMobileRepository.Build(workOrderId, companyId, request, specializedContent, installedDevice, deviceKeysSearchOutcome?.DeviceSecurityKeys);
                        }
                        break;

                    case MdmWorkOrderCode.DeviceDataReading:
                        {
                            var specializedContent = (WorkOrderDeviceDataReadingElectricContentExtendedV1)workOrderContent;

                            specializedContent.FillSpecializedContentWithDefaultData(defaultWoSettings);

                            uint numberOfTokenValidityDays = specializedContent.NumberOfTokenValidityDays ?? MdmConstants.NumberOfTokenValidityDaysForMainWorkOrder;
                            deviceKeysSearchOutcome = BuildSecurityKeysForEnelMeter(companyId, request.SupplyPointCode, request.DeviceSerialNumber, numberOfTokenValidityDays, true);

                            tammMobileWorkOrder = _tammMobileRepository.Build(workOrderId, companyId, request, specializedContent, installedDevice, deviceKeysSearchOutcome?.DeviceSecurityKeys);
                        }
                        break;

                    case MdmWorkOrderCode.SupplyReductionForArrearage:
                        {
                            var specializedContent = (WorkOrderSupplyReductionForArrearageElectricContentExtendedV1)workOrderContent;

                            FillSpecializedContentWithSupplyPointTariffConfigurationIfNeeded(specializedContent, request.SupplyPointCode, request.Service.Value);
                            specializedContent.FillSpecializedContentWithDefaultData(defaultWoSettings);

                            uint numberOfTokenValidityDays = specializedContent.NumberOfTokenValidityDays ?? MdmConstants.NumberOfTokenValidityDaysForMainWorkOrder;
                            deviceKeysSearchOutcome = BuildSecurityKeysForEnelMeter(companyId, request.SupplyPointCode, request.DeviceSerialNumber, numberOfTokenValidityDays, true);

                            tammMobileWorkOrder = _tammMobileRepository.Build(workOrderId, companyId, request, specializedContent, installedDevice, deviceKeysSearchOutcome?.DeviceSecurityKeys);
                        }
                        break;

                    case MdmWorkOrderCode.SupplyDisconnectionForArrearage:
                        {
                            var specializedContent = (WorkOrderSupplyDisconnectionForArrearageElectricContentExtendedV1)workOrderContent;

                            FillSpecializedContentWithSupplyPointTariffConfigurationIfNeeded(specializedContent, request.SupplyPointCode, request.Service.Value);
                            specializedContent.FillSpecializedContentWithDefaultData(defaultWoSettings);

                            uint numberOfTokenValidityDays = specializedContent.NumberOfTokenValidityDays ?? MdmConstants.NumberOfTokenValidityDaysForMainWorkOrder;
                            deviceKeysSearchOutcome = BuildSecurityKeysForEnelMeter(companyId, request.SupplyPointCode, request.DeviceSerialNumber, numberOfTokenValidityDays, true);

                            tammMobileWorkOrder = _tammMobileRepository.Build(workOrderId, companyId, request, specializedContent, installedDevice, deviceKeysSearchOutcome?.DeviceSecurityKeys);
                        }
                        break;

                    case MdmWorkOrderCode.SupplyActivationPostArrearage:
                        {
                            var specializedContent = (WorkOrderSupplyActivationPostArrearageElectricContentExtendedV1)workOrderContent;

                            FillSpecializedContentWithSupplyPointTariffConfigurationIfNeeded(specializedContent, request.SupplyPointCode, request.Service.Value);
                            specializedContent.FillSpecializedContentWithDefaultData(defaultWoSettings);

                            uint numberOfTokenValidityDays = specializedContent.NumberOfTokenValidityDays ?? MdmConstants.NumberOfTokenValidityDaysForMainWorkOrder;
                            deviceKeysSearchOutcome = BuildSecurityKeysForEnelMeter(companyId, request.SupplyPointCode, request.DeviceSerialNumber, numberOfTokenValidityDays, true);

                            tammMobileWorkOrder = _tammMobileRepository.Build(workOrderId, companyId, request, specializedContent, installedDevice, deviceKeysSearchOutcome?.DeviceSecurityKeys);
                        }
                        break;

                    case MdmWorkOrderCode.Installation:
                        {
                            var specializedContent = (WorkOrderInstallationElectricContentExtendedV1)workOrderContent;

                            FillSpecializedContentWithSupplyPointTariffConfigurationIfNeeded(specializedContent, request.SupplyPointCode, request.Service.Value);
                            specializedContent.FillSpecializedContentWithDefaultData(defaultWoSettings);

                            uint numberOfTokenValidityDays = specializedContent.NumberOfTokenValidityDays ?? MdmConstants.NumberOfTokenValidityDaysForMainWorkOrder;
                            deviceKeysSearchOutcome = BuildSecurityKeysForEnelMeter(companyId, request.SupplyPointCode, request.DeviceSerialNumber, numberOfTokenValidityDays, !request.DeviceSerialNumber.IsNullOrWhiteSpace());

                            tammMobileWorkOrder = _tammMobileRepository.Build(workOrderId, companyId, request, specializedContent, installedDevice, deviceKeysSearchOutcome?.DeviceSecurityKeys);
                        }
                        break;

                    case MdmWorkOrderCode.Removal:
                        {
                            var specializedContent = (WorkOrderRemovalElectricContentExtendedV1)workOrderContent;

                            specializedContent.FillSpecializedContentWithDefaultData(defaultWoSettings);

                            uint numberOfTokenValidityDays = specializedContent.NumberOfTokenValidityDays ?? MdmConstants.NumberOfTokenValidityDaysForMainWorkOrder;
                            deviceKeysSearchOutcome = BuildSecurityKeysForEnelMeter(companyId, request.SupplyPointCode, request.DeviceSerialNumber, numberOfTokenValidityDays, true);

                            tammMobileWorkOrder = _tammMobileRepository.Build(workOrderId, companyId, request, specializedContent, installedDevice, deviceKeysSearchOutcome?.DeviceSecurityKeys);
                        }
                        break;

                    case MdmWorkOrderCode.Shifting:
                        {
                            var specializedContent = (WorkOrderShiftingElectricContentExtendedV1)workOrderContent;

                            FillSpecializedContentWithSupplyPointTariffConfigurationIfNeeded(specializedContent, request.SupplyPointCode, request.Service.Value);
                            specializedContent.FillSpecializedContentWithDefaultData(defaultWoSettings);

                            uint numberOfTokenValidityDays = specializedContent.NumberOfTokenValidityDays ?? MdmConstants.NumberOfTokenValidityDaysForMainWorkOrder;
                            deviceKeysSearchOutcome = BuildSecurityKeysForEnelMeter(companyId, request.SupplyPointCode, request.DeviceSerialNumber, numberOfTokenValidityDays, true);

                            tammMobileWorkOrder = _tammMobileRepository.Build(workOrderId, companyId, request, specializedContent, installedDevice, deviceKeysSearchOutcome?.DeviceSecurityKeys);
                        }
                        break;

                    case MdmWorkOrderCode.Substitution:
                    case MdmWorkOrderCode.UnplannedSubstitution:
                    case MdmWorkOrderCode.SubstitutionWithoutReprogramming:
                        {
                            var specializedContent = (IWorkOrderSubstitutionElectricContentExtendedV1)workOrderContent;

                            FillSpecializedContentWithSupplyPointTariffConfigurationIfNeeded(specializedContent, request.SupplyPointCode, request.Service.Value);
                            specializedContent.FillSpecializedContentWithDefaultData(request.Code, defaultWoSettings);

                            uint numberOfTokenValidityDays = specializedContent.NumberOfTokenValidityDays ?? MdmConstants.NumberOfTokenValidityDaysForMainWorkOrder;
                            deviceKeysSearchOutcome = BuildSecurityKeysForEnelMeter(companyId, request.SupplyPointCode, request.DeviceSerialNumber, numberOfTokenValidityDays, true);
                            var additionalDeviceKeysSearchOutcome = BuildSecurityKeysForEnelMeter(companyId, request.SupplyPointCode, null, numberOfTokenValidityDays, false);

                            tammMobileWorkOrder = _tammMobileRepository.Build(workOrderId, companyId, request, specializedContent, installedDevice, deviceKeysSearchOutcome?.DeviceSecurityKeys, null, additionalDeviceKeysSearchOutcome?.DeviceSecurityKeys);
                        }
                        break;

                    case MdmWorkOrderCode.EmergencySubstitution:
                        {
                            var specializedContent = (WorkOrderEmergencySubstitutionElectricContentExtendedV1)workOrderContent;

                            specializedContent.FillSpecializedContentWithDefaultData(defaultWoSettings);

                            if (workOrderId.IsNullOrEmpty())
                            {
                                uint numberOfTokenValidityDays = specializedContent.NumberOfTokenValidityDays ?? MdmConstants.NumberOfTokenValidityDaysForEmergencySubstitution;
                                deviceKeysSearchOutcome = BuildSecurityKeysForEnelMeter(null, null, null, numberOfTokenValidityDays, false);

                                tammMobileWorkOrder = _tammMobileRepository.Build(null, companyId, request, specializedContent, installedDevice, deviceKeysSearchOutcome?.DeviceSecurityKeys);
                            }
                        }
                        break;

                    default:
                        throw new TrnNotSupportedException($"Unable to build work force order: code {request.Code} for Service {request.Service} not implemented yet!");
                }

                if (tammMobileWorkOrder != null)
                    hasKeys = _tammMobileRepository.HasKeys(tammMobileWorkOrder, TammMobileDeviceManufacturerKind.Enel);
            }
            else if (request.Service.Value == MdmServiceKind.Gas)
            {
                hasKeys = false;
                deviceKeysSearchOutcome = new DeviceSecurityKeysSearchOutcomeV1()
                {
                    Result = false,
                    FailureInfo = new FailureInfoV1()
                    {
                        Code = MdmErrorCode.InvalidOperation,
                    },
                    DeviceSecurityKeys = new DeviceSecurityKeysV1()
                };

                TammMobileDeviceV1 installedDevice = null;

                switch (request.Code)
                {
                    case MdmWorkOrderCode.ValveClosing:
                        {
                            var specializedContent = (WorkOrderValveClosingGasContentExtendedV1)workOrderContent;

                            tammMobileWorkOrder = _tammMobileRepository.Build(workOrderId, companyId, request, specializedContent, installedDevice, deviceKeysSearchOutcome?.DeviceSecurityKeys);
                        }
                        break;

                    case MdmWorkOrderCode.ValveOpeningAuthorization:
                        {
                            var specializedContent = (WorkOrderValveOpeningAuthorizationGasContentExtendedV1)workOrderContent;

                            tammMobileWorkOrder = _tammMobileRepository.Build(workOrderId, companyId, request, specializedContent, installedDevice, deviceKeysSearchOutcome?.DeviceSecurityKeys);
                        }
                        break;

                    case MdmWorkOrderCode.TotalizersReading269:
                        {
                            var specializedContent = (WorkOrderTotalizersReading269GasContentExtendedV1)workOrderContent;
                            
                            tammMobileWorkOrder = _tammMobileRepository.Build(workOrderId, companyId, request, specializedContent, installedDevice, deviceKeysSearchOutcome?.DeviceSecurityKeys);
                        }
                        break;
                }
            }

            var internalTammMobileWorkOrder = new InternalTammMobileWorkOrderV1()
            {
                WorkOrder = tammMobileWorkOrder,
                HasKeys = hasKeys,
                KeysSearchOutcome = deviceKeysSearchOutcome,
            };

            return internalTammMobileWorkOrder;
        }

        private void FillSpecializedContentWithSupplyPointTariffConfigurationIfNeeded(IWeekTariffConfigurationV1 specializedContent, string supplyPointCode, MdmServiceKind service)
        {
            if (!specializedContent.HasAtLeastOneConfiguration() && !supplyPointCode.IsNullOrEmpty())
            {
                var currentSupplyPointTariffConfiguration = UnitOfWork.SupplyPointInformations.Load(service, supplyPointCode, SupplyPointTariffConfigurationPeriod.Current, false, null);

                if (currentSupplyPointTariffConfiguration != null)
                {
                    specializedContent.Acquire(currentSupplyPointTariffConfiguration);
                }
            }
        }

        private DeviceSecurityKeysSearchOutcomeV1 BuildSecurityKeysForEnelMeter(string companyId, string supplyPointCode, string deviceSerialNumber, uint numberOfTokenValidityDays, bool isKeyRequired)
        {
            bool result = true;
            FailureInfoV1 failureInfo = null;

            var token = UnitOfWork.TammMobile.DeviceSecurityKeys.BuildEnelTwoBeatToken(numberOfTokenValidityDays);

            var deviceKeys = new DeviceSecurityKeysV1() { DeviceSerialNumber = deviceSerialNumber, SupplyPointCode = supplyPointCode };
            deviceKeys.SecurityKeys = new List<SecurityKeyV1>();
            deviceKeys.SecurityKeys.Add(token);

            if (isKeyRequired)
            {
                try
                {
                    var searchOnHesOutcome = SearchForSecurityKey(companyId, deviceSerialNumber, MdmServiceKind.Electric);

                    result = searchOnHesOutcome.Result;
                    failureInfo = searchOnHesOutcome.FailureInfo;

                    if (searchOnHesOutcome.Result && searchOnHesOutcome.DeviceSecurityKeys != null && searchOnHesOutcome.DeviceSecurityKeys.SecurityKeys.Count > 0)
                        deviceKeys.SecurityKeys.AddRange(searchOnHesOutcome.DeviceSecurityKeys.SecurityKeys);
                }
                catch (Exception ex)
                {
                    UnitOfWork.Logger.WriteError(ex, TammMobileLogTags.SecurityKeys, deviceSerialNumber, EnelLogTags.WebService);

                    result = false;
                    failureInfo = new FailureInfoV1()
                    {
                        Code = MdmErrorCode.CriticalServerError,
                        Message = ex.Message,
                    };
                }
            }

            var outcome = new DeviceSecurityKeysSearchOutcomeV1()
            {
                Result = result,
                DeviceSecurityKeys = deviceKeys,
                FailureInfo = failureInfo,
            };

            return outcome;
        }

        private DeviceSecurityKeysSearchOutcomeV1 SearchForSecurityKey(string companyId, string deviceSerialNumber, MdmServiceKind service)
        {
            var plugin = UnitOfWork.Masterfiles.LoadHesPluginByDeviceSerialNumberOrCompanyDefault(deviceSerialNumber, companyId);

            var searchOnHesOutcome = UnitOfWork.TammMobile.DeviceSecurityKeys.Search(plugin, service, new DeviceSecurityKeysV1Filters { DeviceSerialNumber = new TrnStringFilter(deviceSerialNumber), Kind = new TrnEnumArrayFilter<MdmSecurityKeyKind>(MdmSecurityKeyKind.Installer, MdmSecurityKeyKind.Management, MdmSecurityKeyKind.Password, MdmSecurityKeyKind.K1, MdmSecurityKeyKind.K2) }, new TrnSearchSettingsV1());

            var outcome = DeviceSecurityKeysSearchOutcomeV1.BuildFromSearchOnHesOutcome(searchOnHesOutcome);

            return outcome;
        }

        public TammMobileDeviceV1 SafeTammMobileDeviceSearch(MdmServiceKind service, string deviceSerialNumber)
        {
            WarehouseDeviceV1 device = null;
            try
            {
                var constraints = new WarehouseDeviceV1Constraints() { Service = service };
                var filters = new WarehouseDeviceV1Filters() { SerialNumber = new TrnStringArrayFilter() { Mode = TrnFilterMode.Equal, Value = new string[] { deviceSerialNumber }.ToList() } };
                var settings = new TrnSearchSettingsV1() { };
                var devices = UnitOfWork.Masterfiles.SearchWarehouseDevices(constraints, filters, settings, false);
                device = devices.FirstOrDefault();
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteWarning(ex, $"Unable to search device for Tamm mobile with Serial Number {deviceSerialNumber}");
            }

            return device;
        }
    }
}
