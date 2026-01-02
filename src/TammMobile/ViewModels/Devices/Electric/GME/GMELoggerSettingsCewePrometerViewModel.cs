using Microsoft.Extensions.DependencyInjection;
using System;
using TammMobile.Core.Services.Devices;
using TammMobile.Core.UIHelpers;
using TammMobile.Core.UnitsOfWork;
using Terranova.CrossPlatform.Mobile.Core.Navigation;
using Terranova.CrossPlatform.Mobile.Core.Views;

namespace TammMobile.ViewModels.Devices.Electric.GME
{
    public class GMELoggerSettingsCewePrometerViewModel : TMViewModel<IDeviceUnitOfWork>
    {
        public GMELoggerSettingsCewePrometerViewModel(ITrnNavigationService navigationService, ITMUnitOfWorkFactory<IDeviceUnitOfWork> uowFactory)
          : base(navigationService, uowFactory)
        {
        }

        protected override void OnInitialize(ITrnNavigationParameters parameters)
        {
            try
            {
                base.OnInitialize(parameters);

                LoadDemographicsData();

                var uowFactory = UnitOfWork.Context.Services.GetRequiredService<ITMUnitOfWorkFactory<IDeviceUnitOfWork>>();

                LoggerChannelSettings1 = new GMELoggerSettingsSingleChannelCewePrometerViewModel(Navigation, uowFactory);
                LoggerChannelSettings1.Initialize(parameters);
                LoggerChannelSettings2 = new GMELoggerSettingsSingleChannelCewePrometerViewModel(Navigation, uowFactory);
                LoggerChannelSettings2.Initialize(parameters);
                LoggerChannelSettings3 = new GMELoggerSettingsSingleChannelCewePrometerViewModel(Navigation, uowFactory);
                LoggerChannelSettings3.Initialize(parameters);
                LoggerChannelSettings4 = new GMELoggerSettingsSingleChannelCewePrometerViewModel(Navigation, uowFactory);
                LoggerChannelSettings4.Initialize(parameters);
                LoggerChannelSettings5 = new GMELoggerSettingsSingleChannelCewePrometerViewModel(Navigation, uowFactory);
                LoggerChannelSettings5.Initialize(parameters);
                LoggerChannelSettings6 = new GMELoggerSettingsSingleChannelCewePrometerViewModel(Navigation, uowFactory);
                LoggerChannelSettings6.Initialize(parameters);
                LoggerChannelSettings7 = new GMELoggerSettingsSingleChannelCewePrometerViewModel(Navigation, uowFactory);
                LoggerChannelSettings7.Initialize(parameters);
                LoggerChannelSettings8 = new GMELoggerSettingsSingleChannelCewePrometerViewModel(Navigation, uowFactory);
                LoggerChannelSettings8.Initialize(parameters);
                LoggerChannelSettings9 = new GMELoggerSettingsSingleChannelCewePrometerViewModel(Navigation, uowFactory);
                LoggerChannelSettings9.Initialize(parameters);
                LoggerChannelSettings10 = new GMELoggerSettingsSingleChannelCewePrometerViewModel(Navigation, uowFactory);
                LoggerChannelSettings10.Initialize(parameters);
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        private void LoadDemographicsData()
        {
            LoggerPeriods = ItemsSourceHelper.UICewePrometerPeriods();
            LoggerChannelCounts = ItemsSourceHelper.UICewePrometerChannelCounts();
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
                hasResults |= LoggerChannelSettings1.HasResults;
                hasResults |= LoggerChannelSettings2.HasResults;
                hasResults |= LoggerChannelSettings3.HasResults;
                hasResults |= LoggerChannelSettings4.HasResults;
                hasResults |= LoggerChannelSettings5.HasResults;
                hasResults |= LoggerChannelSettings6.HasResults;
                hasResults |= LoggerChannelSettings7.HasResults;
                hasResults |= LoggerChannelSettings8.HasResults;
                hasResults |= LoggerChannelSettings9.HasResults;
                hasResults |= LoggerChannelSettings10.HasResults;

                return hasResults;
            }
        }

        private TrnUIObservableCollection<int?> _loggerPeriods;
        public TrnUIObservableCollection<int?> LoggerPeriods
        {
            get => _loggerPeriods;
            set => SetProperty(ref _loggerPeriods, value);
        }

        private TrnUIValue<int?> _selectedLoggerPeriod;
        public TrnUIValue<int?> SelectedLoggerPeriod
        {
            get => _selectedLoggerPeriod;
            set => SetProperty(ref _selectedLoggerPeriod, value);
        }

        private TrnUIObservableCollection<string> _loggerChannelCounts;
        public TrnUIObservableCollection<string> LoggerChannelCounts
        {
            get => _loggerChannelCounts;
            set => SetProperty(ref _loggerChannelCounts, value);
        }

        private TrnUIValue<string> _selectedLoggerChannelCount;
        public TrnUIValue<string> SelectedLoggerChannelCount
        {
            get => _selectedLoggerChannelCount;
            set => SetProperty(ref _selectedLoggerChannelCount, value);
        }

        public GMELoggerSettingsSingleChannelCewePrometerViewModel LoggerChannelSettings1 { get; set; }
        public GMELoggerSettingsSingleChannelCewePrometerViewModel LoggerChannelSettings2 { get; set; }
        public GMELoggerSettingsSingleChannelCewePrometerViewModel LoggerChannelSettings3 { get; set; }
        public GMELoggerSettingsSingleChannelCewePrometerViewModel LoggerChannelSettings4 { get; set; }
        public GMELoggerSettingsSingleChannelCewePrometerViewModel LoggerChannelSettings5 { get; set; }
        public GMELoggerSettingsSingleChannelCewePrometerViewModel LoggerChannelSettings6 { get; set; }
        public GMELoggerSettingsSingleChannelCewePrometerViewModel LoggerChannelSettings7 { get; set; }
        public GMELoggerSettingsSingleChannelCewePrometerViewModel LoggerChannelSettings8 { get; set; }
        public GMELoggerSettingsSingleChannelCewePrometerViewModel LoggerChannelSettings9 { get; set; }
        public GMELoggerSettingsSingleChannelCewePrometerViewModel LoggerChannelSettings10 { get; set; }
    }
}
