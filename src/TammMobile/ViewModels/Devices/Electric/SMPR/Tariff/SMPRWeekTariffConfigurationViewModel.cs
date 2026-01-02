using Microsoft.Extensions.DependencyInjection;
using System.Collections.Generic;
using System.Linq;
using TammMobile.Core.Services.Devices;
using TammMobile.Core.UnitsOfWork;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Mobile.Core.Navigation;
using Terranova.CrossPlatform.Mobile.Core.ViewModels;
using Terranova.Tamm.Abstractions;
using Terranova.Tamm.Abstractions.V1.Commands.Tariff;

namespace TammMobile.ViewModels.Devices.Electric.SMPR.Tariff
{
    public class SMPRWeekTariffConfigurationViewModel : TMViewModel<IDeviceUnitOfWork>
    {
        private readonly Dictionary<MdmTariffDay, SMPRDayTariffConfigurationViewModel> _daysConfigurations = new Dictionary<MdmTariffDay, SMPRDayTariffConfigurationViewModel>();

        public SMPRWeekTariffConfigurationViewModel(ITrnNavigationService navigationService, ITMUnitOfWorkFactory<IDeviceUnitOfWork> uowFactory)
            : base(navigationService, uowFactory)
        {
        }

        protected override void OnInitialize(ITrnNavigationParameters parameters)
        {
            base.OnInitialize(parameters);

            SMPRDayTariffConfigurationViewModel buildViewModel()
            {
                var uowFactory = UnitOfWork.Context.Services.GetRequiredService<ITMUnitOfWorkFactory<IDeviceUnitOfWork>>();
                var vm = new SMPRDayTariffConfigurationViewModel(Navigation, uowFactory, () => AnyDayInserted);
                vm.DataChanged += DayTariffConfiguration_DataChanged;
                return vm;
            }

            _daysConfigurations.Add(MdmTariffDay.Monday, buildViewModel());
            _daysConfigurations.Add(MdmTariffDay.Tuesday, buildViewModel());
            _daysConfigurations.Add(MdmTariffDay.Wednesday, buildViewModel());
            _daysConfigurations.Add(MdmTariffDay.Thursday, buildViewModel());
            _daysConfigurations.Add(MdmTariffDay.Friday, buildViewModel());
            _daysConfigurations.Add(MdmTariffDay.Saturday, buildViewModel());
            _daysConfigurations.Add(MdmTariffDay.Sunday, buildViewModel());
            _daysConfigurations.Add(MdmTariffDay.Holiday, buildViewModel());
        }

        protected override void AddRules()
        {
            base.AddRules();
        }

        public override bool Validate()
        {
            bool isValid = base.Validate();

            _daysConfigurations.Values.Each(x => x.Validate());

            return isValid;
        }

        public void Bind(List<DayTariffConfigurationV1> tariffConfigurations, bool isEditable)
        {
            var mondayTariffConfigurations = tariffConfigurations?.FirstOrDefault(x => x.Day == MdmTariffDay.Monday);
            WorkOrderMondayTariffConfigurations.Bind(mondayTariffConfigurations, isEditable);

            var tuesdayTariffConfigurations = tariffConfigurations?.FirstOrDefault(x => x.Day == MdmTariffDay.Tuesday);
            WorkOrderTuesdayTariffConfigurations.Bind(tuesdayTariffConfigurations, isEditable);

            var wednesdayTariffConfigurations = tariffConfigurations?.FirstOrDefault(x => x.Day == MdmTariffDay.Wednesday);
            WorkOrderWednesdayTariffConfigurations.Bind(wednesdayTariffConfigurations, isEditable);

            var thursdayTariffConfigurations = tariffConfigurations?.FirstOrDefault(x => x.Day == MdmTariffDay.Thursday);
            WorkOrderThursdayTariffConfigurations.Bind(thursdayTariffConfigurations, isEditable);

            var fridayTariffConfigurations = tariffConfigurations?.FirstOrDefault(x => x.Day == MdmTariffDay.Friday);
            WorkOrderFridayTariffConfigurations.Bind(fridayTariffConfigurations, isEditable);

            var saturdayTariffConfigurations = tariffConfigurations?.FirstOrDefault(x => x.Day == MdmTariffDay.Saturday);
            WorkOrderSaturdayTariffConfigurations.Bind(saturdayTariffConfigurations, isEditable);

            var sundayTariffConfigurations = tariffConfigurations?.FirstOrDefault(x => x.Day == MdmTariffDay.Sunday);
            WorkOrderSundayTariffConfigurations.Bind(sundayTariffConfigurations, isEditable);

            var holidayTariffConfigurations = tariffConfigurations?.FirstOrDefault(x => x.Day == MdmTariffDay.Holiday);
            WorkOrderHolidayTariffConfigurations.Bind(holidayTariffConfigurations, isEditable);

            Validate();
        }

        private void DayTariffConfiguration_DataChanged(object sender, ViewModelDataChangedEventArgs e)
        {
            Validate();
        }

        public IReadOnlyDictionary<MdmTariffDay, DayTariffConfigurationV1> GetTariffConfigurationData()
        {
            var outcome = new Dictionary<MdmTariffDay, DayTariffConfigurationV1>();

            if (AnyDayInserted)
            {
                foreach (var dayConfigurations in _daysConfigurations)
                {
                    var dto = new DayTariffConfigurationV1
                    {
                        Day = dayConfigurations.Value.Day,
                        Configurations = dayConfigurations.Value.GetTariffConfigurationData().Configurations
                    };

                    outcome.Add(dayConfigurations.Key, dto);
                }
            }

            return outcome;
        }

        public override bool HasResults => WorkOrderMondayTariffConfigurations.HasResults
                                            || WorkOrderTuesdayTariffConfigurations.HasResults
                                            || WorkOrderWednesdayTariffConfigurations.HasResults
                                            || WorkOrderThursdayTariffConfigurations.HasResults
                                            || WorkOrderFridayTariffConfigurations.HasResults
                                            || WorkOrderSaturdayTariffConfigurations.HasResults
                                            || WorkOrderSundayTariffConfigurations.HasResults;

        public bool AnyDayInserted => _daysConfigurations.Values.Any(x => !x.IsNull);

        public bool AllDaysInserted => _daysConfigurations.Values.All(x => !x.IsNull);

        public SMPRDayTariffConfigurationViewModel WorkOrderMondayTariffConfigurations => _daysConfigurations[MdmTariffDay.Monday];

        public SMPRDayTariffConfigurationViewModel WorkOrderTuesdayTariffConfigurations => _daysConfigurations[MdmTariffDay.Tuesday];

        public SMPRDayTariffConfigurationViewModel WorkOrderWednesdayTariffConfigurations => _daysConfigurations[MdmTariffDay.Wednesday];

        public SMPRDayTariffConfigurationViewModel WorkOrderThursdayTariffConfigurations => _daysConfigurations[MdmTariffDay.Thursday];

        public SMPRDayTariffConfigurationViewModel WorkOrderFridayTariffConfigurations => _daysConfigurations[MdmTariffDay.Friday];

        public SMPRDayTariffConfigurationViewModel WorkOrderSaturdayTariffConfigurations => _daysConfigurations[MdmTariffDay.Saturday];

        public SMPRDayTariffConfigurationViewModel WorkOrderSundayTariffConfigurations => _daysConfigurations[MdmTariffDay.Sunday];

        public SMPRDayTariffConfigurationViewModel WorkOrderHolidayTariffConfigurations => _daysConfigurations[MdmTariffDay.Holiday];
    }
}
