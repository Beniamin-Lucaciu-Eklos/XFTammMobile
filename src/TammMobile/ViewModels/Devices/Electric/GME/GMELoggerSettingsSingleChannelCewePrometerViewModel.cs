using System;
using TammMobile.Core.Devices;
using TammMobile.Core.Services.Devices;
using TammMobile.Core.UIHelpers;
using TammMobile.Core.UnitsOfWork;
using Terranova.CrossPlatform.Mobile.Core.Navigation;
using Terranova.CrossPlatform.Mobile.Core.Views;

namespace TammMobile.ViewModels.Devices.Electric.GME
{
    public class GMELoggerSettingsSingleChannelCewePrometerViewModel : TMViewModel<IDeviceUnitOfWork>
    {
        public GMELoggerSettingsSingleChannelCewePrometerViewModel(ITrnNavigationService navigationService, ITMUnitOfWorkFactory<IDeviceUnitOfWork> uowFactory)
            : base(navigationService, uowFactory)
        {
        }

        protected override void OnInitialize(ITrnNavigationParameters parameters)
        {
            try
            {
                base.OnInitialize(parameters);

                LoadDemographicsData();
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        private void LoadDemographicsData()
        {
            ChannelTypes = ItemsSourceHelper.UIChannelDeviceMeasureKinds();
            ChannelPhases = ItemsSourceHelper.UIChannelLogPhases();
            ChannelValues = ItemsSourceHelper.UIChannelLogValueTypes();
        }

        protected override void AddRules()
        {
            base.AddRules();
        }

        public override bool HasResults
        {
            get
            {
                var hasResults = base.HasResults;
                return hasResults;
            }
        }

        private TrnUIObservableCollection<DeviceMeasureKind?> _channelTypes;
        public TrnUIObservableCollection<DeviceMeasureKind?> ChannelTypes
        {
            get => _channelTypes;
            set => SetProperty(ref _channelTypes, value);
        }

        private TrnUIValue<DeviceMeasureKind?> _selectedChannelType;
        public TrnUIValue<DeviceMeasureKind?> SelectedChannelType
        {
            get => _selectedChannelType;
            set => SetProperty(ref _selectedChannelType, value);
        }

        private TrnUIObservableCollection<ChannelLogPhase?> _channelPhases;
        public TrnUIObservableCollection<ChannelLogPhase?> ChannelPhases
        {
            get => _channelPhases;
            set => SetProperty(ref _channelPhases, value);
        }

        private TrnUIValue<ChannelLogPhase?> _selectedChannelPhase;
        public TrnUIValue<ChannelLogPhase?> SelectedChannelPhase
        {
            get => _selectedChannelPhase;
            set => SetProperty(ref _selectedChannelPhase, value);
        }

        private TrnUIObservableCollection<ChannelLogValueType?> _channelValues;
        public TrnUIObservableCollection<ChannelLogValueType?> ChannelValues
        {
            get => _channelValues;
            set => SetProperty(ref _channelValues, value);
        }

        private TrnUIValue<ChannelLogValueType?> _selectedChannelValue;
        public TrnUIValue<ChannelLogValueType?> SelectedChannelValue
        {
            get => _selectedChannelValue;
            set => SetProperty(ref _selectedChannelValue, value);
        }
    }
}
