using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using TammMobile.Comm.IEC21.Attributes.Metersit.Readings;
using TammMobile.Comm.Shared.Events;
using TammMobile.Comm.Tasks.Historical;
using TammMobile.Core.Activities;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Diagnostics;
using Terranova.Tamm.Abstractions;
using ClientResources = TammMobile.Resources.ResourcesHelper;


namespace TammMobile.Comm.Tasks.IEC21.Metersit.Readings
{
    public class StandardEventForIEC21MetersitDownloader
    {
        private IEC21MetersitEventLogbookEntriesAttribute _attrEventLogbookEntriesInUse;

        protected DeviceActivityTaskForIEC21 Task;
        protected IDeviceOperation ReadOperation;
        protected static readonly string ResultDescriptionMask = ClientResources.GetResourceString("ResultNumber");
        protected string ReadOperationDescriptionMask;
        protected int DownloadedItemsCount;
        private uint _toDownloadItemsCount;
        protected List<EventCaptureObject> CollectedItems;

        protected ITrnLogger Logger { get; }

        public int ResultNumber { get { return DownloadedItemsCount; } }

        public StandardEventForIEC21MetersitDownloader(DeviceActivityTaskForIEC21 task, IDeviceOperation ope)
        {
            Task = task;
            ReadOperation = ope;
            Logger = task.Logger;

            _attrEventLogbookEntriesInUse = new IEC21MetersitEventLogbookEntriesAttribute(Task.Adapter.Device);
        }


        public async Task DoItAsync()
        {
            await PerformPreLoadSequenceAsync().ConfigureAwait(false);

            DownloadedItemsCount = 0;

            _toDownloadItemsCount = _attrEventLogbookEntriesInUse.Value;

            CollectedItems = new List<EventCaptureObject>();

            try
            {
                while (DownloadedItemsCount < _toDownloadItemsCount)
                {
                    if (!Task.CanPerform(ClientResources.GetResourceString("DownloadingStandardEvents")))
                    {
                        throw new TaskCanceledException();
                    }
                    var attribute = new IEC21MetersitEventLogbookAttribute(device: Task.Adapter.Device);
                    //var attribute = new IEC21MetersitEventLogbookAttribute(registerArgument: $"{DownloadedItemsCount}", device: Task.Adapter.Device);
                    var outcome = await Task.PerformOperationAsync(ReadOperation, attribute).ConfigureAwait(false);

                    if (ReadOperation.Result != DeviceOperationResult.Successful)
                        throw new InvalidOperationException(ReadOperation.ResultDescription);

                    if (attribute.Value is null)
                        break;

                    CollectedItems.Add(attribute.Value);

                    DownloadedItemsCount++;
                }
            }
            catch (Exception ex)
            {
                Logger.WriteError(ex);
            }

            StoreCollectedItemsToHistorical(CollectedItems);

            bool isExecuted = DownloadedItemsCount > 0;

            DeviceOperationResult result = isExecuted ? DeviceOperationResult.Successful : DeviceOperationResult.Unsuccessful;

            string resultDescription = string.Format(ResultDescriptionMask, DownloadedItemsCount);

            ReadOperation.SetResult(result, isExecuted, resultDescription);
        }

        private async Task PerformPreLoadSequenceAsync()
        {

            if (!Task.CanPerform(ClientResources.GetResourceString("StartCommunication")))
                throw new TaskCanceledException();

            IDeviceSequence sequencePreLoad = Task.CreateTemporarySequence();

            IDeviceOperation opeReadEventLogbookEntries = sequencePreLoad.Add(DeviceOperationKind.LBE_G);

            opeReadEventLogbookEntries.IsMandatory = true;

            await Task
                .PerformOperationAsync(opeReadEventLogbookEntries, _attrEventLogbookEntriesInUse)
                .ConfigureAwait(false);

            if (opeReadEventLogbookEntries.Result != DeviceOperationResult.Successful)
                throw new InvalidOperationException(opeReadEventLogbookEntries.ResultDescription);
        }

        protected void StoreCollectedItemsToHistorical(List<EventCaptureObject> items)
        {
            Task.Activity.Device.Historical.MetrologicalEventsSearchResult.BuildEventsOutcome(Task.Activity.Device.Model.Kind.GetHesProtocolCode(), MdmDeviceEventQueue.Metrological, CollectedItems);
        }
    }
}
