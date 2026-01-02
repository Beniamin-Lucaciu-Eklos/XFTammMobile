using System;
using System.Threading.Tasks;
using TammMobile.Comm.IEC21;
using TammMobile.Comm.Tasks.IEC21.Elster;
using TammMobile.Comm.Tasks.IEC21.Emh;
using TammMobile.Comm.Tasks.IEC21.Iskra;
using TammMobile.Comm.Tasks.IEC21.LandisGyrIec;
using TammMobile.Comm.Tasks.IEC21.Siemens;
using TammMobile.Core.Activities;
using TammMobile.Core.Devices;
using TammMobile.Resources;
using Terranova.CrossPlatform.Core.Abstractions.Tap;
using ClientResources = TammMobile.Resources.ResourcesHelper;

namespace TammMobile.Comm.Tasks.IEC21
{
    public class HistoricalDataDownloadForIEC21GMEActivityTask : DeviceActivityTaskForIEC21
    {
        public HistoricalDataDownloadForIEC21GMEActivityTask(IEC21DeviceAdapter adapter, IDeviceActivity activity)
            : base(adapter, activity)
        {
        }

        protected override async Task<TrnTaskOutcome<Exception>> DoWorkAsync()
        {
            Activity.CurrentSequence.RemoveAll();

            IDeviceValues valuesForWriting = Activity.ValuesForWriting;
            IDeviceOperation opeCurrent = null;

            try
            {
                if (!CanPerform(ClientResources.GetResourceString("StartCommunication")))
                    throw new TaskCanceledException();

                //Consumi giornalieri
                if (valuesForWriting.IsDailyTotalizersToBeDownloaded.Value)
                {
                    opeCurrent = Activity.CurrentSequence.AddIfSupported(DeviceOperationKind.DLP_R);

                    if (opeCurrent is not null)
                    {
                        await Adapter.ConnectAsync(Activity.Device.Keys.User0Password, Activity.Device.Keys.User0PasswordTypeId, false, CancellationToken).ConfigureAwait(false);

                        await Adapter.DisconnectAsync(CancellationToken).ConfigureAwait(false);

                        await Task.Delay(50).ConfigureAwait(false);
                    }
                }

                //Totalizzatori mensili
                if (valuesForWriting.IsBillingPeriodTotalizersToBeDownloaded.Value)
                {
                    opeCurrent = Activity.CurrentSequence.AddIfSupported(DeviceOperationKind.DML_R);

                    if (opeCurrent is not null)
                    {
                        int? resultNumber = null;
                        if (Activity.Device.Model.Supports(SequenceModelParam.SEQUENCE_MONTLY_BILLING_PROFILE_DOWNLOAD_ELSTER_EE_IEC))
                        {
                            try
                            {
                                await Adapter.ConnectAsync(Activity.Device.Keys.User0Password, Activity.Device.Keys.User0PasswordTypeId, false, CancellationToken).ConfigureAwait(false);

                                var downloader = new MonthlyBillingProfileCaptureObjectsForElsterA1700Downloader(this, opeCurrent);
                                await downloader.DoItAsync().ConfigureAwait(false);

                                resultNumber = downloader.ResultNumber;
                            }
                            finally
                            {
                                await Adapter.DisconnectAsync(CancellationToken).ConfigureAwait(false);

                                await Task.Delay(50).ConfigureAwait(false);
                            }
                        }
                        else if (Activity.Device.Model.Supports(SequenceModelParam.SEQUENCE_MONTLY_BILLING_PROFILE_DOWNLOAD_ISKRA_IEC62056))
                        {
                            var downloader = new MonthlyBillingAndCurrentValuesForIskraDownloader(this, opeCurrent);
                            await downloader.DoItAsync().ConfigureAwait(false);
                        }
                        else if (Activity.Device.Model.Supports(SequenceModelParam.SEQUENCE_MONTLY_BILLING_PROFILE_DOWNLOAD_EMH_IEC62056))
                        {
                            var downloader = new MonthlyBillingAndCurrentValuesForEmhDownloader(this, opeCurrent);
                            await downloader.DoItAsync().ConfigureAwait(false);
                        }
                        else if (Activity.Device.Model.Supports(SequenceModelParam.SEQUENCE_MONTLY_BILLING_PROFILE_DOWNLOAD_SIEMENS_IEC))
                        {
                            var downloader = new MonthlyBillingAndCurrentValuesForSiemensDownloader(this, opeCurrent);
                            await downloader.DoItAsync().ConfigureAwait(false);
                        }
                        else if (Activity.Device.Model.Supports(SequenceModelParam.SEQUENCE_MONTLY_BILLING_PROFILE_DOWNLOAD_LANDISGYR_IEC))
                        {
                            var downloader = new MonthlyBillingAndCurrentValuesForLandisGyrIecDownloader(this, opeCurrent);
                            await downloader.DoItAsync().ConfigureAwait(false);
                        }
                        else
                        {
                            throw new NotImplementedException($"{Activity.Device.Model.Kind} does not support Monthly Billing Download");
                        }

                        await Adapter.DisconnectAsync(CancellationToken).ConfigureAwait(false);

                        opeCurrent?.SetResult(DeviceOperationResult.Successful, true, null, resultNumber.HasValue ? string.Format(ResourcesHelper.GetResourceString("ResultNumber"), resultNumber.Value) : null);

                        await Task.Delay(50).ConfigureAwait(false);
                    }
                }

                //Curve
                if (valuesForWriting.IsQuarterHourlyTracesToBeDownloaded.Value)
                {
                    opeCurrent = Activity.CurrentSequence.AddIfSupported(DeviceOperationKind.DTL_R);

                    if (opeCurrent is not null)
                    {
                        await Adapter.ConnectAsync(Activity.Device.Keys.User0Password, Activity.Device.Keys.User0PasswordTypeId, false, CancellationToken).ConfigureAwait(false);

                        int? downloadedItemsCount = null;
                        if (Activity.Device.Model.Supports(SequenceModelParam.SEQUENCE_TRACE_PROFILE_DOWNLOAD_ELSTER_EE_IEC))
                        {
                            var downloader = new QuarterHourlyLoadProfileCaptureObjectsForElsterA1700Downloader(this, opeCurrent);
                            await downloader.DoItAsync().ConfigureAwait(false);
                            //resultNumber = downloader.ResultNumber;
                        }
                        else if (Activity.Device.Model.Supports(SequenceModelParam.SEQUENCE_TRACE_PROFILE_DOWNLOAD_ISKRA_IEC62056))
                        {
                            var downloader = new QuarterHourlyForIskraDownloader(this, opeCurrent);
                            await downloader.DoItAsync().ConfigureAwait(false);
                            downloadedItemsCount = downloader.SearchResults.Data.Count;
                        }
                        else if (Activity.Device.Model.Supports(SequenceModelParam.SEQUENCE_TRACE_PROFILE_DOWNLOAD_EHM_IEC62056))
                        {
                            var downloader = new QuarterHourlyForEmhDownloader(this, opeCurrent);
                            await downloader.DoItAsync().ConfigureAwait(false);
                            downloadedItemsCount = downloader.SearchResults.Data.Count;
                        }
                        else if (Activity.Device.Model.Supports(SequenceModelParam.SEQUENCE_TRACE_PROFILE_DOWNLOAD_SIEMENS_IEC))
                        {
                            var downloader = new QuarterHourlyForSiemensDownloader(this, opeCurrent);
                            await downloader.DoItAsync().ConfigureAwait(false);
                            downloadedItemsCount = downloader.ResultNumber;
                        }
                        else if (Activity.Device.Model.Supports(SequenceModelParam.SEQUENCE_TRACE_PROFILE_DOWNLOAD_LANDISGYR_IEC))
                        {
                            var downloader = new QuarterHourlyForLandisGyrIecDownloader(this, opeCurrent);
                            await downloader.DoItAsync().ConfigureAwait(false);
                            downloadedItemsCount = downloader.ResultNumber;
                        }
                        else
                        {
                            throw new NotImplementedException($"{Activity.Device.Model.Kind} does not support Quarter Hours Download");
                        }

                        await Adapter.DisconnectAsync(CancellationToken).ConfigureAwait(false);

                        opeCurrent?.SetResult(DeviceOperationResult.Successful, true, null, downloadedItemsCount.HasValue ? string.Format(ResourcesHelper.GetResourceString("ResultNumber"), downloadedItemsCount.Value) : null);

                        await Task.Delay(50).ConfigureAwait(false);
                    }
                }

                return new TrnTaskOutcome<Exception>(null);
            }
            catch (Exception ex)
            {
                Logger.WriteError(ex);

                opeCurrent?.SetResultException(ex);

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
