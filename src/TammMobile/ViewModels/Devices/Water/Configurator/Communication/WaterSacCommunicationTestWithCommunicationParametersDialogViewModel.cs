using System;
using System.Threading.Tasks;
using TammMobile.Core.Services.Devices;
using TammMobile.Core.UIHelpers;
using TammMobile.Core.UnitsOfWork;
using TammMobile.Resources;
using Terranova.CrossPlatform.Mobile.Core.Commands;
using Terranova.CrossPlatform.Mobile.Core.Navigation;
using Terranova.CrossPlatform.Mobile.Core.Views;
using Terranova.CrossPlatform.Mobile.MVVM.Services.Dialogs;

namespace TammMobile.ViewModels.Devices.Water.Configurator.Communication
{
    public class WaterSacCommunicationTestWithCommunicationParametersDialogViewModel : TMViewModel<IDeviceUnitOfWork>
    {
        public WaterSacCommunicationTestWithCommunicationParametersDialogViewModel(ITrnNavigationService navigationService, ITMUnitOfWorkFactory<IDeviceUnitOfWork> uowFactory)
            : base(navigationService, uowFactory)
        {
            DialogCanBeCanceled = true;
            Initialize();
            AddRules();
            CreateCommands();
            Bind();
        }

        protected void Initialize()
        {
            Title = "CommunicationTest".GetClientResource();
            LoadDemographicsData();
        }

        private void LoadDemographicsData()
        {
            ManualCommunicationPushIndexes = ItemsSourceHelper.UISacTestCommunicationModalitiesForWater();
        }

        protected override void AddRules()
        {
            base.AddRules();

            Rules.AddValidationForWaterSacCommunicationTestWithCommunicationParameters(this);
        }

        protected void Bind()
        {
            Validate();
        }

        private TrnUIValue<byte?> _selectedManualCommunicationPushIndex;
        public TrnUIValue<byte?> SelectedManualCommunicationPushIndex
        {
            get => _selectedManualCommunicationPushIndex;
            set
            {
                SetProperty(ref _selectedManualCommunicationPushIndex, value);
                Validate(nameof(SelectedManualCommunicationPushIndex));
            }
        }

        public TrnUIObservableCollection<byte?> ManualCommunicationPushIndexes { get; protected set; }

        public TrnTaskDelegateCommand StartCommunicationTestCommand { get; protected set; }

        protected void CreateCommands()
        {
            StartCommunicationTestCommand = new TrnTaskDelegateCommand(ExecuteStartCommunicationTest);
        }

        private async Task ExecuteStartCommunicationTest()
        {
            try
            {
                bool isValid = Validate();
                if (isValid)
                {
                    OnRequestClose(new WaterSacCommunicationTestWithParameters(SelectedManualCommunicationPushIndex.Value.Value));
                }
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                await Navigation.ShowErrorAsync(ex);
            }
        }
    }

    public class WaterSacCommunicationTestWithParameters : TrnDialogParameters
    {
        public WaterSacCommunicationTestWithParameters(byte manualCommunicationPushIndex)
        {
            ManualCommunicationPushIndex = manualCommunicationPushIndex;
        }

        public WaterSacCommunicationTestWithParameters(IDialogParameters parameters)
            : base(parameters)
        {
        }

        public byte ManualCommunicationPushIndex
        {
            get => GetValue<byte>(nameof(ManualCommunicationPushIndex));
            private set => Add(nameof(ManualCommunicationPushIndex), value);
        }
    }
}
