using System;
using TammMobile.Core.Services.Devices;
using TammMobile.Core.UnitsOfWork;
using Terranova.CrossPlatform.Mobile.Core.Navigation;

namespace TammMobile.ViewModels.Devices.Electric.GME
{
    public class GMESwitchDateTimeRangeViewModel : TMViewModel<IDeviceUnitOfWork>
    {
        public event EventHandler OnToggleChanged;

        public GMESwitchDateTimeRangeViewModel(ITrnNavigationService navigationService,
                                                ITMUnitOfWorkFactory<IDeviceUnitOfWork> uowFactory,
                                                string name)
            : base(navigationService, uowFactory)
        {
            Name = name;
        }

        protected override void AddRules()
        {
            base.AddRules();

            Rules.AddValidationForSwitchDateTimeRange(this);
        }

        protected override void OnInitialize(ITrnNavigationParameters parameters)
        {
            base.OnInitialize(parameters);

            Validate();
        }

        public void Bind(bool isToggled, DateTime? startDateTime, DateTime? endDateTime)
        {
            IsToggled = isToggled;
            StartDateTime = startDateTime;
            EndDateTime = endDateTime;

            Validate();
        }

        private bool _isToggled;
        public bool IsToggled
        {
            get => _isToggled;
            set
            {
                SetProperty(ref _isToggled, value);
                Validate(nameof(StartDateTime));
                Validate(nameof(EndDateTime));
                OnToggleChanged?.Invoke(this, EventArgs.Empty);
            }
        }

        private DateTime? _startDateTime;
        public DateTime? StartDateTime
        {
            get => _startDateTime;
            set
            {
                SetProperty(ref _startDateTime, value);
                RaisePropertyChanged(nameof(StartDateTime));
                Validate(nameof(EndDateTime));
            }
        }

        private DateTime? _endDateTime;
        public DateTime? EndDateTime
        {
            get => _endDateTime;
            set
            {
                SetProperty(ref _endDateTime, value);
                RaisePropertyChanged(nameof(EndDateTime));
                Validate(nameof(EndDateTime));
            }
        }

        public string Name { get; }

        public override string ToString() => Name;
    }
}
