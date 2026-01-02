using System;
using System.Threading.Tasks;
using TammMobile.Comm.Dlms;
using TammMobile.Comm.Dlms.Helpers;
using TammMobile.Comm.Dlms.Attributes.LLSCP.Actaris.Reading;
using TammMobile.Comm.Shared.Traces;
using TammMobile.Core.Activities;
using TammMobile.Core.Devices;
using Tsm.Dlms;
using Tsm.Dlms.Type;
using ClientResources = TammMobile.Resources.ResourcesHelper;

namespace TammMobile.Comm.Tasks.Dlms.LLSCP.Actaris
{
    public class QuarterHourlyLoadProfileCaptureObjectsForActarisSL7000Downloader
    {
        private readonly DeviceActivityTaskForDlms _task;
        private readonly IDeviceOperation _readOperation;
        private readonly string _readOperationDescriptionMask;

        public QuarterHourlyLoadProfileCaptureObjectsForActarisSL7000Downloader(DeviceActivityTaskForDlms task, IDeviceOperation readOperation)
        {
            _task = task;
            _readOperation = readOperation;
            _readOperationDescriptionMask = ClientResources.GetResourceString("DownloadingTraceLoadMask");
        }

        public async Task DoItAsync()
        {
            try
            {
                _task.Activity.Device.Historical.QuarterHourlyTracesSearchResult.Clear();

                var taskSearchCriteria = _task.Activity.ValuesForWriting.Historical.QuarterHourlyTracesSearchResult.SearchCriteria;

                DateTime firstDayStartTime = new DateTime
                (
                    taskSearchCriteria.From.Value.Year,
                    taskSearchCriteria.From.Value.Month,
                    taskSearchCriteria.From.Value.Day,
                    taskSearchCriteria.From.Value.Hour,
                    taskSearchCriteria.From.Value.Minute,
                    taskSearchCriteria.From.Value.Second
                );

                TimeSpan interval = taskSearchCriteria.To.Value - taskSearchCriteria.From.Value;

                if (!_task.CanPerform(string.Format(_readOperationDescriptionMask, taskSearchCriteria.From.Value, taskSearchCriteria.To.Value)))
                {
                    throw new TaskCanceledException();
                }

                int days = interval.Days + 1;

                int downloadedItemsCount = 0;
                int toDownloadItemsCount = days;

                for (int day = 0; day < days; day++)
                {
                    DateTime from = firstDayStartTime.AddDays(day);

                    DeviceSearchCriteria<DateTime> searchCriteria = new DeviceSearchCriteria<DateTime>
                    {
                        From = TracesHelper.GetDayStartDateTimeForQuarterHoursDownload(from),
                        To = TracesHelper.GetDayEndDateTimeForQuarterHoursDownload(from)
                    };

                    int progressPercentage = downloadedItemsCount * 100 / toDownloadItemsCount;
                    string progressDescription = string.Format(_readOperationDescriptionMask, searchCriteria.From.Value, searchCriteria.To.Value);

                    if (!_task.CanPerform(progressDescription, progressPercentage))
                    {
                        throw new TaskCanceledException();
                    }

                    var attribute = new QuarterHourlyLoadProfileCaptureObjectsForActarisSL7000Attribute(_task.Activity.Device, _task.Activity.ValuesForWriting, searchCriteria);

                    IDeviceSequence daySequence = _task.CreateTemporarySequence();

                    IDeviceOperation opeReadDay = daySequence.Add(DeviceOperationKind.DTL_R);

                    await _task.PerformOperationAsync(opeReadDay, attribute)
                        .ConfigureAwait(false);

                    if (opeReadDay.Result != DeviceOperationResult.Successful)
                    {
                        if (opeReadDay.ResultDescription != "res=0x0032")
                            throw new InvalidOperationException(opeReadDay.ResultDescription);
                    }
                        
                    var dayData = attribute.GetSearchResult();
                    if (dayData is not null)
                        Store.Data.AddRange(dayData.Data);

                    downloadedItemsCount++;
                }

                Store.ApplyDescendingOrderByTimestamp();
            }
            catch (Exception ex)
            {
                _ = ex;
                throw;
            }
        }

        private DeviceMeasuresSearchResult Store => _task.Activity.Device.Historical.QuarterHourlyTracesSearchResult;

        public int ResultNumber => Store.Data.Count;

    }
}
        //protected override string ReadOperationDescriptionMask { get; set; }

        //protected override Task PerformPreLoadSequenceAsync() => System.Threading.Tasks.Task.CompletedTask;

        //protected override LoadProfileCaptureObjectForActarisAttribute CaptureObjectsAttribute
        //{
        //    get
        //    {
        //        return _attribute;
        //    }
        //}

        //protected override uint ToDownloadItemsCount
        //{
        //    get
        //    {
        //        return uint.MaxValue;
        //    }
        //}

        //protected override DeviceSearchCriteria GetSearchCriteria()
        //{
        //    //TODO!!
        //    return Task.Activity.ValuesForWriting.Historical.QuarterHourlyLoadProfileSearchResult.SearchCriteria;
        //}

        //protected override DeviceReadingsSearchResult GetDeviceValue()
        //{
        //    //TODO!!
        //    return Task.Activity.Device.Historical.QuarterHourlyLoadProfileSearchResult;
        //}

        //protected override void SetSelector(DeviceSearchCriteria searchCriteria)
        //{
        //    const byte selector = (byte)DLMSSelectorMode.RANGE_DESCRIPTOR;

        //    DlmsData fromValue = GMEHelper.BuildClockOctetString(searchCriteria.From is null ? DateTime.Now.AddDays(-1) : searchCriteria.From.Value);
        //    DlmsData toValue = GMEHelper.BuildClockOctetString(searchCriteria.To is null ? DateTime.Now : searchCriteria.To.Value);

        //    DlmsData parameter = new DlmsStruct(new DlmsData[] { GMEHelper.ClockTypedValueForSelectiveAccess, fromValue, toValue, new DlmsArray() });

        //    _attribute.TSMSelector = new DlmsSelectiveAccessDescriptor(selector, parameter);
        //}
    //}


    //public class QuarterHourlyLoadProfileCaptureObjectsForActarisSL7000Downloader : HistoricalLoadProfileDataDownloaderForActaris
    //{
    //    private QuarterHourlyLoadProfileCaptureObjectsForActarisSL7000Attribute _attribute;

    //    public QuarterHourlyLoadProfileCaptureObjectsForActarisSL7000Downloader(DeviceActivityTaskForDlms task, IDeviceOperation ope)
    //        : base(task, ope)
    //    {
    //        //TMBL [TRACE] QuarterHourlyLoadProfile
    //        ReadOperationDescriptionMask = ClientResources.GetResourceString("DownloadingTraceLoadMask");
    //        _attribute = new QuarterHourlyLoadProfileCaptureObjectsForActarisSL7000Attribute(Task.Adapter.Device);
    //        Task.Activity.Device.Historical.QuarterHourlyLoadProfileSearchResult.Clear();
    //    }

    //    protected override string ReadOperationDescriptionMask { get; set; }

    //    protected override Task PerformPreLoadSequenceAsync() => System.Threading.Tasks.Task.CompletedTask;

    //    protected override LoadProfileCaptureObjectForActarisAttribute CaptureObjectsAttribute
    //    {
    //        get
    //        {
    //            return _attribute;
    //        }
    //    }

    //    protected override uint ToDownloadItemsCount
    //    {
    //        get
    //        {
    //            return uint.MaxValue;
    //        }
    //    }

    //    protected override DeviceSearchCriteria GetSearchCriteria()
    //    {
    //        //TODO!!
    //        return Task.Activity.ValuesForWriting.Historical.QuarterHourlyLoadProfileSearchResult.SearchCriteria;
    //    }

    //    protected override DeviceReadingsSearchResult GetDeviceValue()
    //    {
    //        //TODO!!
    //        return Task.Activity.Device.Historical.QuarterHourlyLoadProfileSearchResult;
    //    }

    //    protected override void SetSelector(DeviceSearchCriteria searchCriteria)
    //    {
    //        const byte selector = (byte)DLMSSelectorMode.RANGE_DESCRIPTOR;

    //        DlmsData fromValue = GMEHelper.BuildClockOctetString(searchCriteria.From is null ? DateTime.Now.AddDays(-1) : searchCriteria.From.Value);
    //        DlmsData toValue = GMEHelper.BuildClockOctetString(searchCriteria.To is null ? DateTime.Now : searchCriteria.To.Value);

    //        DlmsData parameter = new DlmsStruct(new DlmsData[] { GMEHelper.ClockTypedValueForSelectiveAccess, fromValue, toValue, new DlmsArray() });

    //        _attribute.TSMSelector = new DlmsSelectiveAccessDescriptor(selector, parameter);
    //    }
    //}





