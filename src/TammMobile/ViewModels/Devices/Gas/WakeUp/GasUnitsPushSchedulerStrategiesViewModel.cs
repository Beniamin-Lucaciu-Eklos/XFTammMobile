using System;
using TammMobile.Core;
using TammMobile.Core.Devices;
using TammMobile.Core.Services.Devices;
using TammMobile.Core.UnitsOfWork;
using TammMobile.Resources;
using Terranova.CrossPlatform.Mobile.Core.Data;
using Terranova.CrossPlatform.Mobile.Core.Navigation;
using Terranova.CrossPlatform.Mobile.Core.ViewModels;

namespace TammMobile.ViewModels.Devices.Gas.WakeUp
{
    public class GasUnitsPushSchedulerStrategiesViewModel : TMViewModel<IDeviceUnitOfWork>
    {
        private IValueInfo<TimeSpan?> _deviceValueRandomisationStartInterval;

        public GasUnitsPushSchedulerStrategiesViewModel(ITrnNavigationService navigationService, ITMUnitOfWorkFactory<IDeviceUnitOfWork> uowFactory)
            : base(navigationService, uowFactory)
        {
            IsSupported = new TMDeviceValue<bool>("IsSupported");
            IsSupported.ValueChanged += IsSupported_ValueChanged;
            PushScheduler1ExecutionTime = new PushSchedulerExecutionTimeViewModel(navigationService, uowFactory, "PushSchedulerWindow1".GetClientResource());
            PushScheduler1ExecutionTime.DataChanged += PushSchedulerExecutionTime_DataChanged;
            PushScheduler2ExecutionTime = new PushSchedulerExecutionTimeViewModel(navigationService, uowFactory, "PushSchedulerWindow2".GetClientResource());
            PushScheduler2ExecutionTime.DataChanged += PushSchedulerExecutionTime_DataChanged;
            PushScheduler3ExecutionTime = new PushSchedulerExecutionTimeViewModel(navigationService, uowFactory, "PushSchedulerWindow3".GetClientResource());
            PushScheduler3ExecutionTime.DataChanged += PushSchedulerExecutionTime_DataChanged;
            PushScheduler4ExecutionTime = new PushSchedulerExecutionTimeViewModel(navigationService, uowFactory, "PushSchedulerWindow4".GetClientResource());
            PushScheduler4ExecutionTime.DataChanged += PushSchedulerExecutionTime_DataChanged;

            _deviceValueRandomisationStartInterval = new TMDeviceValue<TimeSpan?>("DeviceValueRandomisationStartInterval");
        }

        public void SetupValidation(string propertyName, TrnValidationRuleCollection rules, bool isSupported)
        {
            AddRules();
            rules.Add(new TrnValidationRule(propertyName, () => Rules?[0]?.Apply()));

            PushScheduler1ExecutionTime.SetupValidation($"{propertyName}_{nameof(PushScheduler1ExecutionTime)}", rules);
            PushScheduler2ExecutionTime.SetupValidation($"{propertyName}_{nameof(PushScheduler2ExecutionTime)}", rules);
            PushScheduler3ExecutionTime.SetupValidation($"{propertyName}_{nameof(PushScheduler3ExecutionTime)}", rules);
            PushScheduler4ExecutionTime.SetupValidation($"{propertyName}_{nameof(PushScheduler4ExecutionTime)}", rules);

            IsSupported.Value = isSupported;
        }

        private void IsSupported_ValueChanged(object sender, EventArgs e)
        {
            EnableDisableRules();
        }

        private void EnableDisableRules()
        {
            PushScheduler1ExecutionTime.IsRulesSupported = IsSupported.Value;
            PushScheduler2ExecutionTime.IsRulesSupported = IsSupported.Value;
            PushScheduler3ExecutionTime.IsRulesSupported = IsSupported.Value;
            PushScheduler4ExecutionTime.IsRulesSupported = IsSupported.Value;
        }

        private void PushSchedulerExecutionTime_DataChanged(object sender, ViewModelDataChangedEventArgs e)
        {
            if (!MaskedChanges)
                EnableDisableControls();
        }

        private void EnableDisableControls()
        {
            RandomAwakeningWindowEnabled = GetRandomAwakeningWindowEnabled();
        }

        protected override void AddRules()
        {
            base.AddRules();

            Rules.AddValidationRulesForTimeSpan(nameof(RandomisationStartInterval),
                () => RandomisationStartInterval, _deviceValueRandomisationStartInterval, IsSupported);
        }

        public override bool HasResults => PushScheduler1ExecutionTime.HasResults
            || PushScheduler2ExecutionTime.HasResults
            || PushScheduler3ExecutionTime.HasResults
            || PushScheduler4ExecutionTime.HasResults
            || HasResults;

        public void Bind(IDeviceValue<PushSchedulerExecutionTime> pushScheduler1Setting,
            IDeviceValue<PushSchedulerExecutionTime> pushScheduler2Setting,
            IDeviceValue<PushSchedulerExecutionTime> pushScheduler3Setting,
            IDeviceValue<PushSchedulerExecutionTime> pushScheduler4Setting,
            IDeviceValue<TimeSpan?> randomAwakeningTime)
        {
            try
            {
                using (MaskChanges())
                {
                    _deviceValueRandomisationStartInterval.Acquire(randomAwakeningTime);

                    PushScheduler1ExecutionTime.Bind(pushScheduler1Setting);

                    PushScheduler2ExecutionTime.Bind(pushScheduler2Setting);

                    PushScheduler3ExecutionTime.Bind(pushScheduler3Setting);

                    PushScheduler4ExecutionTime.Bind(pushScheduler4Setting);

                    RandomisationStartInterval = randomAwakeningTime.Value;

                    RandomAwakeningWindowEnabled = GetRandomAwakeningWindowEnabled();

                    EnableDisableControls();
                }

                Validate();
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        private bool GetRandomAwakeningWindowEnabled()
        {
            return PushScheduler1ExecutionTime.IsScheduleEnabled
                    || PushScheduler2ExecutionTime.IsScheduleEnabled
                    || PushScheduler3ExecutionTime.IsScheduleEnabled
                    || PushScheduler4ExecutionTime.IsScheduleEnabled;
        }

        public IValueInfo<bool> IsSupported { get; protected set; }

        public PushSchedulerExecutionTimeViewModel PushScheduler1ExecutionTime { get; protected set; }

        public PushSchedulerExecutionTimeViewModel PushScheduler2ExecutionTime { get; protected set; }

        public PushSchedulerExecutionTimeViewModel PushScheduler3ExecutionTime { get; protected set; }

        public PushSchedulerExecutionTimeViewModel PushScheduler4ExecutionTime { get; protected set; }

        private TimeSpan? _randomisationStartInterval;
        public TimeSpan? RandomisationStartInterval
        {
            get => _randomisationStartInterval;
            set
            {
                SetProperty(ref _randomisationStartInterval, value);
                Validate(nameof(RandomisationStartInterval));
            }
        }

        private bool _randomAwakeningWindowEnabled;
        public bool RandomAwakeningWindowEnabled
        {
            get => _randomAwakeningWindowEnabled;
            set
            {
                SetProperty(ref _randomAwakeningWindowEnabled, value);
                Validate(nameof(RandomAwakeningWindowEnabled));
            }
        }
    }
}
