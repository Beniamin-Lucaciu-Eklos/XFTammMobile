using System;
using System.Globalization;
using TammMobile.App;
using TammMobile.Core;
using TammMobile.Core.Devices;
using TammMobile.Resources;
using Terranova.CrossPlatform.Mobile.MVVM.Mvvm;
using Xamarin.Forms;
using ClientResources = TammMobile.Resources.ResourcesHelper;

namespace TammMobile.ViewModels.Devices
{
    public abstract class DeviceBindableBase : BindableBase
    {
        private string _header;
        public string Header { get => _header; set => SetProperty(ref _header, value); }

        private string _description;
        public string Description { get => _description; set => SetProperty(ref _description, value); }

        private Color _foreground;
        public Color Foreground { get => _foreground; set => SetProperty(ref _foreground, value); }

        private Color _background;
        public Color Background { get => _background; set => SetProperty(ref _background, value); }

        private bool _isVisible = true;
        public bool IsVisible { get => _isVisible; set => SetProperty(ref _isVisible, value); }

        protected Color WarningColor => (Color)TMApplication.Current.Resources[Terranova.CrossPlatform.Mobile.Core.ResourceDictionaries.Colors.ValidationStatusWarningColorKey];
        protected Color ErrorColor => (Color)TMApplication.Current.Resources[Terranova.CrossPlatform.Mobile.Core.ResourceDictionaries.Colors.ValidationStatusErrorColorKey];
        protected Color ReadOnlyColor => (Color)TMApplication.Current.Resources[Terranova.CrossPlatform.Mobile.Core.ResourceDictionaries.Colors.ReadOnlyColorKey];
        protected Color OkColor => (Color)TMApplication.Current.Resources[Terranova.CrossPlatform.Mobile.Core.ResourceDictionaries.Colors.ValidationStatusOkColorKey];

        public abstract void Update();
    }

    public abstract class DeviceBehaviorBase : DeviceBindableBase
    {
        public DeviceBehaviorBase(IValueInfo property)
            : base()
        {
            Property = property;
        }

        public IValueInfo Property { get; protected set; }
    }

    public abstract class DeviceBehavior<T> : DeviceBehaviorBase
    {
        public DeviceBehavior(IValueInfo<T> property)
            : base(property)
        {
            Property = property;
        }

        public new IValueInfo<T> Property { get; protected set; }
    }

    public class DeviceModelDefaultBehavior : DeviceBehavior<string>
    {
        public DeviceModelDefaultBehavior(IValueInfo<string> model)
            : base(model)

        {
        }

        public override void Update()
        {
            if (!Property.IsValid)
            {
                Background = Color.Yellow;
                Foreground = Color.Black;
            }
            else if (!Property.IsExpected)
            {
                Background = WarningColor;
                Foreground = Color.Black;
            }
            else if (Property.IsExpected)
            {
                Background = ReadOnlyColor;
                Foreground = Color.Black;
            }
            else
            {
                Background = ErrorColor;
                Foreground = Color.White;
            }
        }
    }

    public class DeviceDefaultBehavior : DeviceBehaviorBase
    {
        public DeviceDefaultBehavior(IValueInfo property)
            : base(property)
        {
        }

        public override void Update()
        {
            if (!Property.IsValid)
            {
                Background = Color.Yellow;
                Foreground = Color.Black;
            }
            else if (!Property.IsExpected)
            {
                Background = WarningColor;
                Foreground = Color.Black;
            }
            else if (Property.IsExpected)
            {
                Background = ReadOnlyColor;
                Foreground = Color.Black;
            }
            else
            {
                Background = ErrorColor;
                Foreground = Color.White;
            }
        }
    }

    public class RedOrGreenBehavior : DeviceBehavior<bool>
    {
        internal RedOrGreenBehavior(IValueInfo<bool> property)
            : base(property)
        {
        }

        public override void Update()
        {
            if (Property.IsValid)
            {
                if (PropertyValue)
                {
                    Background = OkColor;
                    Foreground = Color.Black;
                }
                else
                {
                    Background = ErrorColor;
                    Foreground = Color.White;
                }
            }
            else
            {
                Background = ReadOnlyColor;
                Foreground = Color.Black;
            }
        }

        protected virtual bool PropertyValue { get { return Property.Value; } }
    }

    public class GreenOrRedBehavior : RedOrGreenBehavior
    {
        internal GreenOrRedBehavior(IValueInfo<bool> property)
            : base(property)
        {
        }

        protected override bool PropertyValue { get { return !Property.Value; } }
    }

    public class DeviceStatusBehavior : DeviceBehavior<DeviceStatus>
    {
        public DeviceStatusBehavior(IValueInfo<DeviceStatus> property) : base(property) { }

        public override void Update()
        {
            Description = Property.IsValid ? ClientResources.GetLocalizedDBDescription(Property.Value) : null;

            if (Property.IsValid)
            {
                switch (Property.Value)
                {
                    case DeviceStatus.Normal:
                        Background = OkColor;
                        Foreground = Color.Black;
                        break;

                    case DeviceStatus.Maintenance:
                        Background = ReadOnlyColor;
                        Foreground = Color.Black;
                        break;

                    case DeviceStatus.NotConfigured:
                    case DeviceStatus.InError:
                        Background = ErrorColor;
                        Foreground = Color.White;
                        break;

                    default:
                        Background = Color.Yellow;
                        Foreground = Color.Black;
                        break;
                }
            }
            else
            {
                Background = Color.Yellow;
                Foreground = Color.Black;
            }
        }
    }

    public class ValveOutputStateBehavior : DeviceBehavior<bool>
    {
        public ValveOutputStateBehavior(IValueInfo<bool> property) : base(property) { }

        public override void Update()
        {
            Color backColor;
            Color errorColor = ErrorColor;

            if (!Property.IsValid)
                backColor = Color.Yellow;
            else if (Property.Value)
                backColor = ReadOnlyColor;
            else
            {
                backColor = errorColor;
            }

            Foreground = backColor == errorColor ? Color.White : Color.Black;
            Background = backColor;
        }
    }

    public class ValveControlStateBehavior : DeviceBehavior<ValveControlStateValue?>
    {
        internal ValveControlStateBehavior(IValueInfo<ValveControlStateValue?> property) : base(property) { }

        public override void Update()
        {
            Color backColor;
            Color errorColor = ErrorColor;

            if (!Property.IsValid)
                backColor = Color.Yellow;
            else if (Property.Value == ValveControlStateValue.Connected || Property.Value == ValveControlStateValue.ReadyForReconnection)
                backColor = ReadOnlyColor;
            else
                backColor = errorColor;

            Foreground = backColor == errorColor ? Color.White : Color.Black;
            Background = backColor;
        }
    }

    public class ValveLastClosureCauseBehavior : DeviceBehavior<DLMSValveClosureCauseFiorentiniSSMIcon250LTECodes>
    {
        private IDeviceValue<bool> _valveState;
        internal ValveLastClosureCauseBehavior(IValueInfo<DLMSValveClosureCauseFiorentiniSSMIcon250LTECodes> property,
            IDeviceValue<bool> valveState) : base(property)
        {
            _valveState = valveState;
        }

        public override void Update()
        {
            if (Property.IsValid)
            {
                bool isValveClosed = _valveState.IsValid ? !_valveState.Value : true;
                Background = ErrorColor;
                Foreground = Color.White;
                IsVisible = isValveClosed;
            }
            else
            {
                IsVisible = false;
            }
        }
    }

    public class CurrentDiagnosticsFlagBehavior : DeviceBehavior<bool>
    {
        internal CurrentDiagnosticsFlagBehavior(IValueInfo<bool> property) : base(property) { }

        public override void Update()
        {
            if (Property.IsValid && Property.Value)
            {
                Background = ErrorColor;
                Foreground = Color.White;
                IsVisible = true;
            }
            else
            {
                IsVisible = false;
            }
        }
    }

    public class CurrentDiagnosticsIssuePresenceBehavior : DeviceBehavior<bool>
    {
        internal CurrentDiagnosticsIssuePresenceBehavior(IValueInfo<bool> property) : base(property) { }

        public override void Update()
        {
            if (Property.IsValid)
            {
                if (Property.Value)
                {
                    Background = OkColor;
                    Foreground = Color.Black;
                    IsVisible = true;
                }
                else
                {
                    IsVisible = false;
                }
            }
            else
            {
                Background = Color.Yellow;
                Foreground = Color.Black;
                IsVisible = true;
            }
        }
    }

    public class SACCommunicationEnabledBehavior : DeviceBehavior<bool>
    {
        internal SACCommunicationEnabledBehavior(IValueInfo<bool> property) : base(property) { }

        public override void Update()
        {
            Color backColor;
            Color errorColor = ErrorColor;
            string description = "";

            if (!Property.IsValid)
            {
                backColor = Color.Yellow;
            }
            else if (Property.Value)
            {
                description = "SACCommunicationEnabled".GetClientResource();
                backColor = ReadOnlyColor;
            }
            else
            {
                description = "SACCommunicationDisabled".GetClientResource();
                backColor = errorColor;
            }

            Description = description;
            Foreground = backColor == errorColor ? Color.White : Color.Black;
            Background = backColor;
        }
    }

    public class DeviceLocalTimeBehavior : DeviceBehavior<DateTime?>
    {
        public DeviceLocalTimeBehavior(IValueInfo<DateTime?> property)
            : base(property)
        {
        }

        public override void Update()
        {
            if (!Property.IsValid)
            {
                Background = Color.Yellow;
                Foreground = Color.Black;
            }
            else if (!Property.IsExpected)
            {
                Background = WarningColor;
                Foreground = Color.Black;
            }
            else if (Property.IsExpected)
            {
                Background = ReadOnlyColor;
                Foreground = Color.Black;
            }
            else
            {
                Background = ErrorColor;
                Foreground = Color.White;
            }
        }
    }

    public class RemoteCommunicationActivationDateBehavior : DeviceLocalTimeBehavior
    {
        public RemoteCommunicationActivationDateBehavior(IValueInfo<DateTime?> property)
            : base(property)
        {
        }

        public override void Update()
        {
            base.Update();

            if (!Property.IsExpected)
            {
                Background = ReadOnlyColor;
            }
        }
    }

    public class GSMSignaldBmBehavior : DeviceBehavior<string>
    {
        public GSMSignaldBmBehavior(IValueInfo<string> property) : base(property) { }

        public override void Update()
        {
            if (Property.IsValid)
            {
                short gsmSignal = Convert.ToInt16(Property.Value, CultureInfo.CurrentCulture);
                if (gsmSignal >= -73)
                {
                    Background = OkColor;
                    Foreground = Color.Black;
                }
                else if (gsmSignal < -73 && gsmSignal >= -87)
                {
                    Background = Color.Orange;
                    Foreground = Color.Black;
                }
                else if (gsmSignal < -87)
                {
                    Background = ErrorColor;
                    Foreground = Color.Black;
                }
                else
                {
                    Background = ReadOnlyColor;
                    Foreground = Color.Black;
                }
            }
            else
            {
                Background = Color.Yellow;
                Foreground = Color.Black;
            }
        }
    }

    public class LogBookEntriesInUseBehavior : DeviceBehavior<uint?>
    {
        public LogBookEntriesInUseBehavior(IValueInfo<uint?> property) : base(property) { }

        public override void Update()
        {
            Description = string.Empty;
            Background = ReadOnlyColor;
            Foreground = Color.Black;
        }

        public void Update(uint defaultModelLogbookProfileEntriesMaxCount, IDeviceValue<uint> deviceValue, IDeviceValue<uint> profileDeviceValue, bool isFullIgnored = false)
        {
            Update();

            if (deviceValue.IsValid)
            {
                var maxLogbookEntries = profileDeviceValue is not null && profileDeviceValue.IsValid
                    ? profileDeviceValue.Value : defaultModelLogbookProfileEntriesMaxCount;

                Description = $"{deviceValue.Value}/{maxLogbookEntries}";

                bool isFull = deviceValue.IsValid ? deviceValue.Value >= maxLogbookEntries : false;
                isFull = isFullIgnored ? false : isFull;
                Background = isFull ? ErrorColor : ReadOnlyColor;
            }

            Property.SetValue(deviceValue.Value, deviceValue.ValueException);
        }
    }
}
