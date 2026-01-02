using System;
using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;

namespace Terranova.CrossPlatform.Core.Diagnostics
{
    [ExcludeFromCodeCoverage]
    public class TrnSourceSwitch : SourceSwitch
    {
        private readonly Action _onSwitchSettingChanged;
        private readonly Action _onValueChanged;

        public TrnSourceSwitch(string name)
            : base(name)
        {
        }

        public TrnSourceSwitch(string name, Action onValueChanged)
            : this(name, null, onValueChanged)
        {
        }

        public TrnSourceSwitch(string name, Action onSwitchSettingChanged, Action onValueChanged)
            : base(name)
        {
            _onSwitchSettingChanged = onSwitchSettingChanged;
            _onValueChanged = onValueChanged;
        }

        public TrnSourceSwitch(string displayName, string defaultSwitchValue)
            : base(displayName, defaultSwitchValue)
        {
        }

        public TrnSourceSwitch(string displayName, string defaultSwitchValue,
                                Action onSwitchSettingChanged, Action onValueChanged)
            : base(displayName, defaultSwitchValue)
        {
            _onSwitchSettingChanged = onSwitchSettingChanged;
            _onValueChanged = onValueChanged;
        }

        protected override void OnSwitchSettingChanged()
        {
            base.OnSwitchSettingChanged();

            _onSwitchSettingChanged?.Invoke();
        }

        protected override void OnValueChanged()
        {
            base.OnValueChanged();

            _onValueChanged?.Invoke();
        }
    }

    public class TrnSourceSwitch<TEventType, TSetting> : TrnSourceSwitch where TSetting : struct, IConvertible
    {
        private readonly Type SettingEnumType = typeof(TSetting);

        private TSetting _enumLevel;

        public TrnSourceSwitch(string name)
            : base(name)
        {
        }

        public new TSetting Level
        {
            get => _enumLevel;
            set
            {
                _enumLevel = value;
                SwitchSetting = Convert.ToInt32(_enumLevel);
            }
        }

        public bool ShouldTrace(TEventType eventType)
        {
            int eventTypeValue = Convert.ToInt32(eventType);
            return (eventTypeValue & SwitchSetting) != 0;
        }

        protected override void OnValueChanged()
        {
            Level = (TSetting)Enum.Parse(SettingEnumType, Value);
        }
    }
}
