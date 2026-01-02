using System;
using System.Threading.Tasks;
using TammMobile.Comm.IEC21.Attributes.Metersit.Readings;
using TammMobile.Core.Activities;
using Terranova.CrossPlatform.Core.Diagnostics;
using ClientResources = TammMobile.Resources.ResourcesHelper;

namespace TammMobile.Comm.Tasks.IEC21.Metersit.Readings;

public class TotalizersReadingsForIEC21MetersitDownloader
{
    private IDeviceOperation _readOperation;

    protected DeviceActivityTaskForIEC21 Task;

    protected ITrnLogger Logger { get; }

    public TotalizersReadingsForIEC21MetersitDownloader(DeviceActivityTaskForIEC21 task, IDeviceOperation ope)
    {
        Task = task;
        _readOperation = ope;
        Logger = task.Logger;

        _downloadableItemsCount = Task.Adapter.Device.Model.DailyLoadProfileEntriesMaxCount;
    }

    protected static readonly string ResultDescriptionMask = ClientResources.GetResourceString("ResultNumber");

    protected int DownloadedItemsCount;

    private int _downloadableItemsCount;

    public int ResultNumber { get { return DownloadedItemsCount; } }

    public async Task DoItAsync()
    {
        DownloadedItemsCount = 0;

        try
        {
            if (!Task.CanPerform(ClientResources.GetResourceString("StartCommunication")))
                throw new TaskCanceledException();

            while (DownloadedItemsCount < _downloadableItemsCount)
            {
                int progressPercentage = (int)(DownloadedItemsCount * 100 / _downloadableItemsCount);
                string progressDescription = string.Format(ClientResources.GetResourceString("DownloadingTotalizer269"), DownloadedItemsCount, _downloadableItemsCount);

                if (!Task.CanPerform(progressDescription, progressPercentage))
                {
                    DownloadedItemsCount = 0;
                    throw new TaskCanceledException();
                }

                var attribute = new IEC21MetersitDailyLoadProfileAttribute(registerArgument: $"{DownloadedItemsCount}", device: Task.Adapter.Device);

                var outcome = await Task.PerformOperationAsync(_readOperation, attribute).ConfigureAwait(false);

                attribute.AcknowledgeReading(Task.Adapter.Device, attribute.ValueException);

                if (_readOperation.Result != DeviceOperationResult.Successful)
                    throw new InvalidOperationException(_readOperation.ResultDescription);

                if (DownloadedItemsCount == Task.Adapter.Device.Historical.LastDailyTotalizersSearchResult.Data.Count)
                    break;

                DownloadedItemsCount = Task.Adapter.Device.Historical.LastDailyTotalizersSearchResult.Data.Count;
            }

        }
        catch (Exception ex)
        {
            Logger.WriteError(ex);
        }

        bool isExecuted = DownloadedItemsCount > 0;

        Task.Adapter.Device.Historical.LastDailyTotalizersSearchResult.FilterData(BuildSearchStartDate(), BuildSearchEndDate());

        DownloadedItemsCount = Task.Adapter.Device.Historical.LastDailyTotalizersSearchResult.Data.Count;

        DeviceOperationResult result = isExecuted ? DeviceOperationResult.Successful : DeviceOperationResult.Unsuccessful;

        string resultDescription = string.Format(ResultDescriptionMask, DownloadedItemsCount);

        _readOperation.SetResult(result, isExecuted, resultDescription);
    }

    private static DateTime BuildSearchStartDate()
    {
        var today = DateTime.Today;

        DateTime firstDayOfMonth = new DateTime(today.Year, today.Month, 1);

        return firstDayOfMonth;
    }

    private static DateTime BuildSearchEndDate()
    {
        DateTime today = DateTime.Today;
        int searchEndDay = 4;

        if (today.Day < searchEndDay)
            searchEndDay = today.Day;

        DateTime lastDay = new DateTime(today.Year, today.Month, searchEndDay, 23, 59, 0);
        return lastDay;
    }

}