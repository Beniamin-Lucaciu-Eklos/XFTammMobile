using TammMobile.Core.Devices;
using TammMobile.Core.Services.Devices;
using TammMobile.Core.UnitsOfWork;
using Terranova.CrossPlatform.Mobile.Core.Data;
using Terranova.CrossPlatform.Mobile.Core.Navigation;

namespace TammMobile.ViewModels.Devices.Gas
{
    public class GasCommunicationPriorityBandsSetupViewModel : TMViewModel<IDeviceUnitOfWork>
    {
        public GasCommunicationPriorityBandsSetupViewModel(ITrnNavigationService navigationService, ITMUnitOfWorkFactory<IDeviceUnitOfWork> uowFactory)
            : base(navigationService, uowFactory)
        {
            Initialize();
        }

        private void Initialize()
        {
        }

        public void SetupValidation(string propertyName, TrnValidationRuleCollection rules, bool isSupported)
        {
            AddRules();

            //TMBL [CR_EMANUELE] adding this rules crash validation...
            //rules.Add(new TrnValidationRule(propertyName, () => Rules?[0]?.Apply()));
        }

        protected override void AddRules()
        {
            base.AddRules();
        }

        public void Bind(ITMDevice device)
        {
            SetCommunicationBandCatMLte01 = device.SetCommunicationBandCatMLte01.Value;
            SetCommunicationBandCatMLte02 = device.SetCommunicationBandCatMLte02.Value;
            SetCommunicationBandCatMLte03 = device.SetCommunicationBandCatMLte03.Value;
            SetCommunicationBandCatMLte04 = device.SetCommunicationBandCatMLte04.Value;
            SetCommunicationBandCatMLte05 = device.SetCommunicationBandCatMLte05.Value;
            SetCommunicationBandCatMLte08 = device.SetCommunicationBandCatMLte08.Value;
            SetCommunicationBandCatMLte12 = device.SetCommunicationBandCatMLte12.Value;
            SetCommunicationBandCatMLte13 = device.SetCommunicationBandCatMLte13.Value;
            SetCommunicationBandCatMLte18 = device.SetCommunicationBandCatMLte18.Value;
            SetCommunicationBandCatMLte19 = device.SetCommunicationBandCatMLte19.Value;
            SetCommunicationBandCatMLte20 = device.SetCommunicationBandCatMLte20.Value;
            SetCommunicationBandCatMLte25 = device.SetCommunicationBandCatMLte25.Value;
            SetCommunicationBandCatMLte26 = device.SetCommunicationBandCatMLte26.Value;
            SetCommunicationBandCatMLte27 = device.SetCommunicationBandCatMLte27.Value;
            SetCommunicationBandCatMLte28 = device.SetCommunicationBandCatMLte28.Value;
            SetCommunicationBandCatMLte31 = device.SetCommunicationBandCatMLte31.Value;
            SetCommunicationBandCatMLte66 = device.SetCommunicationBandCatMLte66.Value;
            SetCommunicationBandCatMLte72 = device.SetCommunicationBandCatMLte72.Value;
            SetCommunicationBandCatMLte73 = device.SetCommunicationBandCatMLte73.Value;
            SetCommunicationBandCatMLte85 = device.SetCommunicationBandCatMLte85.Value;

            SetCommunicationBandNBIoTLte01 = device.SetCommunicationBandNBIoTLte01.Value;
            SetCommunicationBandNBIoTLte02 = device.SetCommunicationBandNBIoTLte02.Value;
            SetCommunicationBandNBIoTLte03 = device.SetCommunicationBandNBIoTLte03.Value;
            SetCommunicationBandNBIoTLte04 = device.SetCommunicationBandNBIoTLte04.Value;
            SetCommunicationBandNBIoTLte05 = device.SetCommunicationBandNBIoTLte05.Value;
            SetCommunicationBandNBIoTLte08 = device.SetCommunicationBandNBIoTLte08.Value;
            SetCommunicationBandNBIoTLte12 = device.SetCommunicationBandNBIoTLte12.Value;
            SetCommunicationBandNBIoTLte13 = device.SetCommunicationBandNBIoTLte13.Value;
            SetCommunicationBandNBIoTLte18 = device.SetCommunicationBandNBIoTLte18.Value;
            SetCommunicationBandNBIoTLte19 = device.SetCommunicationBandNBIoTLte19.Value;
            SetCommunicationBandNBIoTLte20 = device.SetCommunicationBandNBIoTLte20.Value;
            SetCommunicationBandNBIoTLte25 = device.SetCommunicationBandNBIoTLte25.Value;
            SetCommunicationBandNBIoTLte28 = device.SetCommunicationBandNBIoTLte28.Value;
            SetCommunicationBandNBIoTLte31 = device.SetCommunicationBandNBIoTLte31.Value;
            SetCommunicationBandNBIoTLte66 = device.SetCommunicationBandNBIoTLte66.Value;
            SetCommunicationBandNBIoTLte73 = device.SetCommunicationBandNBIoTLte71.Value;
            SetCommunicationBandNBIoTLte73 = device.SetCommunicationBandNBIoTLte72.Value;
            SetCommunicationBandNBIoTLte73 = device.SetCommunicationBandNBIoTLte73.Value;
            SetCommunicationBandNBIoTLte85 = device.SetCommunicationBandNBIoTLte85.Value;

            Validate();
        }

        public void OnSetupActivityForWriting(IDeviceValues valuesForWriting)
        {
            valuesForWriting.SetCommunicationBandCatMLte01.SetValue(SetCommunicationBandCatMLte01);
            valuesForWriting.SetCommunicationBandCatMLte02.SetValue(SetCommunicationBandCatMLte02);
            valuesForWriting.SetCommunicationBandCatMLte03.SetValue(SetCommunicationBandCatMLte03);
            valuesForWriting.SetCommunicationBandCatMLte04.SetValue(SetCommunicationBandCatMLte04);
            valuesForWriting.SetCommunicationBandCatMLte05.SetValue(SetCommunicationBandCatMLte05);
            valuesForWriting.SetCommunicationBandCatMLte08.SetValue(SetCommunicationBandCatMLte08);
            valuesForWriting.SetCommunicationBandCatMLte12.SetValue(SetCommunicationBandCatMLte12);
            valuesForWriting.SetCommunicationBandCatMLte13.SetValue(SetCommunicationBandCatMLte13);
            valuesForWriting.SetCommunicationBandCatMLte18.SetValue(SetCommunicationBandCatMLte18);
            valuesForWriting.SetCommunicationBandCatMLte19.SetValue(SetCommunicationBandCatMLte19);
            valuesForWriting.SetCommunicationBandCatMLte20.SetValue(SetCommunicationBandCatMLte20);
            valuesForWriting.SetCommunicationBandCatMLte25.SetValue(SetCommunicationBandCatMLte25);
            valuesForWriting.SetCommunicationBandCatMLte26.SetValue(SetCommunicationBandCatMLte26);
            valuesForWriting.SetCommunicationBandCatMLte27.SetValue(SetCommunicationBandCatMLte27);
            valuesForWriting.SetCommunicationBandCatMLte28.SetValue(SetCommunicationBandCatMLte28);
            valuesForWriting.SetCommunicationBandCatMLte31.SetValue(SetCommunicationBandCatMLte31);
            valuesForWriting.SetCommunicationBandCatMLte66.SetValue(SetCommunicationBandCatMLte66);
            valuesForWriting.SetCommunicationBandCatMLte72.SetValue(SetCommunicationBandCatMLte72);
            valuesForWriting.SetCommunicationBandCatMLte73.SetValue(SetCommunicationBandCatMLte73);
            valuesForWriting.SetCommunicationBandCatMLte85.SetValue(SetCommunicationBandCatMLte85);

            valuesForWriting.SetCommunicationBandNBIoTLte01.SetValue(SetCommunicationBandNBIoTLte01);
            valuesForWriting.SetCommunicationBandNBIoTLte02.SetValue(SetCommunicationBandNBIoTLte02);
            valuesForWriting.SetCommunicationBandNBIoTLte03.SetValue(SetCommunicationBandNBIoTLte03);
            valuesForWriting.SetCommunicationBandNBIoTLte04.SetValue(SetCommunicationBandNBIoTLte04);
            valuesForWriting.SetCommunicationBandNBIoTLte05.SetValue(SetCommunicationBandNBIoTLte05);
            valuesForWriting.SetCommunicationBandNBIoTLte08.SetValue(SetCommunicationBandNBIoTLte08);
            valuesForWriting.SetCommunicationBandNBIoTLte12.SetValue(SetCommunicationBandNBIoTLte12);
            valuesForWriting.SetCommunicationBandNBIoTLte13.SetValue(SetCommunicationBandNBIoTLte13);
            valuesForWriting.SetCommunicationBandNBIoTLte18.SetValue(SetCommunicationBandNBIoTLte18);
            valuesForWriting.SetCommunicationBandNBIoTLte19.SetValue(SetCommunicationBandNBIoTLte19);
            valuesForWriting.SetCommunicationBandNBIoTLte20.SetValue(SetCommunicationBandNBIoTLte20);
            valuesForWriting.SetCommunicationBandNBIoTLte25.SetValue(SetCommunicationBandNBIoTLte25);
            valuesForWriting.SetCommunicationBandNBIoTLte28.SetValue(SetCommunicationBandNBIoTLte28);
            valuesForWriting.SetCommunicationBandNBIoTLte31.SetValue(SetCommunicationBandNBIoTLte31);
            valuesForWriting.SetCommunicationBandNBIoTLte66.SetValue(SetCommunicationBandNBIoTLte66);
            valuesForWriting.SetCommunicationBandNBIoTLte71.SetValue(SetCommunicationBandNBIoTLte71);
            valuesForWriting.SetCommunicationBandNBIoTLte72.SetValue(SetCommunicationBandNBIoTLte72);
            valuesForWriting.SetCommunicationBandNBIoTLte73.SetValue(SetCommunicationBandNBIoTLte73);
            valuesForWriting.SetCommunicationBandNBIoTLte85.SetValue(SetCommunicationBandNBIoTLte85);
        }

        private bool _setCommunicationBandCatMLte01;
        public bool SetCommunicationBandCatMLte01
        {
            get => _setCommunicationBandCatMLte01;
            set
            {
                SetProperty(ref _setCommunicationBandCatMLte01, value);
                Validate(nameof(SetCommunicationBandCatMLte01));
            }
        }

        private bool _setCommunicationBandCatMLte02;
        public bool SetCommunicationBandCatMLte02
        {
            get => _setCommunicationBandCatMLte02;
            set
            {
                SetProperty(ref _setCommunicationBandCatMLte02, value);
                Validate(nameof(SetCommunicationBandCatMLte02));
            }
        }

        private bool _setCommunicationBandCatMLte03;
        public bool SetCommunicationBandCatMLte03
        {
            get => _setCommunicationBandCatMLte03;
            set
            {
                SetProperty(ref _setCommunicationBandCatMLte03, value);
                Validate(nameof(SetCommunicationBandCatMLte03));
            }
        }

        private bool _setCommunicationBandCatMLte04;
        public bool SetCommunicationBandCatMLte04
        {
            get => _setCommunicationBandCatMLte04;
            set
            {
                SetProperty(ref _setCommunicationBandCatMLte04, value);
                Validate(nameof(SetCommunicationBandCatMLte04));
            }
        }

        private bool _setCommunicationBandCatMLte05;
        public bool SetCommunicationBandCatMLte05
        {
            get => _setCommunicationBandCatMLte05;
            set
            {
                SetProperty(ref _setCommunicationBandCatMLte05, value);
                Validate(nameof(SetCommunicationBandCatMLte05));
            }
        }

        private bool _setCommunicationBandCatMLte08;
        public bool SetCommunicationBandCatMLte08
        {
            get => _setCommunicationBandCatMLte08;
            set
            {
                SetProperty(ref _setCommunicationBandCatMLte08, value);
                Validate(nameof(SetCommunicationBandCatMLte08));
            }
        }

        private bool _setCommunicationBandCatMLte12;
        public bool SetCommunicationBandCatMLte12
        {
            get => _setCommunicationBandCatMLte12;
            set
            {
                SetProperty(ref _setCommunicationBandCatMLte12, value);
                Validate(nameof(SetCommunicationBandCatMLte12));
            }
        }

        private bool _setCommunicationBandCatMLte13;
        public bool SetCommunicationBandCatMLte13
        {
            get => _setCommunicationBandCatMLte13;
            set
            {
                SetProperty(ref _setCommunicationBandCatMLte13, value);
                Validate(nameof(SetCommunicationBandCatMLte13));
            }
        }

        private bool _setCommunicationBandCatMLte18;
        public bool SetCommunicationBandCatMLte18
        {
            get => _setCommunicationBandCatMLte18;
            set
            {
                SetProperty(ref _setCommunicationBandCatMLte18, value);
                Validate(nameof(SetCommunicationBandCatMLte18));
            }
        }

        private bool _setCommunicationBandCatMLte19;
        public bool SetCommunicationBandCatMLte19
        {
            get => _setCommunicationBandCatMLte19;
            set
            {
                SetProperty(ref _setCommunicationBandCatMLte19, value);
                Validate(nameof(SetCommunicationBandCatMLte19));
            }
        }

        private bool _setCommunicationBandCatMLte20;
        public bool SetCommunicationBandCatMLte20
        {
            get => _setCommunicationBandCatMLte20;
            set
            {
                SetProperty(ref _setCommunicationBandCatMLte20, value);
                Validate(nameof(SetCommunicationBandCatMLte20));
            }
        }

        private bool _setCommunicationBandCatMLte25;
        public bool SetCommunicationBandCatMLte25
        {
            get => _setCommunicationBandCatMLte25;
            set
            {
                SetProperty(ref _setCommunicationBandCatMLte25, value);
                Validate(nameof(SetCommunicationBandCatMLte25));
            }
        }

        private bool _setCommunicationBandCatMLte26;
        public bool SetCommunicationBandCatMLte26
        {
            get => _setCommunicationBandCatMLte26;
            set
            {
                SetProperty(ref _setCommunicationBandCatMLte26, value);
                Validate(nameof(SetCommunicationBandCatMLte26));
            }
        }

        private bool _setCommunicationBandCatMLte27;
        public bool SetCommunicationBandCatMLte27
        {
            get => _setCommunicationBandCatMLte27;
            set
            {
                SetProperty(ref _setCommunicationBandCatMLte27, value);
                Validate(nameof(SetCommunicationBandCatMLte27));
            }
        }

        private bool _setCommunicationBandCatMLte28;
        public bool SetCommunicationBandCatMLte28
        {
            get => _setCommunicationBandCatMLte28;
            set
            {
                SetProperty(ref _setCommunicationBandCatMLte28, value);
                Validate(nameof(SetCommunicationBandCatMLte28));
            }
        }

        private bool _setCommunicationBandCatMLte31;
        public bool SetCommunicationBandCatMLte31
        {
            get => _setCommunicationBandCatMLte31;
            set
            {
                SetProperty(ref _setCommunicationBandCatMLte31, value);
                Validate(nameof(SetCommunicationBandCatMLte31));
            }
        }

        private bool _setCommunicationBandCatMLte66;
        public bool SetCommunicationBandCatMLte66
        {
            get => _setCommunicationBandCatMLte66;
            set
            {
                SetProperty(ref _setCommunicationBandCatMLte66, value);
                Validate(nameof(SetCommunicationBandCatMLte66));
            }
        }

        private bool _setCommunicationBandCatMLte72;
        public bool SetCommunicationBandCatMLte72
        {
            get => _setCommunicationBandCatMLte72;
            set
            {
                SetProperty(ref _setCommunicationBandCatMLte72, value);
                Validate(nameof(SetCommunicationBandCatMLte72));
            }
        }

        private bool _setCommunicationBandCatMLte73;
        public bool SetCommunicationBandCatMLte73
        {
            get => _setCommunicationBandCatMLte73;
            set
            {
                SetProperty(ref _setCommunicationBandCatMLte73, value);
                Validate(nameof(SetCommunicationBandCatMLte73));
            }
        }

        private bool _setCommunicationBandCatMLte85;
        public bool SetCommunicationBandCatMLte85
        {
            get => _setCommunicationBandCatMLte85;
            set
            {
                SetProperty(ref _setCommunicationBandCatMLte85, value);
                Validate(nameof(SetCommunicationBandCatMLte85));
            }
        }

        private bool _setCommunicationBandNBIoTLte01;
        public bool SetCommunicationBandNBIoTLte01
        {
            get => _setCommunicationBandNBIoTLte01;
            set
            {
                SetProperty(ref _setCommunicationBandNBIoTLte01, value);
                Validate(nameof(SetCommunicationBandNBIoTLte01));
            }
        }

        private bool _setCommunicationBandNBIoTLte02;
        public bool SetCommunicationBandNBIoTLte02
        {
            get => _setCommunicationBandNBIoTLte02;
            set
            {
                SetProperty(ref _setCommunicationBandNBIoTLte02, value);
                Validate(nameof(SetCommunicationBandNBIoTLte02));
            }
        }

        private bool _setCommunicationBandNBIoTLte03;
        public bool SetCommunicationBandNBIoTLte03
        {
            get => _setCommunicationBandNBIoTLte03;
            set
            {
                SetProperty(ref _setCommunicationBandNBIoTLte03, value);
                Validate(nameof(SetCommunicationBandNBIoTLte03));
            }
        }

        private bool _setCommunicationBandNBIoTLte04;
        public bool SetCommunicationBandNBIoTLte04
        {
            get => _setCommunicationBandNBIoTLte04;
            set
            {
                SetProperty(ref _setCommunicationBandNBIoTLte04, value);
                Validate(nameof(SetCommunicationBandNBIoTLte04));
            }
        }

        private bool _setCommunicationBandNBIoTLte05;
        public bool SetCommunicationBandNBIoTLte05
        {
            get => _setCommunicationBandNBIoTLte05;
            set
            {
                SetProperty(ref _setCommunicationBandNBIoTLte05, value);
                Validate(nameof(SetCommunicationBandNBIoTLte05));
            }
        }

        private bool _setCommunicationBandNBIoTLte08;
        public bool SetCommunicationBandNBIoTLte08
        {
            get => _setCommunicationBandNBIoTLte08;
            set
            {
                SetProperty(ref _setCommunicationBandNBIoTLte08, value);
                Validate(nameof(SetCommunicationBandNBIoTLte08));
            }
        }

        private bool _setCommunicationBandNBIoTLte12;
        public bool SetCommunicationBandNBIoTLte12
        {
            get => _setCommunicationBandNBIoTLte12;
            set
            {
                SetProperty(ref _setCommunicationBandNBIoTLte12, value);
                Validate(nameof(SetCommunicationBandNBIoTLte12));
            }
        }

        private bool _setCommunicationBandNBIoTLte13;
        public bool SetCommunicationBandNBIoTLte13
        {
            get => _setCommunicationBandNBIoTLte13;
            set
            {
                SetProperty(ref _setCommunicationBandNBIoTLte13, value);
                Validate(nameof(SetCommunicationBandNBIoTLte13));
            }
        }

        private bool _setCommunicationBandNBIoTLte18;
        public bool SetCommunicationBandNBIoTLte18
        {
            get => _setCommunicationBandNBIoTLte18;
            set
            {
                SetProperty(ref _setCommunicationBandNBIoTLte18, value);
                Validate(nameof(SetCommunicationBandNBIoTLte18));
            }
        }

        private bool _setCommunicationBandNBIoTLte19;
        public bool SetCommunicationBandNBIoTLte19
        {
            get => _setCommunicationBandNBIoTLte19;
            set
            {
                SetProperty(ref _setCommunicationBandNBIoTLte19, value);
                Validate(nameof(SetCommunicationBandNBIoTLte19));
            }
        }

        private bool _setCommunicationBandNBIoTLte20;
        public bool SetCommunicationBandNBIoTLte20
        {
            get => _setCommunicationBandNBIoTLte20;
            set
            {
                SetProperty(ref _setCommunicationBandNBIoTLte20, value);
                Validate(nameof(SetCommunicationBandNBIoTLte20));
            }
        }

        private bool _setCommunicationBandNBIoTLte25;
        public bool SetCommunicationBandNBIoTLte25
        {
            get => _setCommunicationBandNBIoTLte25;
            set
            {
                SetProperty(ref _setCommunicationBandNBIoTLte25, value);
                Validate(nameof(SetCommunicationBandNBIoTLte25));
            }
        }

        private bool _setCommunicationBandNBIoTLte28;
        public bool SetCommunicationBandNBIoTLte28
        {
            get => _setCommunicationBandNBIoTLte28;
            set
            {
                SetProperty(ref _setCommunicationBandNBIoTLte28, value);
                Validate(nameof(SetCommunicationBandNBIoTLte28));
            }
        }

        private bool _setCommunicationBandNBIoTLte31;
        public bool SetCommunicationBandNBIoTLte31
        {
            get => _setCommunicationBandNBIoTLte31;
            set
            {
                SetProperty(ref _setCommunicationBandNBIoTLte31, value);
                Validate(nameof(SetCommunicationBandNBIoTLte31));
            }
        }

        private bool _setCommunicationBandNBIoTLte66;
        public bool SetCommunicationBandNBIoTLte66
        {
            get => _setCommunicationBandNBIoTLte66;
            set
            {
                SetProperty(ref _setCommunicationBandNBIoTLte66, value);
                Validate(nameof(SetCommunicationBandNBIoTLte66));
            }
        }

        private bool _setCommunicationBandNBIoTLte71;
        public bool SetCommunicationBandNBIoTLte71
        {
            get => _setCommunicationBandNBIoTLte71;
            set
            {
                SetProperty(ref _setCommunicationBandNBIoTLte71, value);
                Validate(nameof(SetCommunicationBandNBIoTLte71));
            }
        }

        private bool _setCommunicationBandNBIoTLte72;
        public bool SetCommunicationBandNBIoTLte72
        {
            get => _setCommunicationBandNBIoTLte72;
            set
            {
                SetProperty(ref _setCommunicationBandNBIoTLte72, value);
                Validate(nameof(SetCommunicationBandNBIoTLte72));
            }
        }

        private bool _setCommunicationBandNBIoTLte73;
        public bool SetCommunicationBandNBIoTLte73
        {
            get => _setCommunicationBandNBIoTLte73;
            set
            {
                SetProperty(ref _setCommunicationBandNBIoTLte73, value);
                Validate(nameof(SetCommunicationBandNBIoTLte73));
            }
        }

        private bool _setCommunicationBandNBIoTLte85;
        public bool SetCommunicationBandNBIoTLte85
        {
            get => _setCommunicationBandNBIoTLte85;
            set
            {
                SetProperty(ref _setCommunicationBandNBIoTLte85, value);
                Validate(nameof(SetCommunicationBandNBIoTLte85));
            }
        }
    }
}
