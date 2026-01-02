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

namespace TammMobile.ViewModels.Devices.Gas.Communication
{
    public class GasSacCommunicationTestWithCommunicationParametersDialogViewModel : TMViewModel<IDeviceUnitOfWork>
    {
        public GasSacCommunicationTestWithCommunicationParametersDialogViewModel(ITrnNavigationService navigationService, ITMUnitOfWorkFactory<IDeviceUnitOfWork> uowFactory)
            : base(navigationService, uowFactory)
        {
            Initialize();
            AddRules();
            CreateCommands();
            Bind();
            DialogCanBeCanceled = true;
        }

        protected void Initialize()
        {
            Title = "CommunicationTest".GetClientResource();
            LoadDemographicsData();
        }

        private void LoadDemographicsData()
        {
            ManualCommunicationPushIndexes = ItemsSourceHelper.UIManualCommunicationPushIndexes();
        }

        protected override void AddRules()
        {
            base.AddRules();

            Rules.SacCommunicationTestWithCommunicationParameters(this);
        }

        protected void Bind()
        {
            Validate();
        }

        protected override void OnInitialize(ITrnNavigationParameters parameters)
        {
            base.OnInitialize(parameters);

            AdditionalMessage = parameters.TryGetValue<string>("AdditionalMessage");
        }

        private int? _selectedManualCommunicationDelay;
        public int? SelectedManualCommunicationDelay
        {
            get => _selectedManualCommunicationDelay;
            set
            {
                SetProperty(ref _selectedManualCommunicationDelay, value);
                RaisePropertyChanged(nameof(SelectedManualCommunicationDelay));
            }
        }

        private TrnUIValue<byte?> _selectedManualCommunicationPushIndex;
        public TrnUIValue<byte?> SelectedManualCommunicationPushIndex
        {
            get => _selectedManualCommunicationPushIndex;
            set
            {
                SetProperty(ref _selectedManualCommunicationPushIndex, value);
                RaisePropertyChanged(nameof(SelectedManualCommunicationPushIndex));
            }
        }

        private string _additionalMessage;
        public string AdditionalMessage
        {
            get => _additionalMessage;
            set
            {
                SetProperty(ref _additionalMessage, value);
                RaisePropertyChanged(nameof(AdditionalMessage));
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
                    OnRequestClose(new SacCommunicationTestWithCommunicationParametersNavigationParameters((ushort)SelectedManualCommunicationDelay.Value, SelectedManualCommunicationPushIndex.Value.Value, UnitOfWork));
                }
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                await Navigation.ShowErrorAsync(ex);
            }
        }
    }

    public class SacCommunicationTestWithCommunicationParametersNavigationParameters : TrnDialogParameters
    {

        public SacCommunicationTestWithCommunicationParametersNavigationParameters(ushort manualCommunicationDelay, byte manualCommunicationPushIndex, ITMUnitOfWork uow)
        {
            ManualCommunicationDelay = manualCommunicationDelay;
            ManualCommunicationPushIndex = manualCommunicationPushIndex;
        }

        public SacCommunicationTestWithCommunicationParametersNavigationParameters(IDialogParameters parameters)
            : base(parameters)
        {
        }

        public ushort ManualCommunicationDelay
        {
            get => GetValue<ushort>(nameof(ManualCommunicationDelay));
            private set => Add(nameof(ManualCommunicationDelay), value);
        }

        public byte ManualCommunicationPushIndex
        {
            get => GetValue<byte>(nameof(ManualCommunicationPushIndex));
            private set => Add(nameof(ManualCommunicationPushIndex), value);
        }
    }
}
