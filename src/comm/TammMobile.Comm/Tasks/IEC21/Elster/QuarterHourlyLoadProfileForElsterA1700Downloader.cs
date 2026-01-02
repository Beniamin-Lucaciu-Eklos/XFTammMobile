using PersistentStore;
using SharedDataStore;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using TammMobile.Comm.IEC21.Attributes;
using TammMobile.Comm.IEC21.Attributes.IEC21Base.Readings;
using TammMobile.Comm.IEC21.Gme;
using TammMobile.Comm.IEC21.Types;
using TammMobile.Comm.Shared;
using TammMobile.Core.Activities;
using TammMobile.Core.Devices;
using ClientResources = TammMobile.Resources.ResourcesHelper;

namespace TammMobile.Comm.Tasks.IEC21.Elster
{
    public abstract class QuarterHourlyLoadProfileForElsterA1700Downloader
    {
        private const int DefaultDelayBetweenPacketsMsecs = 50;

        private readonly DeviceSearchCriteria<DateTime> _searchCriteria;

        protected int _currentRegisterNumber;
        private StringBuilder _currentRawTraceDaySamplesString;
        protected List<StringBuilder> RawTraceSamplesDayStringList { get; private set; }

        public QuarterHourlyLoadProfileForElsterA1700Downloader(DeviceActivityTaskForIEC21 task, IDeviceOperation opeRead)
        {
            Task = task;
            ReadOperation = opeRead;

            _searchCriteria = new DeviceSearchCriteria<DateTime>();

            _currentRawTraceDaySamplesString = new StringBuilder();
            RawTraceSamplesDayStringList = new List<StringBuilder>();

            _currentRegisterNumber = 0;
        }

        public async Task DoItAsync()
        {
            SetupSearchCriteria();

            if (!Task.CanPerform(ClientResources.GetResourceString("StartCommunication")))
                throw new TaskCanceledException();

            //Elster 551001 register write: number of days to be retrieved
            IDeviceOperation actionOperation = Task.Activity.CreateTemporarySequence().AddIfSupported(DeviceOperationKind.ELP_A);

            await Task.PerformOperationAsync(actionOperation, RegisterWritingObjectsAttribute).ConfigureAwait(false);
            if (actionOperation.Result != DeviceOperationResult.Successful)
                throw new InvalidOperationException(actionOperation.ResultDescription);

            //Elster 551001 register read: number of packets to be read
            await Task.PerformOperationAsync(ReadOperation, RegisterReadingObjectsAttribute).ConfigureAwait(false);
            if (ReadOperation.Result != DeviceOperationResult.Successful)
                throw new InvalidOperationException(ReadOperation.ResultDescription);

            InsertObjectIntoRegisterList(RegisterReadingObjectsAttribute.Value.NumberOfPacketToBeRead);

            try
            {
                int packetsCount = RegisterReadingObjectsAttribute.Value.NumberOfPacketToBeRead;
                for (int i = 1; i <= packetsCount; i++)
                {
                    _currentRegisterNumber++;

                    int percentage = i * 100 / RegisterReadingObjectsAttribute.Value.NumberOfPacketToBeRead;

                    if (!Task.CanPerform(string.Format(ClientResources.GetResourceString("TrasferringImageBlockMask"), i, packetsCount), percentage))
                        throw new TaskCanceledException();

                    await Task.PerformOperationAsync(ReadOperation, TraceCaptureObjectsAttribute).ConfigureAwait(false);
                    if (ReadOperation.Result != DeviceOperationResult.Successful)
                        throw new InvalidOperationException(ReadOperation.ResultDescription);

                    CollectRawSamples();

                    await System.Threading.Tasks.Task.Delay(DefaultDelayBetweenPacketsMsecs).ConfigureAwait(false);
                }

                SplitRawStringInDays();

                //TMBL SAC
                foreach (var item in RawTraceSamplesDayStringList)
                {
                    string rawData = item.ToString();

                    try
                    {
                        GMEMobileElster mapper = new GMEMobileElster();
                        string address = "Unused";
                        GMEMobileElster.DecodeTST(rawData.Substring(2, 8), out DateTime referanceDate);
                        List<MeterTrace> traces = mapper.Extract(referanceDate, rawData, address);
                        List<DeviceMeasure> readings = traces.DailyMeterTracesToDeviceReadings();

                        SearchResult.Data.AddRange(readings);
                    }
                    catch (Exception ex)
                    {
                        Task.Logger.WriteError(ex, b => b.Add($"Raw data {rawData}"));
                    }
                }

                SearchResult.ApplyDescendingOrderByTimestamp();
            }
            catch (Exception ex)
            {
                Task.Logger.WriteError(ex);
                throw;
            }
        }

        protected void SetupSearchCriteria()
        {
            _searchCriteria.Acquire(GetSearchCriteria());
        }

        protected void CollectRawSamples()
        {
            _currentRawTraceDaySamplesString.Append(TraceCaptureObjectsAttribute.Value);
        }

        private void SplitRawStringInDays()
        {
            var pattern = "E4[^-]{12}77";
            var matches = Regex.Matches(_currentRawTraceDaySamplesString.ToString(), pattern);

            int length;
            StringBuilder tmp;
            for (int i = 0; i < matches.Count; i++)
            {
                if (i < matches.Count - 1)
                    length = matches[i + 1].Index - matches[i].Index;
                else
                    length = _currentRawTraceDaySamplesString.Length - matches[i].Index;

                tmp = new StringBuilder(_currentRawTraceDaySamplesString.ToString(matches[i].Index, length));
                RawTraceSamplesDayStringList.Add(tmp);
            }
        }

        protected abstract uint ToDownloadItemsCount { get; }

        protected abstract DeviceSearchCriteria<DateTime> GetSearchCriteria();

        protected abstract void InsertObjectIntoRegisterList(int numPackToBeRead);

        protected DeviceActivityTaskForIEC21 Task { get; private set; }

        protected IDeviceOperation ReadOperation { get; private set; }

        protected abstract Task PerformPreLoadSequenceAsync();

        protected abstract string ReadOperationDescriptionMask { get; set; }

        protected abstract IECHistoricalDataAttribute TraceCaptureObjectsAttribute { get; }

        protected abstract IEC21TMDeviceField<ElsterLoadProfileRegister> RegisterWritingObjectsAttribute { get; }

        protected abstract IEC21TMDeviceField<ElsterLoadProfileRegister> RegisterReadingObjectsAttribute { get; }

        public abstract DeviceMeasuresSearchResult SearchResult { get; }

        //public int ResultNumber => Store.Data.Count;
    }
}
