using System;
using System.Collections.Generic;
using TammMobile.Core.Devices;
using TammMobile.Core.Services.Devices;
using TammMobile.Core.UnitsOfWork;
using TammMobile.ViewModels.Activities;
using Terranova.CrossPlatform.Mobile.Core.Data;
using Terranova.CrossPlatform.Mobile.Core.Navigation;

namespace TammMobile.ViewModels.Devices.Gas.WakeUp
{
    public class GasWakeUpsViewModel : TMViewModel<IDeviceUnitOfWork>
    {
        private DeviceActivityBaseViewModel _context;
        public GasWakeUpsViewModel(ITrnNavigationService navigationService,
                                    ITMUnitOfWorkFactory<IDeviceUnitOfWork> uowFactory,
                                    DeviceActivityBaseViewModel context)
            : base(navigationService, uowFactory)
        {
            _context = context;
            Initialize();
        }

        private void Initialize()
        {
            AwakeningTimes = new List<TimeSpan?> { AwakeningTime1, AwakeningTime2, AwakeningTime3, AwakeningTime4 };
        }

        public void SetupValidation(string propertyName, TrnValidationRuleCollection rules)
        {
            AddRules();

            rules.Add(new TrnValidationRule(propertyName, () => Rules?[0]?.Apply()));
        }

        protected override void AddRules()
        {
            base.AddRules();

            Rules.AddMandatoryRuleForWakeUp1(nameof(AwakeningTime1), () => AwakeningTime1, () => _context.Device);

            Rules.AddMismatchRuleForWakeUp(nameof(AwakeningTime1),
                UIDeviceRules.IsWakeUp1Supported(_context.Device.Model), _context.Device.AwakeningTime1, () => AwakeningTime1);

            Rules.AddMismatchRuleForWakeUp(nameof(AwakeningTime2),
                UIDeviceRules.IsWakeUp2Supported(_context.Device.Model), _context.Device.AwakeningTime2, () => AwakeningTime2);

            Rules.AddMismatchRuleForWakeUp(nameof(AwakeningTime3),
                UIDeviceRules.IsWakeUp3Supported(_context.Device.Model), _context.Device.AwakeningTime3, () => AwakeningTime3);

            Rules.AddMismatchRuleForWakeUp(nameof(AwakeningTime4),
              UIDeviceRules.IsWakeUp4Supported(_context.Device.Model), _context.Device.AwakeningTime4, () => AwakeningTime4);
        }

        public void OnSetupActivityForWriting(IDeviceValues valuesForWriting)
        {
            ReorderAwakeningTimes(AwakeningTimes);

            valuesForWriting.AwakeningTime1.SetValue(null);
            valuesForWriting.AwakeningTime2.SetValue(null);
            valuesForWriting.AwakeningTime3.SetValue(null);
            valuesForWriting.AwakeningTime4.SetValue(null);

            if (UIDeviceRules.IsWakeUp1Supported(_context.Stage.Device.Model))
                valuesForWriting.AwakeningTime1.Value = AwakeningTime1;

            if (UIDeviceRules.IsWakeUp2Supported(_context.Stage.Device.Model))
                valuesForWriting.AwakeningTime2.Value = AwakeningTime2;

            if (UIDeviceRules.IsWakeUp3Supported(_context.Stage.Device.Model))
                valuesForWriting.AwakeningTime3.Value = AwakeningTime3;

            if (UIDeviceRules.IsWakeUp4Supported(_context.Stage.Device.Model))
                valuesForWriting.AwakeningTime4.Value = AwakeningTime4;
        }

        private void ReorderAwakeningTimes(List<TimeSpan?> awakeningTimes)
        {
            List<TimeSpan?> reorderedTimes = new List<TimeSpan?>();

            foreach (var time in awakeningTimes)
            {
                if (time is not null)
                    reorderedTimes.Add(time);
            }

            for (int i = 0; i < reorderedTimes.Count; i++)
            {
                awakeningTimes[i] = reorderedTimes[i];
            }

            for (int i = reorderedTimes.Count; i < awakeningTimes.Count; i++)
            {
                awakeningTimes[i] = null;
            }
        }

        private TimeSpan? _awakeningTime1;
        public TimeSpan? AwakeningTime1
        {
            get => _awakeningTime1;
            set
            {
                SetProperty(ref _awakeningTime1, value);
                Validate(nameof(AwakeningTime1));
            }
        }

        private TimeSpan? _awakeningTime2;
        public TimeSpan? AwakeningTime2
        {
            get => _awakeningTime2;
            set
            {
                SetProperty(ref _awakeningTime2, value);
                Validate(nameof(AwakeningTime2));
            }
        }

        private TimeSpan? _awakeningTime3;
        public TimeSpan? AwakeningTime3
        {
            get => _awakeningTime3;
            set
            {
                SetProperty(ref _awakeningTime3, value);
                Validate(nameof(AwakeningTime3));
            }
        }

        private TimeSpan? _awakeningTime4;
        public TimeSpan? AwakeningTime4
        {
            get => _awakeningTime4;
            set
            {
                SetProperty(ref _awakeningTime4, value);
                Validate(nameof(AwakeningTime4));
            }
        }

        public List<TimeSpan?> AwakeningTimes { get; protected set; }

        public void NotifyValidation()
        {
            Validate();
        }
    }
}
