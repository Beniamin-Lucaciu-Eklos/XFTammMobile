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
    public class SMPRDiagnosticsResetViewModel : SMPRActivityBaseViewModel
    {
        public SMPRDiagnosticsResetViewModel(ITrnNavigationService navigationService,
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

                Title = "Devices_Enel_SMPR_DiagnosticsResetPageTitle".GetClientResource();

#if DEBUG_TEST_FEATURES
                if (UnitOfWork.Context.Application.DebugOptions.IsPreBind)
                {
                    //StartInvokeOnMainThreadAsync(() =>
                    //{
                    //    SerialNumber = "18B4E5MA800002347";
                    //    SerialNumber = "19B4E5MA800005339";
                    //});
                }

                //TMBL Navigation Diagnostic Reset Debug Targets
                if (UnitOfWork.Context.Application.DebugOptions.Targets.GetFlag(Core.Debugging.TMDebugTarget.DownloadKeys))
                {
                    StartInvokeOnMainThreadAsync(async () =>
                    {
                        await DownloadDeviceSecurityKeysAsync();
                        //await ProceedAsync();
                    });
                }
#endif
            }
        }

        protected override bool IsSerialNumberNeeded() => true;

        protected override bool IsDeviceSecurityKeysNeeded() => true;

        protected override bool IsKapiKasiNeeded() => true;

        protected override bool IsDisconnectableSupplyNeeded() => false;

        protected override bool IsPODNeeded() => false;

        protected override bool IsAlternativeSupplyPointCodeNeeded() => false;

        protected override bool IsAvailableAndContractualPowersNeeded() => false;

        protected override bool IsReductionFactorNeeded() => false;

        protected override bool IsTariffCodeNeeded() => false;

        protected override bool IsTariffConfigurationsNeeded() => false;

        protected override bool IsSupplyTypeNeeded() => false;

        protected override bool IsLanguageNeeded() => false;

        protected override bool IsTraderPropertiesNeeded() => false;

        protected override bool IsMainSecondGenerationPropertiesNeeded() => false;

        protected override bool IsRemovalReadingsNeeded() => false;

        protected override bool IsNetworkConnectionKindNeeded() => false;

        protected override Task<ISMPRResponse> OnProceed(ISMPRLauncherService launcher)
        {
            var request = launcher.DiagnosticsReset();

            FillRequestWithIdentity(request);
            FillRequestWithProgrammingParameters(request);

            return launcher.PerformRequest(request, UnitOfWork.Logger);
        }

        protected override string GetActivityCode() => MdmCommandCode.DiagnosticsReset;
    }
}
