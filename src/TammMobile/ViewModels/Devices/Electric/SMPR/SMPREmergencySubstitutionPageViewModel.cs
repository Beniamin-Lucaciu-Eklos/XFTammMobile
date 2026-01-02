using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using TammMobile.Comm.Enel.SMPR;
using TammMobile.Core.Data;
using TammMobile.Core.Devices;
using TammMobile.Core.Devices.Models;
using TammMobile.Core.Services.Devices;
using TammMobile.Core.UnitsOfWork;
using TammMobile.Resources;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.CrossPlatform.Mobile.Core.Navigation;
using Terranova.CrossPlatform.Mobile.Core.Views;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Devices;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.TammMobile;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkOrders;
using Terranova.Tamm.Abstractions.V1.Commands.Tariff;

namespace TammMobile.ViewModels.Devices.Electric.SMPR
{
    public class SMPREmergencySubstitutionPageViewModel : SMPRActivityBaseViewModel
    {
        public SMPREmergencySubstitutionPageViewModel(ITrnNavigationService navigationService,
                                                        ITMUnitOfWorkFactory<IDeviceUnitOfWork> uowFactory,
                                                        Lazy<ISMPRLauncherService> svcSMPRLauncher)
            : base(navigationService, uowFactory, svcSMPRLauncher)
        {
        }

        protected override void Bind()
        {
            using (MaskChanges())
            {
                base.Bind();

                if (UnitOfWork.Context.Stage.RequestSource.IsAnyWorkOrder() && _incomingData.WorkOrder.Code == MdmWorkOrderCode.EmergencyInstallation)
                    Title = "Devices_Enel_SMPR_EmergencyInstallationPageTitle".GetClientResource();
                else
                    Title = "Devices_Enel_SMPR_EmergencySubstitutionPageTitle".GetClientResource();
            }
        }

        protected override List<TrnUIEnumValue<DeviceModelKind>> GetSupportedModels()
        {
            if (UnitOfWork.Context.Stage.RequestSource.IsAnyWorkOrder()
                && _incomingData.Origin == WorkForceActivityOrigin.AppToApp)
            {
                string woSerialNumber = ExtractSerialNumberFromWorkOrderIfAny();

                if (woSerialNumber.IsNullOrWhiteSpace())
                {
                    return new List<TrnUIEnumValue<DeviceModelKind>>()
                    {
                        new TrnUIEnumValue<DeviceModelKind>(DeviceModelKind.EnelGemis, UnitOfWork.Resources),
                        new TrnUIEnumValue<DeviceModelKind>(DeviceModelKind.EnelGetis, UnitOfWork.Resources),
                        new TrnUIEnumValue<DeviceModelKind>(DeviceModelKind.EnelGesis, UnitOfWork.Resources),
                    };
                }
            }

            return base.GetSupportedModels();
        }

        protected override void BindAndEnablePOD()
        {
            if (UnitOfWork.Context.Stage.RequestSource.IsAnyWorkOrder())
            {
                POD = !_incomingData.SupplyPointCode.IsNullOrWhiteSpace() ? _incomingData.SupplyPointCode : _incomingData.WorkOrder.SupplyPointCode;
                IsPODSupported = true;
                IsPODEditable = _incomingData.Origin == Core.Data.WorkForceActivityOrigin.App;
            }
            else
                base.BindAndEnablePOD();
        }

        protected override void BindAndEnableAlternativeSupplyPointCode()
        {
            if (UnitOfWork.Context.Stage.RequestSource.IsAnyWorkOrder())
            {
                var companySoftwareSettings = UnitOfWork.Context.Application.SoftwareOptions.GetByCompany(UnitOfWork.Context.User.CompanyId);

                AlternativeSupplyPointCode = EnelHelper.GetDefaultAlternativeSupplyPointCode(companySoftwareSettings);

                IsAlternativeSupplyPointCodeSupported = true;
                IsAlternativeSupplyPointCodeEditable = false;
            }
            else
                base.BindAndEnableAlternativeSupplyPointCode();
        }

        protected override void BindAndEnableAvailableAndContractualPowers()
        {
            var companySoftwareSettings = UnitOfWork.Context.Application.SoftwareOptions.GetByCompany(UnitOfWork.Context.User.CompanyId);

            if (UnitOfWork.Context.Stage.RequestSource.IsAnyWorkOrder())
            {
                double? defaultAvailablePower = EnelHelper.GetDefaultAvailablePower(SelectedModel?.Value, companySoftwareSettings).ConvertWattToKiloWatt();

                AvailablePowerkWT1 = _incomingData.AvailablePowerT1.HasValue ? _incomingData.AvailablePowerT1.ConvertWattToKiloWatt() : defaultAvailablePower;
                AvailablePowerkWT2 = _incomingData.AvailablePowerT2.HasValue ? _incomingData.AvailablePowerT2.ConvertWattToKiloWatt() : defaultAvailablePower;
                AvailablePowerkWT3 = _incomingData.AvailablePowerT3.HasValue ? _incomingData.AvailablePowerT3.ConvertWattToKiloWatt() : defaultAvailablePower;
                AvailablePowerkWT4 = _incomingData.AvailablePowerT4.HasValue ? _incomingData.AvailablePowerT4.ConvertWattToKiloWatt() : defaultAvailablePower;
                AvailablePowerkWT5 = _incomingData.AvailablePowerT5.HasValue ? _incomingData.AvailablePowerT5.ConvertWattToKiloWatt() : defaultAvailablePower;
                AvailablePowerkWT6 = _incomingData.AvailablePowerT6.HasValue ? _incomingData.AvailablePowerT6.ConvertWattToKiloWatt() : defaultAvailablePower;

                double? defaultContractualPower = EnelHelper.GetDefaultContractualPower(SelectedModel?.Value, companySoftwareSettings).ConvertWattToKiloWatt();

                ContractualPowerkWT1 = _incomingData.EngagedPowerT1.HasValue ? _incomingData.EngagedPowerT1.ConvertWattToKiloWatt() : defaultContractualPower;
                ContractualPowerkWT2 = _incomingData.EngagedPowerT2.HasValue ? _incomingData.EngagedPowerT2.ConvertWattToKiloWatt() : defaultContractualPower;
                ContractualPowerkWT3 = _incomingData.EngagedPowerT3.HasValue ? _incomingData.EngagedPowerT3.ConvertWattToKiloWatt() : defaultContractualPower;
                ContractualPowerkWT4 = _incomingData.EngagedPowerT4.HasValue ? _incomingData.EngagedPowerT4.ConvertWattToKiloWatt() : defaultContractualPower;
                ContractualPowerkWT5 = _incomingData.EngagedPowerT5.HasValue ? _incomingData.EngagedPowerT5.ConvertWattToKiloWatt() : defaultContractualPower;
                ContractualPowerkWT6 = _incomingData.EngagedPowerT6.HasValue ? _incomingData.EngagedPowerT6.ConvertWattToKiloWatt() : defaultContractualPower;

                IsAvailablePowerkWT1Supported = true; IsAvailablePowerkWT1Editable = false;
                IsAvailablePowerkWT2Supported = true; IsAvailablePowerkWT2Editable = false;
                IsAvailablePowerkWT3Supported = true; IsAvailablePowerkWT3Editable = false;
                IsAvailablePowerkWT4Supported = true; IsAvailablePowerkWT4Editable = false;
                IsAvailablePowerkWT5Supported = true; IsAvailablePowerkWT5Editable = false;
                IsAvailablePowerkWT6Supported = true; IsAvailablePowerkWT6Editable = false;

                IsContractualPowerkWT1Supported = true; IsContractualPowerkWT1Editable = false;
                IsContractualPowerkWT2Supported = true; IsContractualPowerkWT2Editable = false;
                IsContractualPowerkWT3Supported = true; IsContractualPowerkWT3Editable = false;
                IsContractualPowerkWT4Supported = true; IsContractualPowerkWT4Editable = false;
                IsContractualPowerkWT5Supported = true; IsContractualPowerkWT5Editable = false;
                IsContractualPowerkWT6Supported = true; IsContractualPowerkWT6Editable = false;
            }
            else
                base.BindAndEnableAvailableAndContractualPowers();
        }

        protected override void BindAndEnableReductionFactor()
        {
            if (UnitOfWork.Context.Stage.RequestSource.IsAnyWorkOrder())
            {
                var companySoftwareSettings = UnitOfWork.Context.Application.SoftwareOptions.GetByCompany(UnitOfWork.Context.User.CompanyId);

                PowerReductionFactor = EnelHelper.GetDefaultReductionFactor(companySoftwareSettings);

                IsPowerReductionFactorSupported = true; IsPowerReductionFactorEditable = false;
            }
            else
                base.BindAndEnableReductionFactor();
        }

        protected override void BindAndEnableDisconnectableSupply()
        {
            Func<bool> getDefault = () =>
            {
                var companySoftwareSettings = UnitOfWork.Context.Application.SoftwareOptions.GetByCompany(UnitOfWork.Context.User.CompanyId);
                return companySoftwareSettings.FirstOrDefault(x => x.Key == MdmSwSettingConstants.ParamCodeForWorkOrderDisconnectableSupply)?.Value.TryParseAsBoolean() ?? false;
            };

            IsDisconnectableSupplySupported = SelectedModel?.Value.IsDisconnectableSupplySupported() ?? getDefault();

            if (UnitOfWork.Context.Stage.RequestSource.IsAnyWorkOrder() && IsDisconnectableSupplySupported)
            {
                TMDisconnectableSupply defaultDisconnectableSupply = TMDisconnectableSupply.NotAllowed;
                IsDisconnectableSupplyEditable = false;

                DisconnectableSupply = DisconnectableSupplyItems.First(x => x.Value == defaultDisconnectableSupply);
            }
            else
                base.BindAndEnableDisconnectableSupply();

        }

        protected override void BindAndEnableTariffCode()
        {
            if (UnitOfWork.Context.Stage.RequestSource.IsAnyWorkOrder())
            {
                var companySoftwareSettings = UnitOfWork.Context.Application.SoftwareOptions.GetByCompany(UnitOfWork.Context.User.CompanyId);

                TariffCode = EnelHelper.GetDefaultTariffCode(SupplyType?.Value, companySoftwareSettings);
                IsTariffCodeEditable = false;
                IsTariffCodeSupported = true;
            }
            else
                base.BindAndEnableTariffCode();
        }

        protected override void BindAndEnableSupplyType()
        {
            if (UnitOfWork.Context.Stage.RequestSource.IsAnyWorkOrder())
            {
                var companySoftwareSettings = UnitOfWork.Context.Application.SoftwareOptions.GetByCompany(UnitOfWork.Context.User.CompanyId);

                var defaultSupplyType = EnelHelper.GetDefaultSupplyKind(companySoftwareSettings);

                SupplyType = SupplyTypes.First(x => x.Value == defaultSupplyType);

                IsSupplyTypeSupported = true;
                IsSupplyTypeEditable = false;
            }
            else
                base.BindAndEnableSupplyType();
        }

        protected override void BindAndEnableTraderProperties()
        {
            if (UnitOfWork.Context.Stage.RequestSource.IsAnyWorkOrder())
            {
                Message1 = EnelHelper.DefaultMessage1;

                Message2 = EnelHelper.DefaultMessage2;

                Message3 = EnelHelper.DefaultMessage3;

                Message4 = EnelHelper.DefaultMessage4;

                Message5 = EnelHelper.DefaultMessage5;

                TraderDescription = EnelHelper.DefaultTraderDescription;

                TraderPhone = EnelHelper.DefaultTraderPhone;

                CustomerCode = EnelHelper.DefaultCustomerCode;

                //SupplyContractStartDate = EnelHelper.DefaultSupplyContractStartDate;

                IsMessage1Supported = true;
                IsMessage1Editable = false;

                IsMessage2Supported = true;
                IsMessage2Editable = false;

                IsMessage3Supported = true;
                IsMessage3Editable = false;

                IsMessage4Supported = true;
                IsMessage4Editable = false;

                IsMessage5Supported = true;
                IsMessage5Editable = false;

                IsTraderDescriptionSupported = true;
                IsTraderDescriptionEditable = false;

                IsTraderPhoneSupported = true;
                IsTraderPhoneEditable = false;

                IsCustomerCodeSupported = true;
                IsCustomerCodeEditable = false;

                IsSupplyContractStartDateSupported = true;
                IsSupplyContractStartDateEditable = false;
            }
            else
                base.BindAndEnableTraderProperties();
        }

        protected override void BindAndEnableMainSecondGenerationProperties()
        {
            if (UnitOfWork.Context.Stage.RequestSource.IsAnyWorkOrder())
            {
                var companySoftwareSettings = UnitOfWork.Context.Application.SoftwareOptions.GetByCompany(UnitOfWork.Context.User.CompanyId);

                var reductionFactor = EnelHelper.GetDefaultReductionFactor(companySoftwareSettings);
                var supplyStatus = EnelHelper.ComputeSupplyStatusByReductionFactor(reductionFactor);

                SupplyStatus = SupplyStatuses.Find(x => x.Value == supplyStatus);

                SupplyStartDate = EnelHelper.GetDefaultSupplyStart(companySoftwareSettings);

                SupplyEndDate = EnelHelper.GetDefaultSupplyEnd(companySoftwareSettings);

                var today = DateTime.Today;
                BillingStartDate = new DateTime(today.Year, today.Month, 1);

                BillingPeriodicity = EnelHelper.GetDefaultBillingPeriodicity(companySoftwareSettings);

                var networkConnectionKind = EnelHelper.GetDefaultNetworkConnectionKind(companySoftwareSettings);
                NetworkConnectionKind = NetworkConnectionKinds.Find(x => x.Value == networkConnectionKind);

                Tsen = Tsens.Find(x => x.Value == EnelHelper.GetDefaultTsen(companySoftwareSettings));

                PegiCode = EnelHelper.GetDefaultPegiCode(companySoftwareSettings);

                DisplayCode = EnelHelper.GetDefaultDisplayCode(companySoftwareSettings);

                SampleFrequency = EnelHelper.GetDefaultSampleFrequency(companySoftwareSettings);

                CalendarCode = EnelHelper.GetDefaultCalendarCode(companySoftwareSettings);

                IsSupplyStatusSupported = true;
                IsSupplyStatusEditable = false;

                IsSupplyStartDateSupported = true;
                IsSupplyStartDateEditable = false;

                IsSupplyEndDateSupported = true;
                IsSupplyEndDateEditable = false;

                IsBillingStartDateSupported = true;
                IsBillingStartDateEditable = false;

                IsBillingPeriodicitySupported = true;
                IsBillingPeriodicityEditable = false;

                IsNetworkConnectionKindSupported = true;
                IsNetworkConnectionKindEditable = /*false*/SMPRTemporarySettings.IsNetworkConnectionKindEditable;

                IsTsenSupported = true;
                IsTsenEditable = false;

                IsPegiCodeSupported = true;
                IsPegiCodeEditable = false;

                IsDisplayCodeSupported = true;
                IsDisplayCodeEditable = false;

                IsSampleFrequencySupported = true;
                IsSampleFrequencyEditable = false;

                IsCalendarCodeSupported = true;
                IsCalendarCodeEditable = false;
            }
            else
                base.BindAndEnableMainSecondGenerationProperties();
        }

        protected override void BindAndEnableRemovalReadings()
        {
            if (UnitOfWork.Context.Stage.RequestSource.IsAnyWorkOrder())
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

                IsCurrentReadingTimestampSupported = true;
                IsCurrentReadingTimestampEditable = false;

                IsCurrentActiveEnergyInputT1Supported = true;
                IsCurrentActiveEnergyInputT1Editable = false;

                IsCurrentActiveEnergyInputT2Supported = true;
                IsCurrentActiveEnergyInputT2Editable = false;

                IsCurrentActiveEnergyInputT3Supported = true;
                IsCurrentActiveEnergyInputT3Editable = false;

                IsCurrentActiveEnergyInputT4Supported = true;
                IsCurrentActiveEnergyInputT4Editable = false;

                IsCurrentActiveEnergyInputT5Supported = true;
                IsCurrentActiveEnergyInputT5Editable = false;

                IsCurrentActiveEnergyInputT6Supported = true;
                IsCurrentActiveEnergyInputT6Editable = false;

                IsPreviousReadingTimestampSupported = true;
                IsPreviousReadingTimestampEditable = false;

                IsPreviousActiveEnergyInputT1Supported = true;
                IsPreviousActiveEnergyInputT1Editable = false;

                IsPreviousActiveEnergyInputT2Supported = true;
                IsPreviousActiveEnergyInputT2Editable = false;

                IsPreviousActiveEnergyInputT3Supported = true;
                IsPreviousActiveEnergyInputT3Editable = false;

                IsPreviousActiveEnergyInputT4Supported = true;
                IsPreviousActiveEnergyInputT4Editable = false;

                IsPreviousActiveEnergyInputT5Supported = true;
                IsPreviousActiveEnergyInputT5Editable = false;

                IsPreviousActiveEnergyInputT6Supported = true;
                IsPreviousActiveEnergyInputT6Editable = false;
            }
            else
                base.BindAndEnableRemovalReadings();
        }

        protected override void BindAndEnableTariffConfigurations()
        {
            if (UnitOfWork.Context.Stage.RequestSource.IsAnyWorkOrder())
            {
                var tariffConfigurations = new List<DayTariffConfigurationV1>();

                IsTariffConfigurationEditable = IsTariffConfigurationsNeeded();

                WeekTariffConfiguration.Bind(tariffConfigurations, IsTariffConfigurationEditable);
            }
            else
                base.BindAndEnableTariffConfigurations();
        }

        protected override bool IsSerialNumberNeeded() => false;

        protected override bool IsDeviceSecurityKeysNeeded() => false;

        protected override bool IsKapiKasiNeeded() => true;

        protected override bool IsDisconnectableSupplyNeeded() => true;

        protected override bool IsPODNeeded() => true;

        protected override bool IsAlternativeSupplyPointCodeNeeded() => true;

        protected override bool IsAvailableAndContractualPowersNeeded() => true;

        protected override bool IsReductionFactorNeeded() => true;

        protected override bool IsTariffCodeNeeded() => true;

        protected override bool IsTariffConfigurationsNeeded() => true;

        protected override bool IsSupplyTypeNeeded() => true;

        protected override bool IsLanguageNeeded() => false;

        protected override bool IsTraderPropertiesNeeded() => true;

        protected override bool IsMainSecondGenerationPropertiesNeeded() => true;

        protected override bool IsRemovalReadingsNeeded() => true;

        protected override bool IsNetworkConnectionKindNeeded() => true;

        protected override Task<ISMPRResponse> OnProceed(ISMPRLauncherService launcher)
        {
            var request = launcher.Installation();

            FillRequestWithIdentity(request);
            FillRequestWithProgrammingParameters(request);

            return launcher.PerformRequest(request, UnitOfWork.Logger);
        }

        protected override string GetActivityCode() => MdmCommandCode.Installation;

        protected override DeviceSecurityKeysV1WfmFilters GetSecurityKeyFilters()
        {
            return new DeviceSecurityKeysV1WfmFilters
            {
                DeviceSerialNumber = new TrnStringFilter(SerialNumber),
                SupplyPointCode = new TrnStringFilter(POD),
                Kind = new TrnEnumArrayFilter<MdmSecurityKeyKind>(MdmSecurityKeyKind.Token)
            };
        }

        protected override void BindWorkOrderExternalId()
        {
            if (UnitOfWork.Context.Stage.RequestSource.IsAnyWorkOrder())
            {
                WorkOrderExternalId = _incomingData.ExternalId.IfNullOrWhiteSpace(() => _incomingData.WorkOrder.ExternalId);
            }
            else
            {
                WorkOrderExternalId = null;
            }
        }
    }
}