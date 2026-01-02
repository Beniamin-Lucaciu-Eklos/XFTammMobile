using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using TammMobile.Comm.Enel.SMPR;
using TammMobile.Core.Data;
using TammMobile.Core.Devices;
using TammMobile.Core.Services.Devices;
using TammMobile.Core.UnitsOfWork;
using TammMobile.Resources;
using Terranova.CrossPlatform.Mobile.Core.Navigation;
using Terranova.CrossPlatform.Mobile.Core.Views;
using Terranova.EIP.Plugin.MDM.Abstractions;

namespace TammMobile.ViewModels.Devices.Electric.SMPR
{
    public class SMPRDataReadingPageViewModel : SMPRActivityBaseViewModel
    {
        public SMPRDataReadingPageViewModel(ITrnNavigationService navigationService,
                                            ITMUnitOfWorkFactory<IDeviceUnitOfWork> uowFactory,
                                            Lazy<ISMPRLauncherService> svcSMPRLauncher)
            : base(navigationService, uowFactory, svcSMPRLauncher)
        {
        }

        protected override void OnInitialize(ITrnNavigationParameters parameters)
        {
            try
            {
                base.OnInitialize(parameters);

                ReadingPeriods = new List<TrnUIEnumValue<ReadingPeriod>>();
                ReadingPeriods.Add(new TrnUIEnumValue<ReadingPeriod>(ReadingPeriod.Current, UnitOfWork.Resources));
                ReadingPeriods.Add(new TrnUIEnumValue<ReadingPeriod>(ReadingPeriod.Previous, UnitOfWork.Resources));
                SelectedReadingPeriod = ReadingPeriods.First(x => x.Value == ReadingPeriod.Current);

            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        protected override void AddRules()
        {
            base.AddRules();

            Rules.Add(new TMValidationMandatoryRule(nameof(SelectedReadingPeriod),
                () => SelectedReadingPeriod is not null));
        }

        protected override void Bind()
        {
            using (MaskChanges())
            {
                base.Bind();

                Title = "Devices_Enel_SMPR_DataReadingsPageTitle".GetClientResource();

                BindReadings(UnitOfWork.Context.Stage.Device?.Readings);
            }
        }

        public List<TrnUIEnumValue<ReadingPeriod>> ReadingPeriods { get; private set; }

        private TrnUIEnumValue<ReadingPeriod> _selectedReadingPeriod;
        public TrnUIEnumValue<ReadingPeriod> SelectedReadingPeriod
        {
            get => _selectedReadingPeriod;
            set => SetProperty(ref _selectedReadingPeriod, value);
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
            try
            {
                ISMPRRequest request;

                if (SelectedReadingPeriod?.Value == ReadingPeriod.Current)
                {
                    //TMBL [DATAREADING] GetWorkOrderActivityPage
                    request = launcher.CurrentPeriodReading();
                }
                else if (SelectedReadingPeriod?.Value == ReadingPeriod.Previous)
                {
                    request = launcher.PreviousPeriodReading();
                }
                else
                    throw new ArgumentException(string.Format("MessageLauncherReadingPeriodExceptionFormat".GetClientResource(), SelectedReadingPeriod?.Value));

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