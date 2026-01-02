using System;
using System.Threading.Tasks;
using TammMobile.Comm.Enel.SMPR;
using TammMobile.Core.Devices;
using TammMobile.Core.Services.Devices;
using TammMobile.Core.UnitsOfWork;
using TammMobile.Resources;
using Terranova.CrossPlatform.Mobile.Core.Navigation;
using Terranova.EIP.Plugin.MDM.Abstractions;

namespace TammMobile.ViewModels.Devices.Electric.SMPR
{
    public class SMPRPreviousPeriodReadingsPageViewModel : SMPRActivityBaseViewModel
    {
        public SMPRPreviousPeriodReadingsPageViewModel(ITrnNavigationService navigationService,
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

                Title = "Devices_Enel_SMPR_PreviousPeriodReadingsPageTitle".GetClientResource();

                BindReadings(UnitOfWork.Context.Stage.Device?.Readings);
            }
        }

        protected override bool IsSerialNumberNeeded() => true;

        protected override bool IsDeviceSecurityKeysNeeded() => true;

        protected override bool IsKapiKasiNeeded() => false;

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

        protected override bool InterestedToPreviousReadings => true;

        protected override DateTime ComputeReadingsTimestamp(ISMPRResponse outcome)
        {
            DateTime dtReadings = EnelHelper.ComputePreviousReadingsTimestamp(outcome.METER.DT_EXECUTION_PREVIOUS);
            return dtReadings;
        }

        protected override Task<ISMPRResponse> OnProceed(ISMPRLauncherService launcher)
        {
            try
            {
                var request = launcher.PreviousPeriodReading();

                FillRequestWithIdentity(request);

                return launcher.PerformRequest(request, UnitOfWork.Logger);
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        protected override string GetActivityCode() => MdmCommandCode.TotalizersReading;
    }
}