using TammMobile.Core.Devices;
using TammMobile.Core.Services.Devices;
using TammMobile.Core.UnitsOfWork;
using Terranova.CrossPlatform.Mobile.Core.Data;
using Terranova.CrossPlatform.Mobile.Core.Navigation;

namespace TammMobile.ViewModels.Devices.Gas.Communication
{
    public class GasMonitoringCommunicationDataViewModel : TMViewModel<IDeviceUnitOfWork>
    {
        public GasMonitoringCommunicationDataViewModel(ITrnNavigationService navigationService, ITMUnitOfWorkFactory<IDeviceUnitOfWork> uowFactory)
            : base(navigationService, uowFactory)
        {
        }

        public void SetupValidation(string propertyName, TrnValidationRuleCollection rules)
        {
            AddRules();
        }

        protected override void AddRules()
        {
            base.AddRules();
        }

        public void Bind(ITMDevice device)
        {
            NumberOfActivations = device.NumberOfActivations.Value;
            TotalTimeOfActivity = device.TotalTimeOfActivity.Value;
            NumberOfNetworkRegistrations = device.NumberOfNetworkRegistrations.Value;
            TotalTimeSpentInNetworkRegistration = device.TotalTimeSpentInNetworkRegistration.Value;
            NumberOfSentBytes = device.NumberOfSentBytes.Value;
            NumberOfReceivedBytes = device.NumberOfReceivedBytes.Value;
            NumberOfReceivedFirmwarePacket = device.NumberOfReceivedFirmwarePacket.Value;
            TotalTimeSpentInPaging = device.TotalTimeSpentInPaging.Value;
            TotalTimeSpentInDeepSleep = device.TotalTimeSpentInDeepSleep.Value;
        }

        private uint? _numberOfActivations;
        public uint? NumberOfActivations
        {
            get => _numberOfActivations;
            set
            {
                SetProperty(ref _numberOfActivations, value);
                Validate(nameof(NumberOfActivations));
            }
        }

        private uint? _totalTimeOfActivity;
        public uint? TotalTimeOfActivity
        {
            get => _totalTimeOfActivity;
            set
            {
                SetProperty(ref _totalTimeOfActivity, value);
                Validate(nameof(TotalTimeOfActivity));
            }
        }

        private uint? _numberOfNetworkRegistrations;
        public uint? NumberOfNetworkRegistrations
        {
            get => _numberOfNetworkRegistrations;
            set
            {
                SetProperty(ref _numberOfNetworkRegistrations, value);
                Validate(nameof(NumberOfNetworkRegistrations));
            }
        }

        private uint? _totalTimeSpentInNetworkRegistration;
        public uint? TotalTimeSpentInNetworkRegistration
        {
            get => _totalTimeSpentInNetworkRegistration;
            set
            {
                SetProperty(ref _totalTimeSpentInNetworkRegistration, value);
                Validate(nameof(TotalTimeSpentInNetworkRegistration));
            }
        }

        private uint? _numberOfSentBytes;
        public uint? NumberOfSentBytes
        {
            get => _numberOfSentBytes;
            set
            {
                SetProperty(ref _numberOfSentBytes, value);
                Validate(nameof(NumberOfSentBytes));
            }
        }

        private uint? _numberOfReceivedBytes;
        public uint? NumberOfReceivedBytes
        {
            get => _numberOfReceivedBytes;
            set
            {
                SetProperty(ref _numberOfReceivedBytes, value);
                Validate(nameof(NumberOfReceivedBytes));
            }
        }

        private uint? _numberOfReceivedFirmwarePacket;
        public uint? NumberOfReceivedFirmwarePacket
        {
            get => _numberOfReceivedFirmwarePacket;
            set
            {
                SetProperty(ref _numberOfReceivedFirmwarePacket, value);
                Validate(nameof(NumberOfReceivedFirmwarePacket));
            }
        }

        private uint? _totalTimeSpentInPaging;
        public uint? TotalTimeSpentInPaging
        {
            get => _totalTimeSpentInPaging;
            set
            {
                SetProperty(ref _totalTimeSpentInPaging, value);
                Validate(nameof(TotalTimeSpentInPaging));
            }
        }

        private uint? _totalTimeSpentInDeepSleep;
        public uint? TotalTimeSpentInDeepSleep
        {
            get => _totalTimeSpentInDeepSleep;
            set
            {
                SetProperty(ref _totalTimeSpentInDeepSleep, value);
                Validate(nameof(TotalTimeSpentInDeepSleep));
            }
        }
    }
}
