using System;
using System.Collections.Generic;
using System.Linq;
using TammMobile.Core.App;
using TammMobile.Core.Data;
using TammMobile.Core.Devices;
using TammMobile.Core.Devices.Models;
using TammMobile.Core.Helpers;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Mobile.Core.Views;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.TammMobile;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.TammMobile.Devices;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.TammMobile.WorkOrders;
using Terranova.Tamm.Abstractions.V1.Commands.Tariff;

namespace TammMobile.ViewModels.Devices.Electric.SMPR
{
    public partial class SMPRActivityBaseViewModel
    {
        protected virtual void Bind()
        {
            HasWorkOrder = UnitOfWork.Context.Stage.RequestSource.IsAnyWorkOrder();
            CanLogout = !UnitOfWork.Context.Application.IsAppToApp;

            BindWorkOrderDescription();

            BindWorkOrderExternalId();

            BindModels();

            BindModelAndSerialNumberAndAssignToContextDevice();

            BindDeviceSecurityKeys();

            BindActivityParameters();
        }

        private void BindWorkOrderDescription()
        {
            if (UnitOfWork.Context.Stage.RequestSource.IsAnyWorkOrder())
            {
                var wo = _incomingData.WorkOrder;
                WorkOrderDescription = WorkOrderHelper.GetWorkOrderDescription(wo, wo.ActivityCodes?.FirstOrDefault());
            }
            else
            {
                WorkOrderDescription = null;
            }
        }

        protected virtual void BindWorkOrderExternalId()
        {
            if (UnitOfWork.Context.Stage.RequestSource.IsAnyWorkOrder())
            {
                var workOrder = _incomingData.WorkOrder;
                WorkOrderExternalId = workOrder.ExternalId;
            }
            else
            {
                WorkOrderExternalId = null;
            }
        }

        private void BindModels()
        {
            List<TrnUIEnumValue<DeviceModelKind>> orderedModels;

            if (MustGroupDeviceModels())
            {
                orderedModels = new List<TrnUIEnumValue<DeviceModelKind>>()
                {
                    new TrnUIEnumValue<DeviceModelKind>(DeviceModelKind.EnelDirect, UnitOfWork.Resources),
                    new TrnUIEnumValue<DeviceModelKind>(DeviceModelKind.EnelSemiDirect, UnitOfWork.Resources),
                };
            }
            else
            {
                orderedModels = GetSupportedModels();
            }

            Models = orderedModels;
        }

        protected virtual List<TrnUIEnumValue<DeviceModelKind>> GetSupportedModels()
        {
            return new List<TrnUIEnumValue<DeviceModelKind>>()
            {
                    new TrnUIEnumValue<DeviceModelKind>(DeviceModelKind.EnelGism, UnitOfWork.Resources),
                    new TrnUIEnumValue<DeviceModelKind>(DeviceModelKind.EnelGemis, UnitOfWork.Resources),
                    new TrnUIEnumValue<DeviceModelKind>(DeviceModelKind.EnelGist, UnitOfWork.Resources),
                    new TrnUIEnumValue<DeviceModelKind>(DeviceModelKind.EnelGetis, UnitOfWork.Resources),
                    new TrnUIEnumValue<DeviceModelKind>(DeviceModelKind.EnelGiss, UnitOfWork.Resources),
                    new TrnUIEnumValue<DeviceModelKind>(DeviceModelKind.EnelGesis, UnitOfWork.Resources),
            };
        }

        protected string ExtractSerialNumberFromWorkOrderIfAny()
        {
            if (UnitOfWork.Context.Stage.RequestSource.IsAnyWorkOrder())
            {
                var woSerialNumber = _incomingData.IsInstallationActivity()
                                        ? _incomingData.SerialNumber
                                        : _incomingData.GetActivityParameters()?.Item1?.SerialNumber;
                return woSerialNumber;
            }

            return null;
        }

        private void BindModelAndSerialNumberAndAssignToContextDevice()
        {
            if (UnitOfWork.Context.Stage.RequestSource.IsAnyWorkOrder())
            {
                string woSerialNumber;

                var activityParameters = _incomingData.GetActivityParameters();

                woSerialNumber = ExtractSerialNumberFromWorkOrderIfAny();

                //TODO: Se nel workorder è specificato il protocolcode, calcolare il modello, selezionarlo 
                //e disabilitare la combo del modello e validare la matricola che sarà inserita che deve essere coerente col modello

                if (!woSerialNumber.IsNullOrWhiteSpace()
                    && (_incomingData.Origin == WorkForceActivityOrigin.AppToApp
                        || _incomingData.Origin == WorkForceActivityOrigin.Mdm))
                {
                    UnitOfWork.Context.Stage.Device.Acquire(EnelHelper.CreateDeviceFromSerialNumber(woSerialNumber, MustGroupDeviceModels(), UnitOfWork.Logger));
                    IsSelectedModelEditable = false;
                    IsSerialNumberEditable = false;
                }
                else
                {
                    var programmingParameters = activityParameters.Item2?.ProgrammingParameters;

                    DeviceModelKind modelKind;

                    if (programmingParameters is not null)
                    {
                        if (_incomingData.Origin == WorkForceActivityOrigin.AppToApp && _incomingData.PrimaryElementRatioTransformer is not null && _incomingData.SecondaryElementRatioTransformer is not null)
                        {
                            modelKind = DeviceModelKind.EnelSemiDirect;
                        }
                        else
                        {
                            modelKind = EnelHelper.GetDeviceModelKindByPowers(programmingParameters.AvailablePowerT1,
                                                                           programmingParameters.AvailablePowerT2,
                                                                           programmingParameters.AvailablePowerT3,
                                                                           programmingParameters.AvailablePowerT4,
                                                                           programmingParameters.AvailablePowerT5,
                                                                           programmingParameters.AvailablePowerT6,
                                                                           programmingParameters.MaximumProducedPower);
                        }
                    }
                    else
                        modelKind = DeviceModelKind.Undefined;

                    UnitOfWork.Context.Stage.Device.Acquire(EnelHelper.CreateDeviceFromModelKind(modelKind, UnitOfWork.Logger));
                }

                var device = UnitOfWork.Context.Stage.Device;
                BindDeviceModelAndSerialNumber(device.SerialNumber.Value, device.Model.Kind);

                if (UnitOfWork.Context.Stage.Device.Model.Kind == DeviceModelKind.Undefined || _incomingData.Origin == WorkForceActivityOrigin.App)
                {
                    IsSelectedModelEditable = true;
                    IsSerialNumberEditable = true;
                }
            }
            else
            {
                BindDeviceModelAndSerialNumber(UnitOfWork.Context.Stage.Device.SerialNumber.Value, UnitOfWork.Context.Stage.Device.Model.Kind);

                IsSelectedModelEditable = true;
                IsSerialNumberEditable = true;
            }

            EnableDownloadAndImportDeviceSecurityKeys(UnitOfWork.Context.Stage.Device.Model.Kind);
        }

        protected void BindDeviceModelAndSerialNumber(string serialNumber, DeviceModelKind? modelKind)
        {
            SerialNumber = serialNumber;
            SelectedModel = FindBoundModel(modelKind);
        }

        private void BindDeviceSecurityKeys()
        {
            TammMobileDeviceSecurityKeysV1 keys;

            if (UnitOfWork.Context.Stage.RequestSource.IsAnyWorkOrder())
            {
                var activityParameters = _incomingData.GetActivityParameters();
                keys = activityParameters.Item1?.SecurityKeys;
            }
            else
            {
                keys = null;
            }

            BindDeviceSecurityKeys(keys);
        }

        private void BindDeviceSecurityKeys(TammMobileDeviceSecurityKeysV1 keys)
        {
            DeviceSecurityKeys.Clear();

            var isValid = AreDeviceSecurityKeysValid(keys);

            if (isValid)
                DeviceSecurityKeys.Acquire(keys);

            HasDeviceSecurityKeys = isValid;
        }

        private bool AreDeviceSecurityKeysValid(TammMobileDeviceSecurityKeysV1 keys)
        {
            bool isDeviceSecurityKeysNeeded = IsDeviceSecurityKeysNeeded();

            bool isValid = !keys?.Token.IsNullOrWhiteSpace() ?? false;

            if (isDeviceSecurityKeysNeeded)
                isValid &= (!keys?.InstallerKey.IsNullOrWhiteSpace() ?? false)
                            || (!keys?.K1.IsNullOrWhiteSpace() ?? false)
                            || ((!keys?.K1.IsNullOrWhiteSpace() ?? false) && (!keys?.K2.IsNullOrWhiteSpace() ?? false));

            return isValid;
        }

        private void BindActivityParameters()
        {
            BindAndEnablePOD();

            BindAndEnableAlternativeSupplyPointCode();

            BindAndEnableKapiKasi();

            BindAndEnableAvailableAndContractualPowers();

            BindAndEnableReductionFactor();

            BindAndEnableDisconnectableSupply();

            BindAndEnableSupplyType();

            BindAndEnableSelectedLanguage();

            BindAndEnableTariffCode();

            BindAndEnableTraderProperties();

            BindAndEnableMainSecondGenerationProperties();

            BindAndEnableRemovalReadings();

            BindAndEnableTariffConfigurations();
        }

        protected virtual void BindAndEnablePOD()
        {
            var isNeeded = IsPODNeeded();

            if (UnitOfWork.Context.Stage.RequestSource.IsAnyWorkOrder())
            {
                var wo = _incomingData.WorkOrder;
                var activityParameters = _incomingData.GetActivityParameters();
                var woParameters = activityParameters.Item2?.ProgrammingParameters;

                POD = !woParameters?.SupplyPointCode.IsNullOrWhiteSpace() ?? false
                    ? woParameters.SupplyPointCode
                    : wo.SupplyPointCode;
            }
            else
            {
                POD = null;
            }

            IsPODSupported = isNeeded;
            IsPODEditable = isNeeded && !UnitOfWork.Context.Stage.RequestSource.IsAnyWorkOrder();
        }

        protected virtual void BindAndEnableAlternativeSupplyPointCode()
        {
            var isNeeded = IsAlternativeSupplyPointCodeNeeded();

            if (UnitOfWork.Context.Stage.RequestSource.IsAnyWorkOrder())
            {
                var activityParameters = _incomingData.GetActivityParameters();
                var woParameters = activityParameters.Item2?.ProgrammingParameters;

                AlternativeSupplyPointCode = woParameters?.AlternativeSupplyPointCode;
            }
            else
            {
                AlternativeSupplyPointCode = null;
            }

            IsAlternativeSupplyPointCodeSupported = isNeeded;
            IsAlternativeSupplyPointCodeEditable = isNeeded && !UnitOfWork.Context.Stage.RequestSource.IsAnyWorkOrder();
        }

        protected virtual void BindAndEnableKapiKasi()
        {
            var isNeeded = IsKapiKasiNeeded();

            IsKapiKasiSupported = isNeeded && (SelectedModel?.Value.IsKapiKasiSupported() ?? false);
            IsKapiKasiEditable = IsKapiKasiSupported;

            if (IsKapiKasiSupported)
            {
                var companySoftwareSettings = UnitOfWork.Context.Application.SoftwareOptions.GetByCompany(UnitOfWork.Context.User.CompanyId);

                if (UnitOfWork.Context.Stage.RequestSource.IsAnyWorkOrder())
                {
                    var activityParameters = _incomingData.GetActivityParameters();
                    var woParameters = activityParameters.Item2?.ProgrammingParameters;

                    var appToAppPrimaryElementRatioTransformer = _incomingData.PrimaryElementRatioTransformer;
                    var appToAppSecondaryElementRatioTransformer = _incomingData.SecondaryElementRatioTransformer;

                    if (appToAppPrimaryElementRatioTransformer is not null
                        && appToAppSecondaryElementRatioTransformer is not null)
                    {
                        KAPI = appToAppPrimaryElementRatioTransformer;
                        KASI = appToAppSecondaryElementRatioTransformer;

                        IsKapiKasiEditable = false;
                    }
                    else
                    {
                        if (woParameters?.PrimaryElementRatioTransformer is not null
                            && woParameters?.SecondaryElementRatioTransformer is not null)
                        {
                            KAPI = woParameters?.PrimaryElementRatioTransformer;
                            KASI = woParameters?.SecondaryElementRatioTransformer;
                        }
                        else
                        {
                            KAPI = EnelHelper.GetDefaultKAPI(SelectedModel?.Value, companySoftwareSettings);
                            KASI = EnelHelper.GetDefaultKASI(SelectedModel?.Value, companySoftwareSettings);
                        }
                    }
                }
                else
                {
                    KAPI = EnelHelper.GetDefaultKAPI(SelectedModel?.Value, companySoftwareSettings);
                    KASI = EnelHelper.GetDefaultKASI(SelectedModel?.Value, companySoftwareSettings);
                }
            }
            else
            {
                KAPI = null;
                KASI = null;
            }
        }

        protected virtual void BindAndEnableAvailableAndContractualPowers()
        {
            var isNeeded = IsAvailableAndContractualPowersNeeded();

            if (isNeeded && UnitOfWork.Context.Stage.RequestSource.IsAnyWorkOrder())
            {
                var activityParameters = _incomingData.GetActivityParameters();
                var woParameters = activityParameters.Item2?.ProgrammingParameters;

                AvailablePowerkWT1 = woParameters?.AvailablePowerT1.ConvertWattToKiloWatt();
                AvailablePowerkWT2 = woParameters?.AvailablePowerT2.ConvertWattToKiloWatt();
                AvailablePowerkWT3 = woParameters?.AvailablePowerT3.ConvertWattToKiloWatt();
                AvailablePowerkWT4 = woParameters?.AvailablePowerT4.ConvertWattToKiloWatt();
                AvailablePowerkWT5 = woParameters?.AvailablePowerT5.ConvertWattToKiloWatt();
                AvailablePowerkWT6 = woParameters?.AvailablePowerT6.ConvertWattToKiloWatt();

                ContractualPowerkWT1 = woParameters?.EngagedPowerT1.ConvertWattToKiloWatt();
                ContractualPowerkWT2 = woParameters?.EngagedPowerT2.ConvertWattToKiloWatt();
                ContractualPowerkWT3 = woParameters?.EngagedPowerT3.ConvertWattToKiloWatt();
                ContractualPowerkWT4 = woParameters?.EngagedPowerT4.ConvertWattToKiloWatt();
                ContractualPowerkWT5 = woParameters?.EngagedPowerT5.ConvertWattToKiloWatt();
                ContractualPowerkWT6 = woParameters?.EngagedPowerT6.ConvertWattToKiloWatt();
            }
            else
            {
                AvailablePowerkWT1 = null;
                AvailablePowerkWT2 = null;
                AvailablePowerkWT3 = null;
                AvailablePowerkWT4 = null;
                AvailablePowerkWT5 = null;
                AvailablePowerkWT6 = null;

                ContractualPowerkWT1 = null;
                ContractualPowerkWT2 = null;
                ContractualPowerkWT3 = null;
                ContractualPowerkWT4 = null;
                ContractualPowerkWT5 = null;
                ContractualPowerkWT6 = null;
            }

            bool parametersEditability = isNeeded && !UnitOfWork.Context.Stage.RequestSource.IsAnyWorkOrder();

            IsAvailablePowerkWT1Supported = isNeeded;
            IsAvailablePowerkWT1Editable = parametersEditability;

            IsAvailablePowerkWT2Supported = isNeeded;
            IsAvailablePowerkWT2Editable = parametersEditability;

            IsAvailablePowerkWT3Supported = isNeeded;
            IsAvailablePowerkWT3Editable = parametersEditability;

            IsAvailablePowerkWT4Supported = isNeeded;
            IsAvailablePowerkWT4Editable = parametersEditability;

            IsAvailablePowerkWT5Supported = isNeeded;
            IsAvailablePowerkWT5Editable = parametersEditability;

            IsAvailablePowerkWT6Supported = isNeeded;
            IsAvailablePowerkWT6Editable = parametersEditability;

            IsContractualPowerkWT1Supported = isNeeded;
            IsContractualPowerkWT1Editable = parametersEditability;

            IsContractualPowerkWT2Supported = isNeeded;
            IsContractualPowerkWT2Editable = parametersEditability;

            IsContractualPowerkWT3Supported = isNeeded;
            IsContractualPowerkWT3Editable = parametersEditability;

            IsContractualPowerkWT4Supported = isNeeded;
            IsContractualPowerkWT4Editable = parametersEditability;

            IsContractualPowerkWT5Supported = isNeeded;
            IsContractualPowerkWT5Editable = parametersEditability;

            IsContractualPowerkWT6Supported = isNeeded;
            IsContractualPowerkWT6Editable = parametersEditability;

        }

        protected uint? GetDefaultAllowancePower(TammMobileWorkOrderProgrammingParametersV1 woParameters = null)
        {
            List<uint?> availablesPowers = null;

            if (woParameters is not null)
            {
                availablesPowers = new List<uint?>
                {
                    woParameters?.AvailablePowerT1,
                    woParameters?.AvailablePowerT2,
                    woParameters?.AvailablePowerT3,
                    woParameters?.AvailablePowerT4,
                    woParameters?.AvailablePowerT5,
                    woParameters?.AvailablePowerT6
                };
            }

            var allowancePower = EnelHelper.GetDefaultAllowancePower(SelectedModel?.Value, availablesPowers);

            return allowancePower;
        }

        protected virtual void BindAndEnableReductionFactor()
        {
            var isNeeded = IsReductionFactorNeeded();

            if (isNeeded && UnitOfWork.Context.Stage.RequestSource.IsAnyWorkOrder())
            {
                var activityParameters = _incomingData.GetActivityParameters();
                var woParameters = activityParameters.Item2?.ProgrammingParameters;

                PowerReductionFactor = woParameters?.ReductionFactor;
            }
            else
            {
                PowerReductionFactor = null;
            }

            IsPowerReductionFactorSupported = isNeeded;
            IsPowerReductionFactorEditable = isNeeded && !UnitOfWork.Context.Stage.RequestSource.IsAnyWorkOrder();
        }

        protected virtual void BindAndEnableDisconnectableSupply()
        {
            var isNeeded = IsDisconnectableSupplyNeeded();

            TMDisconnectableSupply? disconnectableSupply;

            IsDisconnectableSupplySupported = isNeeded && (SelectedModel?.Value.IsDisconnectableSupplySupported() ?? false);

            if (!IsDisconnectableSupplySupported)
            {
                disconnectableSupply = null;
                IsDisconnectableSupplyEditable = false;
            }
            else
            {
                if (UnitOfWork.Context.Stage.RequestSource.IsAnyWorkOrder())
                {
                    var activityParameters = _incomingData.GetActivityParameters();
                    bool? workOrderDisconnectableSupply = activityParameters.Item2?.ProgrammingParameters?.DisconnectableSupply;

                    IsDisconnectableSupplyEditable = false;
                    disconnectableSupply = !workOrderDisconnectableSupply.HasValue || workOrderDisconnectableSupply.Value
                                        ? TMDisconnectableSupply.Allowed
                                        : TMDisconnectableSupply.NotAllowed;
                }
                else
                {
                    disconnectableSupply = null;
                    IsDisconnectableSupplyEditable = true;
                }
            }

            DisconnectableSupply = DisconnectableSupplyItems.FirstOrDefault(x => x.Value == disconnectableSupply);
        }

        protected virtual void BindAndEnableTariffCode()
        {
            var isNeeded = IsTariffCodeNeeded();

            if (isNeeded && UnitOfWork.Context.Stage.RequestSource.IsAnyWorkOrder())
            {
                var activityParameters = _incomingData.GetActivityParameters();
                var woParameters = activityParameters.Item2?.ProgrammingParameters;

                TariffCode = woParameters?.TariffCode;
            }
            else
            {
                TariffCode = null;
            }

            IsTariffCodeSupported = isNeeded;
            IsTariffCodeEditable = isNeeded && !UnitOfWork.Context.Stage.RequestSource.IsAnyWorkOrder();
        }

        protected virtual void BindAndEnableTariffConfigurations()
        {
            var isNeeded = IsTariffConfigurationsNeeded();

            if (isNeeded)
            {
                List<DayTariffConfigurationV1> tariffConfigurations;

                if (UnitOfWork.Context.Stage.RequestSource.IsAnyWorkOrder())
                {
                    var activityParameters = _incomingData?.GetActivityParameters();
                    var woParameters = activityParameters.Item2.ProgrammingParameters;
                    tariffConfigurations = woParameters?.TariffConfigurations;
                }
                else
                {
                    tariffConfigurations = new List<DayTariffConfigurationV1>();
                }

                IsTariffConfigurationEditable = !UnitOfWork.Context.Stage.RequestSource.IsAnyWorkOrder();

                WeekTariffConfiguration.Bind(tariffConfigurations, IsTariffConfigurationEditable);
            }
        }

        protected virtual void BindAndEnableSupplyType()
        {
            var isNeeded = IsSupplyTypeNeeded();

            if (isNeeded && UnitOfWork.Context.Stage.RequestSource.IsAnyWorkOrder())
            {
                var activityParameters = _incomingData.GetActivityParameters();
                var woParameters = activityParameters.Item2?.ProgrammingParameters;

                if (woParameters?.BidirectionalSupply is not null)
                {
                    var supplyType = woParameters.BidirectionalSupply.Value
                                        ? DeviceElectricSupplyKind.Bidirectional
                                        : DeviceElectricSupplyKind.Unidirectional;
                    SupplyType = SupplyTypes.First(x => x.Value == supplyType);
                }
                else
                    SupplyType = null;
            }
            else
            {
                SupplyType = null;
            }

            IsSupplyTypeSupported = isNeeded;
            IsSupplyTypeEditable = isNeeded && !UnitOfWork.Context.Stage.RequestSource.IsAnyWorkOrder();
        }

        protected virtual void BindAndEnableSelectedLanguage()
        {
            var isNeeded = IsLanguageNeeded();

            if (isNeeded && UnitOfWork.Context.Stage.RequestSource.IsAnyWorkOrder())
            {
                var activityParameters = _incomingData.GetActivityParameters();
                var woParameters = activityParameters.Item2?.ProgrammingParameters;

                if (woParameters?.DeviceDisplayLanguage is not null)
                {
                    var selectedLanguage = woParameters.DeviceDisplayLanguage;
                    SelectedLanguage = Languages.First(x => x.Value == selectedLanguage);
                }
                else
                    SelectedLanguage = null;
            }
            else
            {
                SelectedLanguage = null;
            }

            IsSelectedLanguageSupported = isNeeded;
            IsSelectedLanguageEditable = isNeeded && !UnitOfWork.Context.Stage.RequestSource.IsAnyWorkOrder();
        }

        protected void BindReadings(ITammMobileDeviceReadingsV1 readings)
        {
            ReadingsTimestamp = readings?.Timestamp.AsFormattedDateTimeString();

            ActiveEnergykWhT1 = readings?.ActiveEnergyT1.ConvertWattToStringKiloWatt();
            ReactiveEnergykvarhT1 = readings?.ReactiveEnergyT1.ConvertWattToStringKiloWatt();
            PeakPowerkWT1 = readings?.ActivePeakPowerT1.ConvertWattToStringKiloWatt();
            ActivePeakPowerT1Timestamp = readings?.ActivePeakPowerT1Timestamp.AsFormattedDateTimeString();

            ActiveEnergykWhT2 = readings?.ActiveEnergyT2.ConvertWattToStringKiloWatt();
            ReactiveEnergykvarhT2 = readings?.ReactiveEnergyT2.ConvertWattToStringKiloWatt();
            PeakPowerkWT2 = readings?.ActivePeakPowerT2.ConvertWattToStringKiloWatt();
            ActivePeakPowerT2Timestamp = readings?.ActivePeakPowerT2Timestamp.AsFormattedDateTimeString();

            ActiveEnergykWhT3 = readings?.ActiveEnergyT3.ConvertWattToStringKiloWatt();
            ReactiveEnergykvarhT3 = readings?.ReactiveEnergyT3.ConvertWattToStringKiloWatt();
            PeakPowerkWT3 = readings?.ActivePeakPowerT3.ConvertWattToStringKiloWatt();
            ActivePeakPowerT3Timestamp = readings?.ActivePeakPowerT3Timestamp.AsFormattedDateTimeString();

            ActiveEnergykWhT4 = readings?.ActiveEnergyT4.ConvertWattToStringKiloWatt();
            ReactiveEnergykvarhT4 = readings?.ReactiveEnergyT4.ConvertWattToStringKiloWatt();
            PeakPowerkWT4 = readings?.ActivePeakPowerT4.ConvertWattToStringKiloWatt();
            ActivePeakPowerT4Timestamp = readings?.ActivePeakPowerT4Timestamp.AsFormattedDateTimeString();

            ActiveEnergykWhT5 = readings?.ActiveEnergyT5.ConvertWattToStringKiloWatt();
            ReactiveEnergykvarhT5 = readings?.ReactiveEnergyT5.ConvertWattToStringKiloWatt();
            PeakPowerkWT5 = readings?.ActivePeakPowerT5.ConvertWattToStringKiloWatt();
            ActivePeakPowerT5Timestamp = readings?.ActivePeakPowerT5Timestamp.AsFormattedDateTimeString();

            ActiveEnergykWhT6 = readings?.ActiveEnergyT6.ConvertWattToStringKiloWatt();
            ReactiveEnergykvarhT6 = readings?.ReactiveEnergyT6.ConvertWattToStringKiloWatt();
            PeakPowerkWT6 = readings?.ActivePeakPowerT6.ConvertWattToStringKiloWatt();
            ActivePeakPowerT6Timestamp = readings?.ActivePeakPowerT6Timestamp.AsFormattedDateTimeString();

            ActiveEnergyInOutputT1 = readings?.ActiveEnergyOutputT1.ConvertWattToStringKiloWatt();
            ReactiveEnergyInOutputT1 = readings?.ReactiveEnergyOutputT1.ConvertWattToStringKiloWatt();
            PeakPowerInOutputT1 = readings?.ActivePeakPowerOutputT1.ConvertWattToStringKiloWatt();
            ActivePeakPowerInOutputT1Timestamp = readings?.ActivePeakPowerOutputT1Timestamp.AsFormattedDateTimeString();

            ActiveEnergyInOutputT2 = readings?.ActiveEnergyOutputT2.ConvertWattToStringKiloWatt();
            ReactiveEnergyInOutputT2 = readings?.ReactiveEnergyOutputT2.ConvertWattToStringKiloWatt();
            PeakPowerInOutputT2 = readings?.ActivePeakPowerOutputT2.ConvertWattToStringKiloWatt();
            ActivePeakPowerInOutputT2Timestamp = readings?.ActivePeakPowerOutputT2Timestamp.AsFormattedDateTimeString();

            ActiveEnergyInOutputT3 = readings?.ActiveEnergyOutputT3.ConvertWattToStringKiloWatt();
            ReactiveEnergyInOutputT3 = readings?.ReactiveEnergyOutputT3.ConvertWattToStringKiloWatt();
            PeakPowerInOutputT3 = readings?.ActivePeakPowerOutputT3.ConvertWattToStringKiloWatt();
            ActivePeakPowerInOutputT3Timestamp = readings?.ActivePeakPowerOutputT3Timestamp.AsFormattedDateTimeString();

            ActiveEnergyInOutputT4 = readings?.ActiveEnergyOutputT4.ConvertWattToStringKiloWatt();
            ReactiveEnergyInOutputT4 = readings?.ReactiveEnergyOutputT4.ConvertWattToStringKiloWatt();
            PeakPowerInOutputT4 = readings?.ActivePeakPowerOutputT4.ConvertWattToStringKiloWatt();
            ActivePeakPowerInOutputT4Timestamp = readings?.ActivePeakPowerOutputT4Timestamp.AsFormattedDateTimeString();

            ActiveEnergyInOutputT5 = readings?.ActiveEnergyOutputT5.ConvertWattToStringKiloWatt();
            ReactiveEnergyInOutputT5 = readings?.ReactiveEnergyOutputT5.ConvertWattToStringKiloWatt();
            PeakPowerInOutputT5 = readings?.ActivePeakPowerOutputT5.ConvertWattToStringKiloWatt();
            ActivePeakPowerInOutputT5Timestamp = readings?.ActivePeakPowerOutputT5Timestamp.AsFormattedDateTimeString();

            ActiveEnergyInOutputT6 = readings?.ActiveEnergyOutputT6.ConvertWattToStringKiloWatt();
            ReactiveEnergyInOutputT6 = readings?.ReactiveEnergyOutputT6.ConvertWattToStringKiloWatt();
            PeakPowerInOutputT6 = readings?.ActivePeakPowerOutputT6.ConvertWattToStringKiloWatt();
            ActivePeakPowerInOutputT6Timestamp = readings?.ActivePeakPowerOutputT6Timestamp.AsFormattedDateTimeString();
        }

        protected void BindStatusWords()
        {
            StatusWord = UnitOfWork.Context.Stage.Device.StatusWord;
            ExtendedStatusWord = UnitOfWork.Context.Stage.Device.ExtendedStatusWord;
            ExtendedStatusWord2 = UnitOfWork.Context.Stage.Device.ExtendedStatusWord2;
            ExtendedStatusWord3 = UnitOfWork.Context.Stage.Device.ExtendedStatusWord3;
        }

        protected virtual void BindAndEnableTraderProperties()
        {
            var isNeeded = IsTraderPropertiesNeeded();

            Action resetMessages = () =>
            {
                Message1 = null;
                Message2 = null;
                Message3 = null;
                Message4 = null;
                Message5 = null;
            };

            if (isNeeded && UnitOfWork.Context.Stage.RequestSource.IsAnyWorkOrder())
            {
                var activityParameters = _incomingData.GetActivityParameters();
                var woParameters = activityParameters.Item2?.ProgrammingParameters;

                if (woParameters?.DeviceDisplayCustomMessages is not null)
                {
                    Message1 = woParameters.DeviceDisplayCustomMessages.FirstOrDefault();

                    Message2 = woParameters.DeviceDisplayCustomMessages.Skip(1).FirstOrDefault();

                    Message3 = woParameters.DeviceDisplayCustomMessages.Skip(2).FirstOrDefault();

                    Message4 = woParameters.DeviceDisplayCustomMessages.Skip(3).FirstOrDefault();

                    Message5 = woParameters.DeviceDisplayCustomMessages.Skip(4).FirstOrDefault();
                }
                else
                    resetMessages();

                TraderDescription = woParameters?.DeviceDisplayTraderDescription;

                TraderPhone = woParameters?.DeviceDisplayTraderPhoneNumber;

                CustomerCode = woParameters?.DeviceDisplayCustomerCode;

                SupplyContractStartDate = woParameters?.DeviceDisplaySupplyContractStartDate;

                bool atLeastOnDisplayTraderPropertyIsPresent = !Message1.IsNullOrWhiteSpace() ||
                    !Message2.IsNullOrWhiteSpace() ||
                    !Message3.IsNullOrWhiteSpace() ||
                    !Message4.IsNullOrWhiteSpace() ||
                    !Message5.IsNullOrWhiteSpace() ||
                    !TraderDescription.IsNullOrWhiteSpace() ||
                    !TraderPhone.IsNullOrWhiteSpace() ||
                    !CustomerCode.IsNullOrWhiteSpace() ||
                    SupplyContractStartDate.HasValue;

                if (atLeastOnDisplayTraderPropertyIsPresent)
                {
                    var companySoftwareSettings = UnitOfWork.Context.Application.SoftwareOptions.GetByCompany(UnitOfWork.Context.User.CompanyId);

                    if (Message1.IsNullOrWhiteSpace())
                        Message1 = EnelHelper.GetDefaultMessage1IfAtLeastOneTraderPropertyIsPresent(companySoftwareSettings);

                    if (Message2.IsNullOrWhiteSpace())
                        Message2 = EnelHelper.GetDefaultMessage2IfAtLeastOneTraderPropertyIsPresent(companySoftwareSettings);

                    if (Message3.IsNullOrWhiteSpace())
                        Message3 = EnelHelper.GetDefaultMessage3IfAtLeastOneTraderPropertyIsPresent(companySoftwareSettings);

                    if (Message4.IsNullOrWhiteSpace())
                        Message4 = EnelHelper.GetDefaultMessage4IfAtLeastOneTraderPropertyIsPresent(companySoftwareSettings);

                    if (Message5.IsNullOrWhiteSpace())
                        Message5 = EnelHelper.GetDefaultMessage5IfAtLeastOneTraderPropertyIsPresent(companySoftwareSettings);

                    if (TraderDescription.IsNullOrWhiteSpace())
                        TraderDescription = EnelHelper.GetDefaultTraderDescriptionIfAtLeastOneTraderPropertyIsPresent(companySoftwareSettings);

                    if (TraderPhone.IsNullOrWhiteSpace())
                        TraderPhone = EnelHelper.GetDefaultTraderPhoneIfAtLeastOneTraderPropertyIsPresent(companySoftwareSettings);

                    if (CustomerCode.IsNullOrWhiteSpace())
                        CustomerCode = EnelHelper.GetDefaultCustomerCodeIfAtLeastOneTraderPropertyIsPresent(companySoftwareSettings);

                    if (!SupplyContractStartDate.HasValue)
                        SupplyContractStartDate = EnelHelper.GetDefaultSupplyContractStartDateIfAtLeastOneTraderPropertyIsPresent(companySoftwareSettings);
                }
            }
            else
            {
                resetMessages();

                TraderDescription = null;

                TraderPhone = null;

                CustomerCode = null;

                SupplyContractStartDate = null;
            }

            bool parametersEditability = isNeeded && !UnitOfWork.Context.Stage.RequestSource.IsAnyWorkOrder();

            IsMessage1Supported = isNeeded;
            IsMessage1Editable = parametersEditability;

            IsMessage2Supported = isNeeded;
            IsMessage2Editable = parametersEditability;

            IsMessage3Supported = isNeeded;
            IsMessage3Editable = parametersEditability;

            IsMessage4Supported = isNeeded;
            IsMessage4Editable = parametersEditability;

            IsMessage5Supported = isNeeded;
            IsMessage5Editable = parametersEditability;

            IsTraderDescriptionSupported = isNeeded;
            IsTraderDescriptionEditable = parametersEditability;

            IsTraderPhoneSupported = isNeeded;
            IsTraderPhoneEditable = parametersEditability;

            IsCustomerCodeSupported = isNeeded;
            IsCustomerCodeEditable = parametersEditability;

            IsSupplyContractStartDateSupported = isNeeded;
            IsSupplyContractStartDateEditable = parametersEditability;
        }

        protected virtual void BindAndEnableMainSecondGenerationProperties()
        {
            var isNeeded = IsMainSecondGenerationPropertiesNeeded();

            if (isNeeded && UnitOfWork.Context.Stage.RequestSource.IsAnyWorkOrder())
            {
                var companySoftwareSettings = UnitOfWork.Context.Application.SoftwareOptions.GetByCompany(UnitOfWork.Context.User.CompanyId);
                var activityParameters = _incomingData.GetActivityParameters();
                var woParameters = activityParameters.Item2?.ProgrammingParameters;

                SupplyStatus = woParameters?.SupplyStatus is not null ? SupplyStatuses.Find(x => x.Value == woParameters.SupplyStatus) : null;

                SupplyStartDate = woParameters?.SupplyStartDate;

                SupplyEndDate = woParameters?.SupplyEndDate;

                BillingStartDate = woParameters?.BillingStartDate;

                BillingPeriodicity = woParameters?.BillingPeriodicity;

                var networkConnectionKind = woParameters?.NetworkConnectionKind is not null ? woParameters?.NetworkConnectionKind.Value : EnelHelper.GetDefaultNetworkConnectionKind(companySoftwareSettings);
                NetworkConnectionKind = NetworkConnectionKinds.Find(x => x.Value == networkConnectionKind);

                Tsen = woParameters?.Tsen;

                PegiCode = woParameters?.PegiCode;

                DisplayCode = woParameters?.DeviceDisplayCode;

                SampleFrequency = woParameters?.LoadProfileSamplingFrequency;

                CalendarCode = woParameters?.CalendarCode;
            }
            else
            {
                SupplyStatus = null;

                SupplyStartDate = null;

                SupplyEndDate = null;

                BillingStartDate = null;

                BillingPeriodicity = null;

                NetworkConnectionKind = null;

                Tsen = null;

                PegiCode = null;

                DisplayCode = null;

                SampleFrequency = null;

                CalendarCode = null;
            }

            bool parametersEditability = isNeeded && !UnitOfWork.Context.Stage.RequestSource.IsAnyWorkOrder();

            IsSupplyStatusSupported = isNeeded;
            IsSupplyStatusEditable = parametersEditability;

            IsSupplyStartDateSupported = isNeeded;
            IsSupplyStartDateEditable = parametersEditability;

            IsSupplyEndDateSupported = isNeeded;
            IsSupplyEndDateEditable = parametersEditability;

            IsBillingStartDateSupported = isNeeded;
            IsBillingStartDateEditable = parametersEditability;

            IsBillingPeriodicitySupported = isNeeded;
            IsBillingPeriodicityEditable = parametersEditability;

            IsNetworkConnectionKindSupported = isNeeded && IsNetworkConnectionKindNeeded();
            IsNetworkConnectionKindEditable = /*parametersEditability*/SMPRTemporarySettings.IsNetworkConnectionKindEditable && IsNetworkConnectionKindNeeded();

            IsTsenSupported = isNeeded;
            IsTsenEditable = parametersEditability;

            IsPegiCodeSupported = isNeeded;
            IsPegiCodeEditable = parametersEditability;

            IsDisplayCodeSupported = isNeeded;
            IsDisplayCodeEditable = parametersEditability;

            IsSampleFrequencySupported = isNeeded;
            IsSampleFrequencyEditable = parametersEditability;

            IsCalendarCodeSupported = isNeeded;
            IsCalendarCodeEditable = parametersEditability;
        }

        protected virtual void OnAvailablePowerChanged()
        {
            //Nothing to do yet
        }

        protected virtual void BindAndEnableRemovalReadings()
        {
            var isNeeded = IsRemovalReadingsNeeded();

            if (isNeeded && UnitOfWork.Context.Stage.RequestSource.IsAnyWorkOrder())
            {
                var currentReadings = _incomingData.RemovedDeviceInfo?.CurrentReadings ?? new TammMobileDeviceCurrentReadingsV1();
                var previousReadings = _incomingData.RemovedDeviceInfo?.LastBillingReadings ?? new TammMobileDeviceBillingReadingsV1();

                CurrentReadingTimestamp = currentReadings.Timestamp;

                CurrentActiveEnergyInputT1 = currentReadings.ActiveEnergyT1.ConvertWattToUintKiloWatt();

                CurrentActiveEnergyInputT2 = currentReadings.ActiveEnergyT2.ConvertWattToUintKiloWatt();

                CurrentActiveEnergyInputT3 = currentReadings.ActiveEnergyT3.ConvertWattToUintKiloWatt();

                CurrentActiveEnergyInputT4 = currentReadings.ActiveEnergyT4.ConvertWattToUintKiloWatt();

                CurrentActiveEnergyInputT5 = currentReadings.ActiveEnergyT5.ConvertWattToUintKiloWatt();

                CurrentActiveEnergyInputT6 = currentReadings.ActiveEnergyT6.ConvertWattToUintKiloWatt();

                PreviousReadingTimestamp = previousReadings.Timestamp;

                PreviousActiveEnergyInputT1 = previousReadings.ActiveEnergyT1.ConvertWattToUintKiloWatt();

                PreviousActiveEnergyInputT2 = previousReadings.ActiveEnergyT2.ConvertWattToUintKiloWatt();

                PreviousActiveEnergyInputT3 = previousReadings.ActiveEnergyT3.ConvertWattToUintKiloWatt();

                PreviousActiveEnergyInputT4 = previousReadings.ActiveEnergyT4.ConvertWattToUintKiloWatt();

                PreviousActiveEnergyInputT5 = previousReadings.ActiveEnergyT5.ConvertWattToUintKiloWatt();

                PreviousActiveEnergyInputT6 = previousReadings.ActiveEnergyT6.ConvertWattToUintKiloWatt();
            }
            else
            {
                CurrentReadingTimestamp = null;

                CurrentActiveEnergyInputT1 = null;

                CurrentActiveEnergyInputT2 = null;

                CurrentActiveEnergyInputT3 = null;

                CurrentActiveEnergyInputT4 = null;

                CurrentActiveEnergyInputT5 = null;

                CurrentActiveEnergyInputT6 = null;

                PreviousReadingTimestamp = null;

                PreviousActiveEnergyInputT1 = null;

                PreviousActiveEnergyInputT2 = null;

                PreviousActiveEnergyInputT3 = null;

                PreviousActiveEnergyInputT4 = null;

                PreviousActiveEnergyInputT5 = null;

                PreviousActiveEnergyInputT6 = null;
            }

            bool parametersEditability = isNeeded && !UnitOfWork.Context.Stage.RequestSource.IsAnyWorkOrder();

            IsCurrentReadingTimestampSupported = isNeeded;
            IsCurrentReadingTimestampEditable = parametersEditability;

            IsCurrentActiveEnergyInputT1Supported = isNeeded;
            IsCurrentActiveEnergyInputT1Editable = parametersEditability;

            IsCurrentActiveEnergyInputT2Supported = isNeeded;
            IsCurrentActiveEnergyInputT2Editable = parametersEditability;

            IsCurrentActiveEnergyInputT3Supported = isNeeded;
            IsCurrentActiveEnergyInputT3Editable = parametersEditability;

            IsCurrentActiveEnergyInputT4Supported = isNeeded;
            IsCurrentActiveEnergyInputT4Editable = parametersEditability;

            IsCurrentActiveEnergyInputT5Supported = isNeeded;
            IsCurrentActiveEnergyInputT5Editable = parametersEditability;

            IsCurrentActiveEnergyInputT6Supported = isNeeded;
            IsCurrentActiveEnergyInputT6Editable = parametersEditability;

            IsPreviousReadingTimestampSupported = isNeeded;
            IsPreviousReadingTimestampEditable = parametersEditability;

            IsPreviousActiveEnergyInputT1Supported = isNeeded;
            IsPreviousActiveEnergyInputT1Editable = parametersEditability;

            IsPreviousActiveEnergyInputT2Supported = isNeeded;
            IsPreviousActiveEnergyInputT2Editable = parametersEditability;

            IsPreviousActiveEnergyInputT3Supported = isNeeded;
            IsPreviousActiveEnergyInputT3Editable = parametersEditability;

            IsPreviousActiveEnergyInputT4Supported = isNeeded;
            IsPreviousActiveEnergyInputT4Editable = parametersEditability;

            IsPreviousActiveEnergyInputT5Supported = isNeeded;
            IsPreviousActiveEnergyInputT5Editable = parametersEditability;

            IsPreviousActiveEnergyInputT6Supported = isNeeded;
            IsPreviousActiveEnergyInputT6Editable = parametersEditability;
        }
    }
}