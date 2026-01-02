using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using TammMobile.Comm.IEC21.Attributes;
using TammMobile.Comm.IEC21.Attributes.Elster.Readings;
using TammMobile.Comm.IEC21.Attributes.IEC21Base.Readings;
using TammMobile.Comm.IEC21.Types;
using TammMobile.Core.Activities;
using TammMobile.Core.Devices;
using ClientResources = TammMobile.Resources.ResourcesHelper;

namespace TammMobile.Comm.Tasks.IEC21.Elster
{
    public class QuarterHourlyLoadProfileCaptureObjectsForElsterA1700Downloader : QuarterHourlyLoadProfileForElsterA1700Downloader
    {
        private List<QuarterHourlyLoadProfileCaptureObjectsForElsterA1700Attribute> _attrTracesProfileCaptureObjectsList;
        private LoadProfileRegisterSettingsWritingForElsterAttribute _attrProfileRegisterWriter;
        private LoadProfileRegisterSettingsReadingForElsterAttribute _attrProfileRegisterReader;

        public QuarterHourlyLoadProfileCaptureObjectsForElsterA1700Downloader(DeviceActivityTaskForIEC21 task, IDeviceOperation opeRead)
            : base(task, opeRead)
        {
            //TMBL [TRACE] QuarterHourlyLoadProfile
            ReadOperationDescriptionMask = ClientResources.GetResourceString("DownloadingTraceLoadMask");
            _attrTracesProfileCaptureObjectsList = new List<QuarterHourlyLoadProfileCaptureObjectsForElsterA1700Attribute>();
            _attrProfileRegisterReader = new LoadProfileRegisterSettingsReadingForElsterAttribute(Task.Activity.Device);
            _attrProfileRegisterWriter = new LoadProfileRegisterSettingsWritingForElsterAttribute(Task.Activity.Device);
            Task.Activity.Device.Historical.QuarterHourlyTracesSearchResult.Clear();
        }

        protected override string ReadOperationDescriptionMask { get; set; }

        protected override Task PerformPreLoadSequenceAsync() => System.Threading.Tasks.Task.CompletedTask;

        protected override IECHistoricalDataAttribute TraceCaptureObjectsAttribute
        {
            get
            {
                return _attrTracesProfileCaptureObjectsList[_currentRegisterNumber - 1];
            }
        }

        protected override IEC21TMDeviceField<ElsterLoadProfileRegister> RegisterWritingObjectsAttribute
        {
            get
            {
                return _attrProfileRegisterWriter;
            }
        }

        protected override IEC21TMDeviceField<ElsterLoadProfileRegister> RegisterReadingObjectsAttribute
        {
            get
            {
                return _attrProfileRegisterReader;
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
            return Task.Activity.ValuesForWriting.Historical.QuarterHourlyTracesSearchResult.SearchCriteria;
        }

        public override DeviceMeasuresSearchResult SearchResult => Task.Activity.Device.Historical.QuarterHourlyTracesSearchResult;

        protected override void InsertObjectIntoRegisterList(int numPackToBeRead)
        {
            for (int i = 1; i <= numPackToBeRead; i++)
                _attrTracesProfileCaptureObjectsList.Add(new QuarterHourlyLoadProfileCaptureObjectsForElsterA1700Attribute(i, Task.Activity.Device));
        }
    }
}
