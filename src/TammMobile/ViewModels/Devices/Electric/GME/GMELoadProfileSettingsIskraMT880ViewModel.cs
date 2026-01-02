using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using TammMobile.Comm.Dlms.Attributes.LLSCP.Iskra.Helpers;
using TammMobile.Core;
using TammMobile.Core.Devices;
using TammMobile.Core.Services.Devices;
using TammMobile.Core.UIHelpers;
using TammMobile.Core.UnitsOfWork;
using TammMobile.Resources;
using Terranova.CrossPlatform.Mobile.Core.Commands;
using Terranova.CrossPlatform.Mobile.Core.Events;
using Terranova.CrossPlatform.Mobile.Core.Navigation;
using Terranova.CrossPlatform.Mobile.Core.Views;
using ClientResources = TammMobile.Resources.ResourcesHelper;

namespace TammMobile.ViewModels.Devices.Electric.GME
{
    public class GMELoadProfileSettingsIskraMT880ViewModel : TMViewModel<IDeviceUnitOfWork>
    {
        private const int MaximumLoadProfileObjects = 8;
        private SelectedLoadProfileSettingsObjectsConsistency _selectedLoadProfileSettingsObjectsConsistency;

        public GMELoadProfileSettingsIskraMT880ViewModel(ITrnNavigationService navigationService, ITMUnitOfWorkFactory<IDeviceUnitOfWork> uowFactory)
          : base(navigationService, uowFactory)
        {
            SetDefaultCommand = new TrnTaskDelegateCommand(() => TrnToastEvent.ResolveAndPublish("SetDefaultCommand executed"));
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
            LoggerPeriods = ItemsSourceHelper.UILoadProfilePeriods();
            LoadProfileObjectCounts = ItemsSourceHelper.UILoadProfileObjects(MaximumLoadProfileObjects);

            Func<DeviceMeasureKind, string> DeviceMeasureKindDescription = kind => ClientResources.GetLocalizedDBDescription(kind);
            List<TrnUIValue<string>> loadProfileSettingsObjects = new List<TrnUIValue<string>>();
            loadProfileSettingsObjects.Add(new TrnUIValue<string>(null, string.Empty));
            loadProfileSettingsObjects.Add(new TrnUIValue<string>(IskraMT880LoadProfileHelper.ClockObis.ToString(), "DateAndTime".GetClientResource()));
            loadProfileSettingsObjects.Add(new TrnUIValue<string>(IskraMT880LoadProfileHelper.ProfileStatusObis.ToString(), "MeasureProfileStatus".GetClientResource()));
            loadProfileSettingsObjects.Add(new TrnUIValue<string>(IskraMT880LoadProfileHelper.LastAverageDemandRegisterActiveEnergyImportObis.ToString(),
                DeviceMeasureKindDescription(DeviceMeasureKind.ImportedActiveEnergy)));
            loadProfileSettingsObjects.Add(new TrnUIValue<string>(IskraMT880LoadProfileHelper.LastAverageDemandRegisterReactiveEnergyQIObis.ToString(),
                DeviceMeasureKindDescription(DeviceMeasureKind.ImportedReactiveInductiveEnergy)));
            loadProfileSettingsObjects.Add(new TrnUIValue<string>(IskraMT880LoadProfileHelper.LastAverageDemandRegisterReactiveEnergyQIVObis.ToString(),
                DeviceMeasureKindDescription(DeviceMeasureKind.ExportedReactiveCapacitiveEnergy)));
            loadProfileSettingsObjects.Add(new TrnUIValue<string>(IskraMT880LoadProfileHelper.LastAverageDemandRegisterActiveEnergyExportObis.ToString(),
                DeviceMeasureKindDescription(DeviceMeasureKind.ExportedActiveEnergy)));
            loadProfileSettingsObjects.Add(new TrnUIValue<string>(IskraMT880LoadProfileHelper.LastAverageDemandRegisterReactiveEnergyQIIObis.ToString(),
                DeviceMeasureKindDescription(DeviceMeasureKind.ImportedReactiveCapacitiveEnergy)));
            loadProfileSettingsObjects.Add(new TrnUIValue<string>(IskraMT880LoadProfileHelper.LastAverageDemandRegisterReactiveEnergyQIIIObis.ToString(),
                DeviceMeasureKindDescription(DeviceMeasureKind.ExportedReactiveInductiveEnergy)));

            var uowFactory = UnitOfWork.Context.Services.GetRequiredService<ITMUnitOfWorkFactory<IDeviceUnitOfWork>>();

            SelectedLoadProfileSettingsObjects1 = new SelectedLoadProfileSettingsObjectsViewModel(Navigation, uowFactory, loadProfileSettingsObjects);
            SelectedLoadProfileSettingsObjects2 = new SelectedLoadProfileSettingsObjectsViewModel(Navigation, uowFactory, loadProfileSettingsObjects);
            SelectedLoadProfileSettingsObjects3 = new SelectedLoadProfileSettingsObjectsViewModel(Navigation, uowFactory, loadProfileSettingsObjects);
            SelectedLoadProfileSettingsObjects4 = new SelectedLoadProfileSettingsObjectsViewModel(Navigation, uowFactory, loadProfileSettingsObjects);
            SelectedLoadProfileSettingsObjects5 = new SelectedLoadProfileSettingsObjectsViewModel(Navigation, uowFactory, loadProfileSettingsObjects);
            SelectedLoadProfileSettingsObjects6 = new SelectedLoadProfileSettingsObjectsViewModel(Navigation, uowFactory, loadProfileSettingsObjects);
            SelectedLoadProfileSettingsObjects7 = new SelectedLoadProfileSettingsObjectsViewModel(Navigation, uowFactory, loadProfileSettingsObjects);
            SelectedLoadProfileSettingsObjects8 = new SelectedLoadProfileSettingsObjectsViewModel(Navigation, uowFactory, loadProfileSettingsObjects);

            _selectedLoadProfileSettingsObjectsConsistency = new SelectedLoadProfileSettingsObjectsConsistency(
                SelectedLoadProfileSettingsObjects1,
                SelectedLoadProfileSettingsObjects2,
                SelectedLoadProfileSettingsObjects3,
                SelectedLoadProfileSettingsObjects4,
                SelectedLoadProfileSettingsObjects5,
                SelectedLoadProfileSettingsObjects6,
                SelectedLoadProfileSettingsObjects7,
                SelectedLoadProfileSettingsObjects8);
        }

        public ITMStage Stage => UnitOfWork.Context.Stage;

        protected override void AddRules()
        {
            base.AddRules();

            Rules.AddValidationRulesForSelectedLoggerPeriod(nameof(SelectedLoggerPeriod), () => SelectedLoggerPeriod,
                Stage.Device.TraceLoadProfilePeriod, () => Stage.Device);

            Rules.AddValidationRulesForSelectedLoadProfileObjectCount(nameof(SelectedLoadProfileObjectCount),
                () => SelectedLoadProfileObjectCount, Stage.Device.LoadProfileObjectCount, () => Stage.Device);
        }

        protected override void OnPropertyChanged(PropertyChangedEventArgs args)
        {
            base.OnPropertyChanged(args);

            if (args.PropertyName == nameof(SelectedLoadProfileObjectCount))
                CheckLoadProfileSettingsObjectsConsistency();
        }

        private void CheckLoadProfileSettingsObjectsConsistency()
        {
            _selectedLoadProfileSettingsObjectsConsistency?.SetIsVisible(SelectedLoadProfileObjectCount?.Value);
        }

        public void Bind()
        {
            ITMDevice device = Stage.Device;

            SelectedLoggerPeriod = LoggerPeriods.FirstOrDefault(x => x.Value == device.TraceLoadProfilePeriod.Value);
            SelectedLoadProfileObjectCount = LoadProfileObjectCounts.FirstOrDefault(x => x.Value == device.LoadProfileObjectCount.Value);
        }

        public override bool HasResults
        {
            get
            {
                var hasResults = base.HasResults
                    || (_selectedLoadProfileSettingsObjectsConsistency?.HasResults() ?? false);
                return hasResults;
            }
        }

        private TrnUIObservableCollection<uint?> _loggerPeriods;
        public TrnUIObservableCollection<uint?> LoggerPeriods
        {
            get => _loggerPeriods;
            set => SetProperty(ref _loggerPeriods, value);
        }

        private TrnUIValue<uint?> _selectedLoggerPeriod;
        public TrnUIValue<uint?> SelectedLoggerPeriod
        {
            get => _selectedLoggerPeriod;
            set => SetProperty(ref _selectedLoggerPeriod, value);
        }

        private TrnUIObservableCollection<uint?> _loadProfileObjectCounts;
        public TrnUIObservableCollection<uint?> LoadProfileObjectCounts
        {
            get => _loadProfileObjectCounts;
            set => SetProperty(ref _loadProfileObjectCounts, value);
        }

        private TrnUIValue<uint?> _selectedLoadProfileObjectCount;
        public TrnUIValue<uint?> SelectedLoadProfileObjectCount
        {
            get => _selectedLoadProfileObjectCount;
            set => SetProperty(ref _selectedLoadProfileObjectCount, value);
        }

        public SelectedLoadProfileSettingsObjectsViewModel SelectedLoadProfileSettingsObjects1 { get; protected set; }
        public SelectedLoadProfileSettingsObjectsViewModel SelectedLoadProfileSettingsObjects2 { get; protected set; }
        public SelectedLoadProfileSettingsObjectsViewModel SelectedLoadProfileSettingsObjects3 { get; protected set; }
        public SelectedLoadProfileSettingsObjectsViewModel SelectedLoadProfileSettingsObjects4 { get; protected set; }
        public SelectedLoadProfileSettingsObjectsViewModel SelectedLoadProfileSettingsObjects5 { get; protected set; }
        public SelectedLoadProfileSettingsObjectsViewModel SelectedLoadProfileSettingsObjects6 { get; protected set; }
        public SelectedLoadProfileSettingsObjectsViewModel SelectedLoadProfileSettingsObjects7 { get; protected set; }
        public SelectedLoadProfileSettingsObjectsViewModel SelectedLoadProfileSettingsObjects8 { get; protected set; }

        protected class SelectedLoadProfileSettingsObjectsConsistency
        {
            private Dictionary<uint, SelectedLoadProfileSettingsObjectsViewModel> _loadProfileSettingsObjects;

            public SelectedLoadProfileSettingsObjectsConsistency(params SelectedLoadProfileSettingsObjectsViewModel[] loadProfileSettingsObjects)
            {
                _loadProfileSettingsObjects = new Dictionary<uint, SelectedLoadProfileSettingsObjectsViewModel>();
                for (uint i = 0; i < loadProfileSettingsObjects.Length; i++)
                {
                    _loadProfileSettingsObjects.Add(i + 1, loadProfileSettingsObjects[i]);
                }
            }

            public void SetIsVisible(uint? selectedLoadProfileObjectCount)
            {
                foreach (var loadProfileSettingsObject in _loadProfileSettingsObjects)
                {
                    loadProfileSettingsObject.Value.IsVisible = loadProfileSettingsObject.Key == selectedLoadProfileObjectCount;
                }
            }

            public bool HasResults()
            {
                return _loadProfileSettingsObjects.Any(x => x.Value.HasResults);
            }
        }

        public TrnTaskDelegateCommand SetDefaultCommand { get; protected set; }
    }

    public class SelectedLoadProfileSettingsObjectsViewModel : TMViewModel<IDeviceUnitOfWork>
    {
        public SelectedLoadProfileSettingsObjectsViewModel(ITrnNavigationService navigationService,
                                                            ITMUnitOfWorkFactory<IDeviceUnitOfWork> uowFactory,
                                                            List<TrnUIValue<string>> loadProfileSettingsObjects)
            : base(navigationService, uowFactory)
        {
            _loadProfileSettingsObjects = new TrnUIObservableCollection<string>();
            loadProfileSettingsObjects.ForEach(x => _loadProfileSettingsObjects.Add(x));

            AddRules();
        }

        protected override void AddRules()
        {
            base.AddRules();

            this.AddValidationRulesForSingleSelectedLoadProfileSettingsObjects(Rules);
        }

        private TrnUIObservableCollection<string> _loadProfileSettingsObjects;
        public TrnUIObservableCollection<string> LoadProfileSettingsObjects
        {
            get => _loadProfileSettingsObjects;
            set => SetProperty(ref _loadProfileSettingsObjects, value);
        }

        private TrnUIValue<string> _selectedLoadProfileSettingsObjects;
        public TrnUIValue<string> SelectedLoadProfileSettingsObjects
        {
            get => _selectedLoadProfileSettingsObjects;
            set
            {
                SetProperty(ref _selectedLoadProfileSettingsObjects, value);
                Validate(nameof(SelectedLoadProfileSettingsObjects));
            }
        }

        private bool _isVisible;
        public bool IsVisible
        {
            get => _isVisible;
            set
            {
                SetProperty(ref _isVisible, value);
                RaisePropertyChanged(nameof(SelectedLoadProfileSettingsObjects));
            }
        }
    }
}
