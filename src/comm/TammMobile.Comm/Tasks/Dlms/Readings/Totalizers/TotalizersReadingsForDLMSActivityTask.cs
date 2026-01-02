using System;
using System.Threading.Tasks;
using TammMobile.Comm.Dlms;
using TammMobile.Core.Activities;
using TammMobile.Resources;
using Terranova.CrossPlatform.Core.Abstractions.Tap;
using ClientResources = TammMobile.Resources.ResourcesHelper;

namespace TammMobile.Comm.Tasks.Dlms.Readings.Totalizers;

public class TotalizersReadingsForDLMSActivityTask : DeviceActivityTaskForDlms
{
    private IDeviceOperation _readOperation;

    public TotalizersReadingsForDLMSActivityTask(DLMSDeviceAdapter adapter, IDeviceActivity activity)
        : base(adapter, activity)
    {
    }

    protected override async Task<TrnTaskOutcome<Exception>> DoWorkAsync()
    {
        try
        {
            Activity.CurrentSequence.RemoveAll();

            if (!CanPerform(ClientResources.GetResourceString("StartCommunication")))
                throw new TaskCanceledException();

            await Adapter.ConnectAsync(Adapter.Device.Model.ProtocolVersion.GetDlmsDefaultAssociationKind(), CancellationToken)
                .ConfigureAwait(false);

            PrepareDefaultValues();

            PreparePendingOperations();

            await PerformPendingSequenceOperationsAsync().ConfigureAwait(false);

            if (_readOperation.IsSuccessfulOrUnapplicable)
            {
                Activity.Device.Historical.LastDailyTotalizersSearchResult.FilterData(BuildSearchStartDate(), BuildSearchEndDate());

                var itemsCount = Activity.Device.Historical.LastDailyTotalizersSearchResult.Data.Count;

                var description = itemsCount > 0 ? string.Format(ResourcesHelper.GetResourceString("ResultNumber"), itemsCount) : null;

                _readOperation.SetResult(_readOperation.Result, _readOperation.IsExecuted, description);
            }

            await Adapter.DisconnectAsync(CancellationToken).ConfigureAwait(false);

            return new TrnTaskOutcome<Exception>(null);
        }
        catch (Exception ex)
        {
            Logger.WriteError(ex);

            await Adapter.DisconnectAsync(force: true, CancellationToken).ConfigureAwait(false);

            return new TrnTaskOutcome<Exception>(ex);
        }
    }

    protected override void PrepareDefaultValues()
    {
        base.PrepareDefaultValues();

        Activity.ValuesForWriting.Historical.LastDailyTotalizersSearchResult.Clear();
        Activity.ValuesForWriting.Historical.LastDailyTotalizersSearchResult.SearchCriteria.From = BuildSearchStartDate().AddDays(-1);
        Activity.ValuesForWriting.Historical.LastDailyTotalizersSearchResult.SearchCriteria.To = BuildSearchEndDate();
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

    protected override void PreparePendingOperations()
    {
        _readOperation = PreparePendingOperation(DeviceOperationKind.DLP_R, true);
    }

    protected override Exception DefaultResult { get { return new InvalidOperationException(); } }
}