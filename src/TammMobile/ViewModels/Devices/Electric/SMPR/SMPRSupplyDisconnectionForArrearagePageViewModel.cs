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
    public class SMPRSupplyDisconnectionForArrearageViewModel : SMPRActivityBaseViewModel
    {
        public SMPRSupplyDisconnectionForArrearageViewModel(ITrnNavigationService navigationService,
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

                Title = "Devices_Enel_SMPR_SupplyDisconnectionForArrearagePageTitle".GetClientResource();
            }
        }

        protected override bool IsSerialNumberNeeded() => true;

        protected override bool IsDeviceSecurityKeysNeeded() => true;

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

        protected override bool IsRemovalReadingsNeeded() => false;

        protected override bool IsNetworkConnectionKindNeeded() => false;

        protected override Task<ISMPRResponse> OnProceed(ISMPRLauncherService launcher)
        {
            var request = launcher.SupplyDisconnectionForArrearage();

            FillRequestWithIdentity(request);
            FillRequestWithProgrammingParameters(request);

            return launcher.PerformRequest(request, UnitOfWork.Logger);
        }

        protected override string GetActivityCode() => MdmCommandCode.SupplyDisconnectionForArrearage;
    }
}