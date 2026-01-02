using System;
using System.Threading.Tasks;
using TammMobile.Comm.Enel.SMPR;
using TammMobile.Core.Services.Devices;
using TammMobile.Core.UnitsOfWork;
using TammMobile.Resources;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.CrossPlatform.Mobile.Core.Navigation;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Devices;

namespace TammMobile.ViewModels.Devices.Electric.SMPR
{
    public class SMPRInstallationPageViewModel : SMPRActivityBaseViewModel
    {
        public SMPRInstallationPageViewModel(ITrnNavigationService navigationService,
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

                Title = "Devices_Enel_SMPR_InstallationPageTitle".GetClientResource();
            }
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
    }
}