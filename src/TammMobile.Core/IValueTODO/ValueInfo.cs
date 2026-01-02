using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using TammMobile.Core.Devices;
using Terranova.CrossPlatform.Core.Abstractions;

namespace TammMobile.Core
{
    public class ValueInfo<TValue> : ObservableValue<TValue>, IValueInfo<TValue>
    {
        //public WeakActionEventBase<IValueInfoValidationStatus> Validated { get; set; }

        public ValueInfo(IValueInfoValidationContext parent, string propertyName)
            : this(parent, propertyName, true)
        {
        }

        public ValueInfo(IValueInfoValidationContext parent, string propertyName, bool validationEnabled)
            : base(propertyName)
        {
            using (MaskChanges())
            {
                Parent = ValidationContext = parent;

                Initialize();

                ValidationEnabled = validationEnabled;
            }
        }

        public virtual void Initialize()
        {
            //ErrorToolTipPlacementMode = PlacementMode.Left;
            //Validated = new WeakActionEvent<IValueInfoValidationStatus>();
            Invalidate();
        }

        public IValueInfoValidationContext Parent { get; private set; }

        public IValueInfoValidationContext ValidationContext { get; private set; }

        public void SetValidationContext(IValueInfoValidationContext validationContext)
        {
            ValidationContext = validationContext;
        }

        private static readonly ValueInfoPropertyChangedEventArgs ValidationValueArgs = ValueInfoPropertyChangedEventArgs.Create<ValueInfo<TValue>>(x => x.Value, true);
        public override TValue Value
        {
            [DebuggerStepThrough]
            get { return base.Value; }
            set { SetValueCore(value, null, true, DateTime.Now); }
        }

        object IValueInfo.Value
        {
            get { return Value; }
            set { Value = (TValue)value; }
        }

        public UnitMeasure UnitMeasure { get; set; }

        public DateTime? Timestamp { get; set; }

        public override void AcceptChanges()
        {
            base.AcceptChanges();
        }

        private bool _validationEnabled;
        public bool ValidationEnabled
        {
            get { return _validationEnabled; }
            set
            {
                if (_validationEnabled != value)
                {
                    _validationEnabled = value;
                    OnPropertyChanged(() => ValidationEnabled);
                }
            }
        }

        private string _brokenDescription;
        public string BrokenDescription
        {
            get { return _brokenDescription; }
            set
            {
                if (_brokenDescription != value)
                {
                    _brokenDescription = value;
                    OnPropertyChanged(() => BrokenDescription);
                }
            }
        }

        private static readonly ValueInfoPropertyChangedEventArgs ValueExceptionArgs = ValueInfoPropertyChangedEventArgs.Create<ValueInfo<TValue>>(x => x.ValueException);
        private TammDeviceValueException _valueException;
        public virtual TammDeviceValueException ValueException
        {
            get { return _valueException; }
            set
            {
                if (_valueException != value)
                {
                    _valueException = value;
                    OnPropertyChanged(this, ValueExceptionArgs);
                }
            }
        }

        private bool _isValid;
        public virtual bool IsValid
        {
            get { return _isValid; }
            private set
            {
                if (_isValid != value)
                {
                    _isValid = value;
                    OnPropertyChanged(() => IsValid);
                }
            }
        }

        private static readonly ValueInfoPropertyChangedEventArgs IsExpectedArgs = ValueInfoPropertyChangedEventArgs.Create<ValueInfo<TValue>>(x => x.IsExpected);
        private bool _isExpected;
        public virtual bool IsExpected
        {
            get { return _isExpected; }
            set
            {
                if (_isExpected != value)
                {
                    _isExpected = value;
                    OnPropertyChanged(this, IsExpectedArgs);
                }
            }
        }

        public virtual bool IsValidAndExpected { get { return IsValid & IsExpected; } }

        private ValueInfoValidationResult _validationResults;
        public ValueInfoValidationResult ValidationResults
        {
            get { return _validationResults; }
            private set
            {
                if (_validationResults != value)
                {
                    _validationResults = value;
                    OnPropertyChanged(() => ValidationResults);
                }
            }
        }

        private int _maxLength;
        public int MaxLength
        {
            get { return _maxLength; }
            set
            {
                if (_maxLength != value)
                {
                    _maxLength = value;
                    OnPropertyChanged(() => MaxLength);
                }
            }
        }

        private int _minIntValue;
        public int MinIntValue
        {
            get { return _minIntValue; }
            set
            {
                if (_minIntValue != value)
                {
                    _minIntValue = value;
                    OnPropertyChanged(() => MinIntValue);
                }
            }
        }

        private int _maxIntValue;
        public int MaxIntValue
        {
            get { return _maxIntValue; }
            set
            {
                if (_maxIntValue != value)
                {
                    _maxIntValue = value;
                    OnPropertyChanged(() => MaxIntValue);
                }
            }
        }

        private IValueInfoInputType _inputType;
        public IValueInfoInputType InputType
        {
            get { return _inputType; }
            set
            {
                if (_inputType != value)
                {
                    _inputType = value;
                    OnPropertyChanged(() => InputType);
                }
            }
        }

        public void SetValueExceptionIfNeeded(TammDeviceValueException valueException)
        {
            if (valueException is not null)
                SetValueCore(Value, valueException, true, DateTime.Now);
        }

        public void SetValue(TValue value)
        {
            SetValueCore(value, null, true, DateTime.Now);
        }

        public void SetValue(TValue value, TammDeviceValueException valueException)
        {
            SetValueCore(value, valueException, true, DateTime.Now);
        }

        public void SetValue(TValue value, TammDeviceValueException valueException, bool isExpected)
        {
            SetValueCore(value, valueException, isExpected, DateTime.Now);
        }

        protected virtual void SetValueCore(TValue value, TammDeviceValueException valueException, bool isExpected, DateTime? timestamp)
        {
            if (IsChanged
                || ValueException != valueException
                || IsExpected != isExpected
            )
            {
                using (MaskChanges())
                {
                    Timestamp = timestamp;
                    base.Value = value;
                    AcknowledgeValidation(valueException, isExpected);
                }

                OnPropertyChanged(this, ValidationValueArgs);
            }
        }

        protected virtual void AcquireValidation(TammDeviceValueException valueException)
        {
            using (MaskChanges())
            {
                AcknowledgeValidation(valueException, IsExpected);
            }
        }

        private void AcknowledgeValidation(TammDeviceValueException valueException, bool isExpected)
        {
            ValueException = valueException;
            // BrokenDescription = valueException.With(x => x.Message);
            IsExpected = isExpected;

            if (valueException is null)
                ValidationResults = ValueInfoValidationResult.Success;
            else if (valueException is TammWarningDeviceValueException)
                ValidationResults = ValueInfoValidationResult.Warning;
            else
                ValidationResults = ValueInfoValidationResult.Critical;

            IsValid = ValidationResults != ValueInfoValidationResult.Critical;

            ValidationValueArgs.NeedsValidation = IsValid;
        }

        public void Invalidate()
        {
            Invalidate(IValueConstants.DefaultException);
        }

        public void Invalidate(TammDeviceValueException valueException)
        {
            SetValueCore(default(TValue), valueException, false, DateTime.Now);
        }

        protected override void OnPropertyChanged(object sender, ValueInfoPropertyChangedEventArgs e)
        {
            if (!MaskedChanges)
            {
                if (e.PropertyName == ValueArgs.PropertyName
                    || e.PropertyName == ValueExceptionArgs.PropertyName
                    || e.PropertyName == IsExpectedArgs.PropertyName)
                {
                    if (ValidationEnabled)
                    {
                        if (e.NeedsValidation && ValidationContext is not null)
                        {
                            using (MaskChanges())
                            {
                                ValidationContext.Validate(PropertyName, this);
                            }
                        }
                    }

                    base.OnPropertyChanged(this, e);
                    OnValueChanged(this, e);
                }
                else
                {
                    base.OnPropertyChanged(this, e);
                }
            }
        }

        protected override void OnValueChanged(object sender, EventArgs e)
        {
            base.OnValueChanged(sender, e);

            if (ValidationContext is not null)
                ValidationContext.SetAsChanged();
        }

        public IValueInfo Acquire(IValueInfo other)
        {
            if (other is not null && other != this)
            {
                SetValueCore((TValue)other.Value, other.ValueException, other.IsExpected, other.Timestamp);
                UnitMeasure = other.UnitMeasure;
                Timestamp = other.Timestamp;
            }

            return this;
        }

        public IValueInfo<TValue> Acquire(IValueInfo<TValue> other)
        {
            if (other is not null && other != this)
                return Acquire(other, other.IsExpected);

            return this;
        }

        public IValueInfo<TValue> Acquire(IValueInfo<TValue> other, bool isExpectedOverride)
        {
            if (other is not null && other != this)
            {
                SetValueCore(other.Value, other.ValueException, isExpectedOverride, other.Timestamp);
                UnitMeasure = other.UnitMeasure;
            }

            return this;
        }

        public void SetValuesFromRule(IValueInfoRule rule)
        {
            if (rule is not null)
            {
                switch (rule.LastResults)
                {
                    case ValueInfoValidationResult.Critical:
                        AcquireValidation(new TammCriticalDeviceValueException(rule.BrokenDescription));
                        break;

                    case ValueInfoValidationResult.Warning:
                        AcquireValidation(new TammWarningDeviceValueException(rule.BrokenDescription));
                        break;

                    default:
                        AcquireValidation(null);
                        break;
                }
            }
        }

        protected virtual string GetSummaryErrorMessage(IEnumerable<IValueInfoRule> rules)
        {
            string message;

            if (rules.Count() > 0)
            {
                StringBuilder sbMessage = new StringBuilder();
                foreach (IValueInfoRule rule in rules)
                {
                    sbMessage.AppendLine(rule.BrokenDescription);
                }
                message = sbMessage.ToString();
            }
            else
                message = string.Empty;

            return message.Trim();
        }

        public override string ToString()
        {
            return new TrnStringBuilder(base.ToString())
                .Add(nameof(ValueException), ValueException)
                .Add(nameof(IsValid), IsValid)
                .Add(nameof(IsExpected), IsExpected)
                .Add(nameof(ValidationResults), ValidationResults);
        }
    }
}
