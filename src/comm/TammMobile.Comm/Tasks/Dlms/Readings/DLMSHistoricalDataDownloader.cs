using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using TammMobile.Comm.Dlms;
using TammMobile.Comm.Dlms.Types.Historical;
using TammMobile.Comm.Shared.Historical;
using TammMobile.Core.Activities;
using Terranova.CrossPlatform.Core.Diagnostics;
using ClientResources = TammMobile.Resources.ResourcesHelper;

namespace TammMobile.Comm.Tasks.Dlms.Readings
{
    public abstract class DLMSHistoricalDataDownloader<TIndex, TCapture, TCaptureObjectsSearch>
        where TIndex : struct
        where TCapture : CaptureObject, new()
        where TCaptureObjectsSearch : DlmsCaptureObjectsSearch<TIndex, TCapture>, new()
    {
        protected int DownloadedItemsCount;

        protected static readonly string ResultDescriptionMask = ClientResources.GetResourceString("ResultNumber");

        protected TCaptureObjectsSearch SearchSession { get; }

        protected List<TCapture> CollectedItems { get; }

        public DLMSHistoricalDataDownloader(DeviceActivityTaskForDlms task, IDeviceOperation ope)
        {
            Task = task;
            ReadOperation = ope;
            Logger = task.Logger;

            SearchSession = new TCaptureObjectsSearch();
            CollectedItems = new List<TCapture>();
        }

        public async Task DoItAsync()
        {
            if (!Task.CanPerform(ClientResources.GetResourceString("StartCommunication")))
                throw new TaskCanceledException();

            CollectedItems.Clear();

            await PerformPreLoadSequenceAsync().ConfigureAwait(false);

            SetupSearchCriteria();
            IsFirstSearch = true;
            DownloadedItemsCount = 0;

            try
            {
                while (DownloadedItemsCount < ToDownloadItemsCount && (IsSearchApplicable() || IsFirstSearch))
                {
                    IsFirstSearch = false;
                    int progressPercentage = (int)(DownloadedItemsCount * 100 / ToDownloadItemsCount);
                    string progressDescription = string.Format(ReadOperationDescriptionMask, DownloadedItemsCount, ToDownloadItemsCount);

                    if (!Task.CanPerform(progressDescription, progressPercentage))
                    {
                        throw new TaskCanceledException();
                    }

                    await Task.PerformOperationAsync(ReadOperation, CaptureObjects).ConfigureAwait(false);
                    if (ReadOperation.Result != DeviceOperationResult.Successful)
                        throw new InvalidOperationException(ReadOperation.ResultDescription);

                    var collectedItems = SearchSession.Results;
                    CollectedItems.AddRange(collectedItems);
                    DownloadedItemsCount += collectedItems.Count;

                    SetupNextSearchCriteria();
                }
            }
            catch (Exception ex)
            {
                Logger.WriteError(ex);
            }

            bool isExecuted = DownloadedItemsCount > 0;
            DeviceOperationResult result = isExecuted ? DeviceOperationResult.Successful : DeviceOperationResult.Unsuccessful;
            string resultDescription = string.Format(ResultDescriptionMask, DownloadedItemsCount);
            ReadOperation.SetResult(result, isExecuted, resultDescription);

            BuildOutcome();
        }

        protected bool IsFirstSearch { get; private set; }

        protected abstract void BuildOutcome();

        protected DeviceActivityTaskForDlms Task { get; private set; }

        protected IDeviceOperation ReadOperation { get; private set; }

        protected abstract DLMSFieldBase CaptureObjects { get; }

        protected abstract string ReadOperationDescriptionMask { get; set; }

        protected abstract Task PerformPreLoadSequenceAsync();

        protected abstract int MaxEntriesPerRequest { get; }

        protected abstract uint ToDownloadItemsCount { get; }

        protected abstract void SetupSearchCriteria();

        protected abstract void SetupNextSearchCriteria();

        public int ResultNumber { get { return DownloadedItemsCount; } }

        protected abstract bool IsSearchApplicable();

        protected ITrnLogger Logger { get; }
    }
}