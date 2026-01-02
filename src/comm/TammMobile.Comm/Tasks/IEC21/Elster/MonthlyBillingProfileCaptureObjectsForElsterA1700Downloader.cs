using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using TammMobile.Comm.IEC21.Attributes.Elster.Readings;
using TammMobile.Comm.IEC21.Attributes.IEC21Base.Readings;
using TammMobile.Core.Activities;
using TammMobile.Core.Devices;
using TammMobile.Core.Devices.Values.Historical;
using ClientResources = TammMobile.Resources.ResourcesHelper;

namespace TammMobile.Comm.Tasks.IEC21.Elster
{
    public class MonthlyBillingProfileCaptureObjectsForElsterA1700Downloader : MontlyLoadProfileDataForElsterA1700Downloader
    {
        private List<MonthlyBillingProfileCaptureObjectsForElsterRegisterAttribute> _attrBillingProfileCaptureObjectsList;

        public MonthlyBillingProfileCaptureObjectsForElsterA1700Downloader(DeviceActivityTaskForIEC21 task, IDeviceOperation ope)
            : base(task, ope)
        {
            ReadOperationDescriptionMask = ClientResources.GetResourceString("DownloadingMonthlyLoad");

            _attrBillingProfileCaptureObjectsList = new List<MonthlyBillingProfileCaptureObjectsForElsterRegisterAttribute>();

            Task.Activity.Device.Historical.BillingPeriodTotalizersSearchResult.Clear();

            NumberOfAttribute = InsertObjectIntoRegisterList();
        }

        protected override string ReadOperationDescriptionMask { get; set; }

        protected override Task PerformPreLoadSequenceAsync() => System.Threading.Tasks.Task.CompletedTask;

        protected override IECHistoricalDataAttribute CaptureObjectsAttribute
        {
            get
            {
                return _attrBillingProfileCaptureObjectsList[_currentRegisterNumber];
            }
        }

        protected override uint ToDownloadItemsCount
        {
            get
            {
                return uint.MaxValue;
            }
        }

        protected override DeviceSearchCriteria<DateTime> GetSearchCriteria()
        {
            return Task.Activity.ValuesForWriting.Historical.BillingPeriodTotalizersSearchResult.SearchCriteria;
        }

        protected override DeviceMeasuresSearchResult GetDeviceValue()
        {
            return Task.Activity.Device.Historical.BillingPeriodTotalizersSearchResult;
        }

        private int InsertObjectIntoRegisterList()
        {
            //Per comprendere la struttura dei SET e dei registri che li compongono, vedere il codice SAC, non il manuale del meter.
            //Con TOU-16 o TOU-32 (vedi manuale) cambia la posizione del secondo registro per i totalizzatori e i picchi di potenza           
            if (Task.Activity.Device.HistoricalScheme.Value == DeviceHistoricalScheme.ElsterFNL34WB)
                _attrBillingProfileCaptureObjectsList.AddRange(ProfileForElsterFNL()); 
            else
                _attrBillingProfileCaptureObjectsList.AddRange(ProfileForElsterMUNL());

            return _attrBillingProfileCaptureObjectsList.Count;
        }


        private List<MonthlyBillingProfileCaptureObjectsForElsterRegisterAttribute> ProfileForElsterFNL()
        {
            var profiles = new List<MonthlyBillingProfileCaptureObjectsForElsterRegisterAttribute>();
            
            for (int i=0; i<MaxNumberOfCumulativeRegisters; i++)
            {
                for (int j=1; j<LastRegisterForFNL; j++)
                {
                    profiles.Add(new MonthlyBillingProfileCaptureObjectsForElsterRegisterAttribute(j+i*LastRegisterForFNL, "40", false, Task.Activity.Device));
                }
                profiles.Add(new MonthlyBillingProfileCaptureObjectsForElsterRegisterAttribute(LastRegisterForFNL + i * LastRegisterForFNL, "1F", true, Task.Activity.Device));
            }
            return profiles;
        }

        private List<MonthlyBillingProfileCaptureObjectsForElsterRegisterAttribute> ProfileForElsterMUNL()
        {
            var profiles = new List<MonthlyBillingProfileCaptureObjectsForElsterRegisterAttribute>();

            for (int i = 0; i < MaxNumberOfCumulativeRegisters; i++)
            {
                for (int j = 1; j < LastRegisterForMUNL; j++)
                {
                    profiles.Add(new MonthlyBillingProfileCaptureObjectsForElsterRegisterAttribute(j + i * LastRegisterForMUNL, "40", false, Task.Activity.Device));
                }
                profiles.Add(new MonthlyBillingProfileCaptureObjectsForElsterRegisterAttribute(LastRegisterForMUNL + i * LastRegisterForMUNL, "27", true, Task.Activity.Device));
            }
            return profiles;
        }
    }
}
