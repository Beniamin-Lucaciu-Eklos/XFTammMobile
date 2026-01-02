using System;
using System.ComponentModel;
using System.Linq;
using TammMobile.Core;
using TammMobile.Core.Devices;
using TammMobile.Core.Services.Devices;
using TammMobile.Core.UIHelpers;
using TammMobile.Core.UnitsOfWork;
using TammMobile.Resources;
using Terranova.CrossPlatform.Mobile.Core.Data;
using Terranova.CrossPlatform.Mobile.Core.Navigation;
using Terranova.CrossPlatform.Mobile.Core.ViewModels;
using Terranova.CrossPlatform.Mobile.Core.Views;

namespace TammMobile.ViewModels.Devices.Gas.WakeUp;

public class PushSchedulerExecutionTimeViewModel : TMViewModel<IDeviceUnitOfWork>
{
    private IDeviceValue<PushSchedulerExecutionTime> _originalValue;

    public PushSchedulerExecutionTimeViewModel(ITrnNavigationService navigationService,
                                                ITMUnitOfWorkFactory<IDeviceUnitOfWork> uowFactory,
                                                string scheduleEnabledHeader)
        : base(navigationService, uowFactory)
    {
        _scheduleEnabledHeader = scheduleEnabledHeader;
        Initialize();
    }

    public void SetupValidation(string propertyName, TrnValidationRuleCollection rules)
    {
        AddRules();

        rules.Add(new TrnValidationRule($"{propertyName}_{nameof(PushSchedulerExecutionTimeViewModel)}_{nameof(SelectedDayOfMonth)}",
            () => ApplyValidationForProperty(nameof(SelectedDayOfMonth))));
        rules.Add(new TrnValidationRule($"{propertyName}_{nameof(PushSchedulerExecutionTimeViewModel)}_{nameof(SelectedDayOfWeek)}",
            () => ApplyValidationForProperty(nameof(SelectedDayOfWeek))));
        rules.Add(new TrnValidationRule($"{propertyName}_{nameof(PushSchedulerExecutionTimeViewModel)}_{nameof(AwakeningTime1)}",
            () => ApplyValidationForProperty(nameof(AwakeningTime1))));
    }

    private void Initialize()
    {
        _originalValue = new TMDeviceValue<PushSchedulerExecutionTime>("DevicePushSchedulerExecutionTime");
        _originalValue.Value = new PushSchedulerExecutionTime();

        LoadDemographicsData();

        RaisePropertyChanged(nameof(ScheduleEnabledHeader));
    }

    protected override void AddRules()
    {
        base.AddRules();

        Rules.AddValidationRulesForSchedulePushSettings(this, nameof(SelectedDayOfMonth), _originalValue, () => IsRulesSupported);
        Rules.AddValidationRulesForSchedulePushSettings(this, nameof(SelectedDayOfWeek), _originalValue, () => IsRulesSupported);
        Rules.AddValidationRulesForSchedulePushSettings(this, nameof(AwakeningTime1), _originalValue, () => IsRulesSupported);
    }

    private int GetPositionForMandatoryRule(string validationPropertyName)
    {
        return validationPropertyName switch
        {
            nameof(SelectedDayOfMonth) => 0,
            nameof(SelectedDayOfWeek) => 2,
            nameof(AwakeningTime1) => 4,
            _ => throw new ArgumentOutOfRangeException(nameof(validationPropertyName), $"Not expected validationPropertyName: {validationPropertyName}"),
        };
    }

    private TrnValidationResult ApplyValidationForProperty(string validationPropertyName)
    {
        return Rules?[GetPositionForMandatoryRule(validationPropertyName)]?.Apply();
    }

    private void LoadDemographicsData()
    {
        YearEntries = ItemsSourceHelper.UIPushSchedulerSettingsYears();
        MonthNames = ItemsSourceHelper.UIPushSchedulerSettingsMonthNames();
        DaysInMonth = ItemsSourceHelper.UIPushSchedulerSettingsDaysInMonth();
        DayOfWeekNames = ItemsSourceHelper.UIPushSchedulerSettingsDayOfWeekNames();
    }

    public void Bind(IValueInfo<PushSchedulerExecutionTime> deviceValue)
    {
        _originalValue.Acquire(deviceValue);

        BindSelectedYear(_originalValue.Value?.Year);
        SelectedMonthName = MonthNames.FirstOrDefault(x => x.Value == _originalValue.Value?.Month);
        SelectedDayOfMonth = DaysInMonth.FirstOrDefault(x => x.Value == _originalValue.Value?.DayOfMonth);
        SelectedDayOfWeek = DayOfWeekNames.FirstOrDefault(x => x.Value == _originalValue.Value?.DayOfWeek);

        AwakeningTime1 = _originalValue.Value?.AwakeningTime;

        var isPushChedulerExecutionTimeValid = _originalValue.Value?.IsValid() ?? false;
        IsScheduleEnabled = isPushChedulerExecutionTimeValid;

        Validate();
    }

    private void BindSelectedYear(uint? selectedYear)
    {
        SelectedYear = YearEntries.FirstOrDefault(x => x.Value == selectedYear);

        if (SelectedYear?.Value is null && selectedYear is not null)
        {
            string otherYear = string.Format("OtherYearFormat".GetClientResource(), selectedYear);

            YearEntries.Add(new TrnUIValue<uint?>(selectedYear, otherYear));

            SelectedYear = YearEntries.LastOrDefault();
        }
    }

    public PushSchedulerExecutionTime GetValueIfEnabled()
    {
        if (IsScheduleEnabled)
        {
            PushSchedulerExecutionTime value = new PushSchedulerExecutionTime();
            value.Year = 0;
            value.Month = 0;
            value.DayOfMonth = SelectedDayOfMonth?.Value;
            value.DayOfWeek = SelectedDayOfWeek?.Value;
            value.AwakeningTime = AwakeningTime1.Value;

            return value;
        }
        else
            return null;
    }

    protected override void OnPropertyChanged(PropertyChangedEventArgs args)
    {
        base.OnPropertyChanged(args);

        OnDataChanged(new ViewModelDataChangedEventArgs());
    }

    private bool _isRulesSupported;
    public bool IsRulesSupported
    {
        get => _isRulesSupported;
        set
        {
            SetProperty(ref _isRulesSupported, value);
            Validate();
        }
    }

    private string _scheduleEnabledHeader;
    public string ScheduleEnabledHeader
    {
        get => _scheduleEnabledHeader;
        set
        {
            SetProperty(ref _scheduleEnabledHeader, value);
        }
    }

    // TMBL [PUSH]
    private bool _isScheduleEnabled;
    public bool IsScheduleEnabled
    {
        get => _isScheduleEnabled;
        set
        {
            SetProperty(ref _isScheduleEnabled, value);
            Validate();
        }
    }

    private TrnUIObservableCollection<uint?> _yearEntries;
    public TrnUIObservableCollection<uint?> YearEntries
    {
        get => _yearEntries;
        set => SetProperty(ref _yearEntries, value);
    }

    private TrnUIValue<uint?> _selectedYear;
    public TrnUIValue<uint?> SelectedYear
    {
        get => _selectedYear;
        set
        {
            SetProperty(ref _selectedYear, value);
            Validate(nameof(SelectedYear));
        }
    }

    private TrnUIObservableCollection<uint?> _monthNames;
    public TrnUIObservableCollection<uint?> MonthNames
    {
        get => _monthNames;
        set => SetProperty(ref _monthNames, value);
    }

    private TrnUIValue<uint?> _selectedMonthName;
    public TrnUIValue<uint?> SelectedMonthName
    {
        get => _selectedMonthName;
        set
        {
            SetProperty(ref _selectedMonthName, value);
            Validate(nameof(SelectedMonthName));
        }
    }

    private TrnUIObservableCollection<uint?> _daysInMonth;
    public TrnUIObservableCollection<uint?> DaysInMonth
    {
        get => _daysInMonth;
        set => SetProperty(ref _daysInMonth, value);
    }

    private TrnUIValue<uint?> _selectedDayOfMonth;
    public TrnUIValue<uint?> SelectedDayOfMonth
    {
        get => _selectedDayOfMonth;
        set
        {
            SetProperty(ref _selectedDayOfMonth, value);
            Validate(nameof(SelectedDayOfMonth));
        }
    }

    private TrnUIObservableCollection<uint?> _dayOfWeekNames;
    public TrnUIObservableCollection<uint?> DayOfWeekNames
    {
        get => _dayOfWeekNames;
        set => SetProperty(ref _dayOfWeekNames, value);
    }

    private TrnUIValue<uint?> _selectedDayOfWeek;
    public TrnUIValue<uint?> SelectedDayOfWeek
    {
        get => _selectedDayOfWeek;
        set
        {
            SetProperty(ref _selectedDayOfWeek, value);
            Validate(nameof(SelectedDayOfWeek));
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
}
