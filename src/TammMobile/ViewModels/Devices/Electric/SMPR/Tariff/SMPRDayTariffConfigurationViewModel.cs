using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;
using TammMobile.Core.Services.Devices;
using TammMobile.Core.UnitsOfWork;
using TammMobile.Resources;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Mobile.Core.Commands;
using Terranova.CrossPlatform.Mobile.Core.Navigation;
using Terranova.CrossPlatform.Mobile.Core.ViewModels;
using Terranova.Tamm.Abstractions;
using Terranova.Tamm.Abstractions.V1.Commands.Tariff;

namespace TammMobile.ViewModels.Devices.Electric.SMPR.Tariff
{
    public class SMPRDayTariffConfigurationViewModel : TMViewModel<IDeviceUnitOfWork>
    {
        private readonly DayTariffConfigurationValidator _validator;

        public SMPRDayTariffConfigurationViewModel(ITrnNavigationService navigationService,
                                                    ITMUnitOfWorkFactory<IDeviceUnitOfWork> uowFactory,
                                                    Func<bool> isMandatory)
            : base(navigationService, uowFactory)
        {
            TariffConfigurations = new ObservableCollection<SMPRTariffConfigurationViewModel>();

            _validator = new DayTariffConfigurationValidator(TariffConfigurations, isMandatory);

            AddTariffConfigurationCommand = new TrnTaskDelegateCommand(ExecuteAddTariffConfigurationCommandAsync);
            RemoveTariffConfigurationCommand = new TrnTaskDelegateCommand<SMPRTariffConfigurationViewModel>(ExecuteRemoveTariffConfigurationCommandAsync);
        }

        private bool ObservesMidnightRule(SMPRTariffConfigurationViewModel vm)
        {
            bool observes = true;

            if (!vm.IsNull)
            {
                var lastItem = TariffConfigurations.LastOrDefault();

                observes = vm != lastItem || vm.IsNull || vm.EndTime == TimeSpan.Zero;
            }

            return observes;
        }

        private static readonly TimeSpan ComparableMidnight = TimeSpan.FromHours(24).Add(TimeSpan.FromSeconds(1));

        private bool ObservesOverlapRule(SMPRTariffConfigurationViewModel vm)
        {
            bool observes = true;

            if (!vm.IsNull)
            {
                TimeSpan? endtime;

                if (vm.EndTime == TimeSpan.Zero)
                {
                    endtime = ComparableMidnight;
                }
                else
                {
                    endtime = vm.EndTime.HHmmOnly();
                }

                var position = TariffConfigurations.IndexOf(vm);

                var tariffConfigurations = new List<SMPRTariffConfigurationViewModel>();

                for (int i = 1; i < position; i++)
                {
                    if (TariffConfigurations.Any(x =>
                                                    x != TariffConfigurations[i]
                                                    && TariffConfigurations[i].EndTime.HHmmOnly() > endtime))
                    {
                        observes = false;
                        break;
                    }
                }
            }

            return observes;
        }

        private void TariffConfiguration_DataChanged(object sender, ViewModelDataChangedEventArgs e)
        {
            OnDataChanged(e);
        }

        //TMBL 0 Tariff Bind
        public void Bind(DayTariffConfigurationV1 dayTariffConfiguration, bool isEditable)
        {
            IsEditable = isEditable;
            Day = dayTariffConfiguration?.Day;

            var dayTariffConfigurations = dayTariffConfiguration?.Configurations ?? new List<TariffConfigurationV1>();
            if (dayTariffConfigurations.Count == 0 && isEditable)
                dayTariffConfigurations.Add(new TariffConfigurationV1());

            try
            {
                dayTariffConfigurations = dayTariffConfigurations.GetOrderedConfigurations(TariffConfigurationV1.DefaultMdmTariffMidnight);

                foreach (var tariffConfiguration in dayTariffConfigurations)
                {
                    AddTariffConfiguration(tariffConfiguration);
                }

                Validate();
            }
            catch (Exception ex)
            {
                _ = ex;
                throw;
            }
        }

        public override bool Validate()
        {
            bool isValid = base.Validate();

            TariffConfigurations.Each(x => isValid &= x.Validate());

            return isValid;
        }

        public DayTariffConfigurationV1 GetTariffConfigurationData()
        {
            if (IsNull)
            {
                return null;
            }

            var dayTariffConfiguration = new DayTariffConfigurationV1
            {
                Day = Day,
                Configurations = new List<TariffConfigurationV1>()
            };

            foreach (var tariffViewModel in TariffConfigurations)
            {
                var tariffConfiguration = new TariffConfigurationV1
                {
                    Code = tariffViewModel.Code,
                    EndTime = tariffViewModel.EndTime
                };

                dayTariffConfiguration.Configurations.Add(tariffConfiguration);
            }

            return dayTariffConfiguration;
        }

        private async Task ExecuteAddTariffConfigurationCommandAsync()
        {
            try
            {
                await StartInvokeOnMainThreadAsync(() =>
                {
                    AddTariffConfiguration(new TariffConfigurationV1());
                    Validate();
                });
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                await Navigation.ShowErrorAsync(ex);
            }
        }

        private void AddTariffConfiguration(TariffConfigurationV1 tariffConfiguration)
        {
            if (_validator.CanAddTariffConfiguration())
            {
                var uowFactory = UnitOfWork.Context.Services.GetRequiredService<ITMUnitOfWorkFactory<IDeviceUnitOfWork>>();
                var vm = new SMPRTariffConfigurationViewModel(Navigation, uowFactory, _validator);

                using (vm.MaskChanges())
                {
                    vm.Code = tariffConfiguration.Code;
                    vm.EndTime = tariffConfiguration.EndTime;
                    vm.IsEditable = IsEditable;

                    vm.AddMandatoryRule(() => ObservesMidnightRule(vm), "LastTariffMustBeUntilMidnight".GetClientResource());

                    vm.AddMandatoryRule(() => ObservesOverlapRule(vm), "TariffOverlapsAnother".GetClientResource());

                    vm.DataChanged += TariffConfiguration_DataChanged;
                }

                TariffConfigurations.Add(vm);
            }
        }

        private async Task ExecuteRemoveTariffConfigurationCommandAsync(SMPRTariffConfigurationViewModel tariffConfiguration)
        {
            try
            {
                await StartInvokeOnMainThreadAsync(() =>
                {
                    RemoveTariffConfiguration(tariffConfiguration);
                    Validate();
                });
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                await Navigation.ShowErrorAsync(ex);
            }
        }

        private void RemoveTariffConfiguration(SMPRTariffConfigurationViewModel tariffConfiguration)
        {
            bool hasOneTariffConfigurationItem = TariffConfigurations.Count == 1;

            if (hasOneTariffConfigurationItem)
            {
                tariffConfiguration.ClearContent();
            }
            else
            {
                TariffConfigurations.Remove(tariffConfiguration);
            }
        }

        public bool IsNull => TariffConfigurations.All(x => x.IsNull);

        public override bool HasResults => TariffConfigurations.Any(x => x.HasResults);

        private bool _isEditable;
        public bool IsEditable
        {
            get => _isEditable;
            set => SetProperty(ref _isEditable, value);
        }

        public MdmTariffDay? Day { get; set; }

        public ObservableCollection<SMPRTariffConfigurationViewModel> _tariffConfigurations;
        public ObservableCollection<SMPRTariffConfigurationViewModel> TariffConfigurations
        {
            get => _tariffConfigurations;
            set => SetProperty(ref _tariffConfigurations, value);
        }

        public TrnTaskDelegateCommand AddTariffConfigurationCommand { get; protected set; }
        public TrnTaskDelegateCommand<SMPRTariffConfigurationViewModel> RemoveTariffConfigurationCommand { get; protected set; }
    }
}