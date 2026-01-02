using System;
using System.Threading.Tasks;
using TammMobile.Comm.Enel.SMPR;
using TammMobile.Core.Services.Devices;
using TammMobile.Core.UnitsOfWork;
using TammMobile.Resources;
using Terranova.CrossPlatform.Mobile.Core.Navigation;
using Terranova.EIP.Plugin.MDM.Abstractions;

namespace TammMobile.ViewModels.Devices.Electric.SMPR
{
    public class SMPRDisplayReprogrammingPageViewModel : SMPRActivityBaseViewModel
    {
        public SMPRDisplayReprogrammingPageViewModel(ITrnNavigationService navigationService,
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

                Title = "Devices_Enel_SMPR_DisplayReprogrammingPageTitle".GetClientResource();
            }
        }

        protected override void BindAndEnableMainSecondGenerationProperties()
        {
            base.BindAndEnableMainSecondGenerationProperties();

            IsSupplyStatusSupported = false;
            IsSupplyStatusEditable = false;

            IsSupplyStartDateSupported = false;
            IsSupplyStartDateEditable = false;

            IsSupplyEndDateSupported = false;
            IsSupplyEndDateEditable = false;

            IsBillingStartDateSupported = false;
            IsBillingStartDateEditable = false;

            IsBillingPeriodicitySupported = false;
            IsBillingPeriodicityEditable = false;

            IsTsenSupported = false;
            IsTsenEditable = false;

            IsSampleFrequencySupported = false;
            IsSampleFrequencyEditable = false;

            IsCalendarCodeSupported = false;
            IsCalendarCodeEditable = false;
        }

        protected override bool IsSerialNumberNeeded() => true;

        protected override bool IsDeviceSecurityKeysNeeded() => true;

        protected override bool IsKapiKasiNeeded() => false;

        protected override bool IsDisconnectableSupplyNeeded() => false;

        protected override bool IsPODNeeded() => false;

        protected override bool IsAlternativeSupplyPointCodeNeeded() => false;

        protected override bool IsAvailableAndContractualPowersNeeded() => false;

        protected override bool IsReductionFactorNeeded() => false;

        protected override bool IsTariffCodeNeeded() => true;

        protected override bool IsTariffConfigurationsNeeded() => true;

        protected override bool IsSupplyTypeNeeded() => true;

        protected override bool IsLanguageNeeded() => false;

        protected override bool IsTraderPropertiesNeeded() => true;

        protected override bool IsMainSecondGenerationPropertiesNeeded() => true;

        protected override bool IsRemovalReadingsNeeded() => false;

        protected override bool IsNetworkConnectionKindNeeded() => false;

        protected override Task<ISMPRResponse> OnProceed(ISMPRLauncherService launcher)
        {
            var request = launcher.DeviceDisplayReprogramming();

            FillRequestWithIdentity(request);
            FillRequestWithProgrammingParameters(request);

            return launcher.PerformRequest(request, UnitOfWork.Logger);
        }

        protected override string GetActivityCode() => MdmCommandCode.DeviceDisplayReprogramming;
    }
}
