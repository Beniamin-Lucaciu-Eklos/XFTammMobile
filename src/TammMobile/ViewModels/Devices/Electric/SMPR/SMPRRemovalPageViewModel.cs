using System;
using System.Threading.Tasks;
using TammMobile.Comm.Enel.SMPR;
using TammMobile.Core.Services.Devices;
using TammMobile.Core.UnitsOfWork;
using TammMobile.Resources;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Mobile.Core.Navigation;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.TammMobile;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkOrders;

namespace TammMobile.ViewModels.Devices.Electric.SMPR
{
    public class SMPRRemovalPageViewModel : SMPRActivityBaseViewModel
    {
        public SMPRRemovalPageViewModel(ITrnNavigationService navigationService,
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

                string title = null;

                if (UnitOfWork.Context.Stage.RequestSource.IsAnyWorkOrder())
                {
                    var workOrder = _incomingData.WorkOrder;

                    if (workOrder?.Code == MdmWorkOrderCode.Substitution
                        || workOrder?.Code == MdmWorkOrderCode.SubstitutionWithoutReprogramming
                        || workOrder?.Code == MdmWorkOrderCode.Shifting)
                    {
                        title = "Devices_Enel_SMPR_PreviousPeriodReadingsAndRemovalPageTitle".GetClientResource();
                    }
                }

                Title = !title.IsNullOrEmpty() ? title : "Devices_Enel_SMPR_RemovalPageTitle".GetClientResource();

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

        protected override Task<ISMPRResponse> OnProceed(ISMPRLauncherService launcher)
        {
            bool isRemovalActivity = true;

            if (UnitOfWork.Context.Stage.RequestSource.IsAnyWorkOrder())
            {
                isRemovalActivity = _incomingData.WorkOrder?.Code != MdmWorkOrderCode.SubstitutionWithoutReprogramming;
            }

            ISMPRRequest request = isRemovalActivity ? launcher.Removal() : launcher.CurrentPeriodReading();

            FillRequestWithIdentity(request);

            return launcher.PerformRequest(request, UnitOfWork.Logger);
        }

        protected override string GetActivityCode() => MdmCommandCode.Removal;
    }
}
