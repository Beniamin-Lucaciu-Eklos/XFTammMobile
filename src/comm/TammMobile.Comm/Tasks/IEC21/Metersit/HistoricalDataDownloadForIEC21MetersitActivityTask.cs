using System;
using System.Threading.Tasks;
using TammMobile.Comm.IEC21;
using TammMobile.Comm.Tasks.IEC21.Metersit.Readings;
using TammMobile.Core.Activities;
using TammMobile.Core.Devices;
using Terranova.CrossPlatform.Core.Abstractions.Tap;
using ClientResources = TammMobile.Resources.ResourcesHelper;

namespace TammMobile.Comm.Tasks.IEC21.Metersit
{
    public class HistoricalDataDownloadForIEC21MetersitActivityTask : DeviceActivityTaskForIEC21
    {
        public HistoricalDataDownloadForIEC21MetersitActivityTask(IEC21DeviceAdapter adapter, IDeviceActivity activity) : base(adapter, activity)
        {

        }

        protected override async Task<TrnTaskOutcome<Exception>> DoWorkAsync()
        {
            Activity.CurrentSequence.RemoveAll();

            IDeviceValues valuesForWriting = Activity.ValuesForWriting;

            try
            {
                if (!CanPerform(ClientResources.GetResourceString("StartCommunication")))
                    throw new TaskCanceledException();

                await Adapter
                    .ConnectAsync(Adapter.Device.Model.User0Password, Adapter.Device.Model.User0PasswordTypeId,
                                    withAuthentication: true, CancellationToken)
                    .ConfigureAwait(false);

                if (valuesForWriting.IsDailyTotalizersToBeDownloaded.Value)
                {
                    var opeCurrent = Activity.CurrentSequence.AddIfSupported(DeviceOperationKind.DLP_R);

                    if (opeCurrent is not null)
                    {
                        try
                        {
                            int? resultNumber = null;

                            DailyLoadProfileForIEC21MetersitDownloader downloader = new DailyLoadProfileForIEC21MetersitDownloader(this, opeCurrent);
                            await downloader.DoItAsync().ConfigureAwait(false);
                            resultNumber = downloader.ResultNumber;

                            opeCurrent?.SetResult(DeviceOperationResult.Successful, true, null, resultNumber.HasValue ? string.Format(ClientResources.GetResourceString("ResultNumber"), resultNumber.Value) : null);
                        }
                        catch (Exception ex)
                        {
                            Logger.WriteError(ex);

                            opeCurrent?.SetResultException(ex);
                        }
                    }
                }
                if (valuesForWriting.IsMetrologicalEventsToBeDownloaded.Value)
                {
                    var opeCurrent = Activity.CurrentSequence.AddIfSupported(DeviceOperationKind.DLE_R);

                    if (opeCurrent is not null)
                    {
                        try
                        {
                            int? resultNumber = null;
                            StandardEventForIEC21MetersitDownloader downloader = new StandardEventForIEC21MetersitDownloader(this, opeCurrent);
                            await downloader.DoItAsync().ConfigureAwait(false);
                            resultNumber = downloader.ResultNumber;

                            opeCurrent?.SetResult(DeviceOperationResult.Successful, true, null, resultNumber.HasValue ? string.Format(ClientResources.GetResourceString("ResultNumber"), resultNumber.Value) : null);
                        }
                        catch (Exception ex)
                        {
                            Logger.WriteError(ex);

                            opeCurrent?.SetResultException(ex);
                        }
                    }
                }

                if (valuesForWriting.IsTotalizersReadingsToBeDownloaded.Value)
                {
                    var opeCurrent = Activity.CurrentSequence.AddIfSupported(DeviceOperationKind.DLP_R);

                    if (opeCurrent is not null)
                    {
                        try
                        {
                            int? resultNumber = null;
                            TotalizersReadingsForIEC21MetersitDownloader downloader = new TotalizersReadingsForIEC21MetersitDownloader(this, opeCurrent);
                            await downloader.DoItAsync().ConfigureAwait(false);
                            resultNumber = downloader.ResultNumber;
                            opeCurrent?.SetResult(DeviceOperationResult.Successful, true, null, resultNumber.HasValue ? string.Format(ClientResources.GetResourceString("ResultNumber"), resultNumber.Value) : null);
                        }
                        catch (Exception ex)
                        {
                            Logger.WriteError(ex);

                            opeCurrent?.SetResultException(ex);
                        }
                    }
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

        protected override void PreparePendingOperations()
        {
            throw new NotImplementedException();
        }
    }
}
