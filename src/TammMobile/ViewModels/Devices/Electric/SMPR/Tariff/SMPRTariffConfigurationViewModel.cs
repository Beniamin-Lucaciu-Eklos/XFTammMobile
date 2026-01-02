using System;
using System.Globalization;
using System.Linq;
using TammMobile.Core.Data;
using TammMobile.Core.Services.Devices;
using TammMobile.Core.UnitsOfWork;
using TammMobile.Resources;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Mobile.Core.Navigation;
using Terranova.CrossPlatform.Mobile.Core.ViewModels;

namespace TammMobile.ViewModels.Devices.Electric.SMPR.Tariff
{
    public class SMPRTariffConfigurationViewModel : TMViewModel<IDeviceUnitOfWork>
    {
        private readonly DayTariffConfigurationValidator _validator;

        public SMPRTariffConfigurationViewModel(ITrnNavigationService navigationService,
                                                ITMUnitOfWorkFactory<IDeviceUnitOfWork> uowFactory,
                                                DayTariffConfigurationValidator validator)
            : base(navigationService, uowFactory)
        {
            _validator = validator;

            AddRules();
        }

        protected override void AddRules()
        {
            base.AddRules();

            Rules.Add(new TMValidationMandatoryRule(nameof(CodeOrTimeValidation),
                    () => CheckNotNullIfNeeded(() => Code.TryParseAsInt()), "General_MessageSelectionMandatory".GetClientResource()));

            Rules.Add(new TMValidationErrorRule(nameof(CodeOrTimeValidation), () => _validator.IsCodeValid(Code),
                        string.Format("TariffInvalidValueMask".GetClientResource(), string.Join(",", _validator.ValidCodes.Select(x => x.ToString(CultureInfo.InvariantCulture))))));

            Rules.Add(new TMValidationMandatoryRule(nameof(CodeOrTimeValidation),
                    () => CheckNotNullIfNeeded(() => EndTime), "General_MessageSelectionMandatory".GetClientResource()));

            Rules.Add(new TMValidationErrorRule(nameof(CodeOrTimeValidation), () => _validator.IsEndTimeValid(EndTime),
                        string.Format("TariffInvalidMinutesMask".GetClientResource(), string.Join(",", _validator.AllowedEndTimeMinutes.Select(x => x.ToString(CultureInfo.InvariantCulture))))));
        }

        private bool CheckNotNullIfNeeded(Func<object> getValue)
        {
            var isChecked = !_validator.IsMandatory() || getValue() is not null;
            return isChecked;
        }

        public void AddMandatoryRule(Func<bool> rule, string errorMessage)
        {
            Rules.Add(new TMValidationErrorRule(nameof(CodeOrTimeValidation), rule, errorMessage));
        }

        public void ClearContent()
        {
            Code = null;
            EndTime = null;
        }

        public bool IsNull => Code.IsNullOrWhiteSpace() && EndTime is null;

        public override bool Validate()
        {
            bool isValid = base.Validate();

            RaisePropertyChanged(nameof(CanAddConfiguration));
            RaisePropertyChanged(nameof(CanRemoveConfiguration));

            return isValid;
        }

        private string _codeOrTimeValidation;
        public string CodeOrTimeValidation
        {
            get => _codeOrTimeValidation;
            set => SetProperty(ref _codeOrTimeValidation, value);
        }

        private string _code;
        public string Code
        {
            get => _code;
            set
            {
                SetProperty(ref _code, value);
                RaisePropertyChanged(nameof(CodeOrTimeValidation));
                OnDataChanged(new ViewModelDataChangedEventArgs());
            }
        }

        private TimeSpan? _endTime;
        public TimeSpan? EndTime
        {
            get => _endTime;
            set
            {
                TimeSpan? normalizedValue = _validator.NormalizeEndTime(value);
                SetProperty(ref _endTime, normalizedValue);
                RaisePropertyChanged(nameof(CodeOrTimeValidation));
                OnDataChanged(new ViewModelDataChangedEventArgs());
            }
        }

        private bool _isEditable;
        public bool IsEditable
        {
            get => _isEditable;
            set => SetProperty(ref _isEditable, value);
        }

        public bool CanAddConfiguration
        {
            get => _validator.CanAddTariffConfiguration(this);
            set
            {
                RaisePropertyChanged(nameof(CanAddConfiguration));
            }
        }

        public bool CanRemoveConfiguration
        {
            get => _validator.CanRemoveConfiguration(this);
            set
            {
                RaisePropertyChanged(nameof(CanRemoveConfiguration));
            }
        }
    }
}
