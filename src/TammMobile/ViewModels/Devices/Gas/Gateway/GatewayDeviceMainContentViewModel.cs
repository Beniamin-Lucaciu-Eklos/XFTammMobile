using System.Threading.Tasks;
using TammMobile.Core.Devices;
using TammMobile.Core.Diagnostics;
using TammMobile.Core.Services.Devices;
using TammMobile.Core.UnitsOfWork;
using Terranova.CrossPlatform.Core.Abstractions.Messaging;
using Terranova.CrossPlatform.Mobile.Core.Messaging;
using Terranova.CrossPlatform.Mobile.Core.Navigation;

namespace TammMobile.ViewModels.Devices.Gas.Gateway
{
    public class GatewayDeviceMainContentViewModel : DeviceMainContentViewModel
    {
        public GatewayDeviceMainContentViewModel(ITrnNavigationService navigationService, ITMUnitOfWorkFactory<IDeviceUnitOfWork> uowFactory)
            : base(navigationService, uowFactory)
        {
        }

        protected override void OnInitialize(ITrnNavigationParameters parameters)
        {
            base.OnInitialize(parameters);

            NotEnrolledDetectedList = new LogBookEntriesInUseBehavior(new TMDeviceValue<uint?>(nameof(NotEnrolledDetectedList)));
            EnrolledDetectedList = new LogBookEntriesInUseBehavior(new TMDeviceValue<uint?>(nameof(EnrolledDetectedList)));
            WhiteList = new LogBookEntriesInUseBehavior(new TMDeviceValue<uint?>(nameof(WhiteList)));
            BlackList = new LogBookEntriesInUseBehavior(new TMDeviceValue<uint?>(nameof(BlackList)));
        }

        //TMBL Device Gateway Bind
        protected override async Task BindAsync()
        {
            UnitOfWork.Logger.WriteTrace(nameof(BindAsync), TMLogTag.Binding);

            await base.BindAsync();

            //TMBL !!!! Events Send
            TrnBindingContextChangeMessage message = new TrnBindingContextChangeMessage();
            TrnMessagingCenter.Send(message, TrnBindingContextChangeMessage.Code);
            //SelectedChangedRequest.Invoke(new TMContextChangeEventArgs(UnitOfWork.Context));
        }

        protected override void BindEvents()
        {
            NotEnrolledDetectedList.Update((uint)Device.Model.NotEnrolledDetectedLogbookProfileEntriesMaxCount, Device.NotEnrolledDetectedListDownloadableRecords, Device.NotEnrolledDetectedListEntriesCount);

            EnrolledDetectedList.Update((uint)Device.Model.EnrolledDetectedLogbookProfileEntriesMaxCount, Device.EnrolledDetectedListDownloadableRecords, Device.EnrolledDetectedListEntriesCount);

            WhiteList.Update((uint)Device.Model.WhiteListLogbookProfileEntriesMaxCount, Device.WhiteListDevicesDownloadableRecords, Device.WhiteListDevicesEntriesCount);

            BlackList.Update((uint)Device.Model.BlackListLogbookProfileEntriesMaxCount, Device.BlackListDevicesDownloadableRecords, Device.BlackListDevicesEntriesCount);
        }

        public LogBookEntriesInUseBehavior NotEnrolledDetectedList { get; set; }

        public LogBookEntriesInUseBehavior EnrolledDetectedList { get; set; }

        public LogBookEntriesInUseBehavior WhiteList { get; set; }

        public LogBookEntriesInUseBehavior BlackList { get; set; }
    }
}