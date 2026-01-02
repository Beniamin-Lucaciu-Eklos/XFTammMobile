using System;
using System.Threading.Tasks;
using TammMobile.Comm.Dlms;
using TammMobile.Comm.Tasks.Dlms.LLSCP.ItronCorus;
using TammMobile.Comm.Tasks.Dlms.LLSCP.ItronGallus;
using TammMobile.Comm.Tasks.Dlms.Readings;
using TammMobile.Core.Activities;
using TammMobile.Core.Devices;
using TammMobile.Resources;
using Terranova.CrossPlatform.Core.Abstractions.Tap;
using ClientResources = TammMobile.Resources.ResourcesHelper;

namespace TammMobile.Comm.Tasks.Dlms.LLSCP
{
    public class HistoricalDataDownloadForMeterDLMSLLSCPActivityTask : DLMSHistoricalDataDownloadActivityTask
    {
        public HistoricalDataDownloadForMeterDLMSLLSCPActivityTask(DLMSDeviceAdapter adapter, IDeviceActivity activity)
            : base(adapter, activity)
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

                await Adapter.ConnectAsync(Activity.Device.Model.ProtocolVersion.GetDlmsDefaultAssociationKind(),
                                            Activity.Device.Model.CommParameters.LongOperationResponseTimeout,
                                            CancellationToken)
                                .ConfigureAwait(false);

                if (valuesForWriting.IsMetrologicalEventsToBeDownloaded.Value)
                {
                    var opeCurrent = Activity.CurrentSequence.AddIfSupported(DeviceOperationKind.DLM_R);

                    if (opeCurrent is not null)
                    {
                        try
                        {
                            int? resultNumber = null;
                            if (Activity.Device.Model.Supports(SequenceModelParam.SEQUENCE_METROLOGICAL_LOGBOOK_DOWNLOAD_ITRON_GALLUS_CELL_DLMS))
                            {
                                MetrologicalEventsForItronGallusCellDownloader downloader = new MetrologicalEventsForItronGallusCellDownloader(this, opeCurrent);
                                await downloader.DoItAsync().ConfigureAwait(false);
                                resultNumber = downloader.ResultNumber;
                            }
                            else if (Activity.Device.Model.Supports(SequenceModelParam.SEQUENCE_METROLOGICAL_LOGBOOK_DOWNLOAD_ITRON_CORUS_DLMS))
                            {
                                MetrologicalEventsForItronCorusDownloader downloader = new MetrologicalEventsForItronCorusDownloader(this, opeCurrent);
                                await downloader.DoItAsync().ConfigureAwait(false);
                                resultNumber = downloader.ResultNumber;
                            }
                            else
                                throw new NotImplementedException();

                            opeCurrent?.SetResult(DeviceOperationResult.Successful, true, null, resultNumber.HasValue ? string.Format(ResourcesHelper.GetResourceString("ResultNumber"), resultNumber.Value) : null);
                        }
                        catch (Exception ex)
                        {
                            Logger.WriteError(ex);

                            opeCurrent?.SetResultException(ex);
                        }
                    }
                }

                if (valuesForWriting.IsNonMetrologicalEventsToBeDownloaded.Value)
                {
                    var opeCurrent = Activity.CurrentSequence.AddIfSupported(DeviceOperationKind.DLE_R);
                    if (opeCurrent is not null)
                    {
                        try
                        {
                            int? resultNumber = null;
                            if (Activity.Device.Model.Supports(SequenceModelParam.SEQUENCE_EVENT_LOGBOOK_DOWNLOAD_ITRON_GALLUS_CELL_DLMS))
                            {
                                NonMetrologicalEventsForItronGallusCellDownloader downloader = new NonMetrologicalEventsForItronGallusCellDownloader(this, opeCurrent);
                                await downloader.DoItAsync().ConfigureAwait(false);
                                resultNumber = downloader.ResultNumber;
                            }
                            else if (Activity.Device.Model.Supports(SequenceModelParam.SEQUENCE_EVENT_LOGBOOK_DOWNLOAD_ITRON_CORUS_DLMS))
                            {
                                NonMetrologicalEventsForItronCorusDownloader downloader = new NonMetrologicalEventsForItronCorusDownloader(this, opeCurrent);
                                await downloader.DoItAsync().ConfigureAwait(false);
                                resultNumber = downloader.ResultNumber;
                            }
                            else
                                throw new NotImplementedException();

                            opeCurrent?.SetResult(DeviceOperationResult.Successful, true, null, resultNumber.HasValue ? string.Format(ResourcesHelper.GetResourceString("ResultNumber"), resultNumber.Value) : null);
                        }
                        catch (Exception ex)
                        {
                            Logger.WriteError(ex);

                            opeCurrent?.SetResultException(ex);
                        }
                    }
                }

                if (valuesForWriting.IsDailyTotalizersToBeDownloaded.Value)
                {
                    var opeCurrent = Activity.CurrentSequence.AddIfSupported(DeviceOperationKind.DLP_R);
                    if (opeCurrent is not null)
                    {
                        try
                        {
                            int? resultNumber = null;
                            if (Activity.Device.Model.Supports(SequenceModelParam.SEQUENCE_DAILY_LOAD_PROFILE_DOWNLOAD_ITRON_GALLUS_CELL_DLMS))
                            {
                                DailyLoadProfileForItronGallusCellDownloader downloader = new DailyLoadProfileForItronGallusCellDownloader(this, opeCurrent);
                                await downloader.DoItAsync().ConfigureAwait(false);
                                resultNumber = downloader.ResultNumber;
                            }
                            else if (Activity.Device.Model.Supports(SequenceModelParam.SEQUENCE_DAILY_LOAD_PROFILE_DOWNLOAD_ITRON_CORUS_DLMS))
                            {
                                DailyLoadProfileForItronGallusCellDownloader downloader = new DailyLoadProfileForItronGallusCellDownloader(this, opeCurrent);
                                await downloader.DoItAsync().ConfigureAwait(false);
                                resultNumber = downloader.ResultNumber;
                            }
                            else
                                throw new NotImplementedException();

                            opeCurrent?.SetResult(DeviceOperationResult.Successful, true, null, resultNumber.HasValue ? string.Format(ResourcesHelper.GetResourceString("ResultNumber"), resultNumber.Value) : null);
                        }
                        catch (Exception ex)
                        {
                            Logger.WriteError(ex);

                            opeCurrent?.SetResultException(ex);
                        }
                    }
                }

                if (valuesForWriting.IsTraceHourConvertedFlowToBeDownloaded.Value)
                {
                    var opeCurrent = Activity.CurrentSequence.AddIfSupported(DeviceOperationKind.HLP_R);
                    if (opeCurrent is not null)
                    {
                        try
                        {
                            int? resultNumber = null;

                            if (Activity.Device.Model.Supports(SequenceModelParam.SEQUENCE_HOURLY_LOAD_PROFILE_DOWNLOAD_ITRON_CORUS_DLMS))
                            {
                                HourlyLoadProfileForItronCorusDownloader downloader = new HourlyLoadProfileForItronCorusDownloader(this, opeCurrent);
                                await downloader.DoItAsync().ConfigureAwait(false);
                                resultNumber = downloader.ResultNumber;
                            }
                            else
                                throw new NotImplementedException();

                            opeCurrent?.SetResult(DeviceOperationResult.Successful, true, null, resultNumber.HasValue ? string.Format(ResourcesHelper.GetResourceString("ResultNumber"), resultNumber.Value) : null);
                        }
                        catch (Exception ex)
                        {
                            Logger.WriteError(ex);

                            opeCurrent?.SetResultException(ex);
                        }
                    }
                }

                if (valuesForWriting.IsAlarmEventsToBeDownloaded.Value)
                {
                    var opeCurrent = Activity.CurrentSequence.AddIfSupported(DeviceOperationKind.DAL_R);
                    if (opeCurrent is not null)
                    {
                        //try
                        //{
                        //    int? resultNumber = null;
                        //    if (Activity.Device.Model.Supports(SequenceModelParam.SEQUENCE_ALARM_LOGBOOK_DOWNLOAD_FIORENTNI_SSM_ICON250_DLMS_UNITS))
                        //    {
                        //        AlarmLogbookForFiorentiniIcon250LteDLMSUniTSDownloader downloader = new AlarmLogbookForFiorentiniIcon250LteDLMSUniTSDownloader(this, opeCurrent);
                        //        await downloader.DoItAsync().ConfigureAwait(false);
                        //        resultNumber = downloader.ResultNumber;
                        //    }
                        //    else
                        //        throw new NotImplementedException();

                        //    opeCurrent?.SetResult(DeviceOperationResult.Successful, true, null, resultNumber.HasValue ? string.Format(ResourcesHelper.GetResourceString("ResultNumber"), resultNumber.Value) : null);
                        //}
                        //catch (Exception ex)
                        //{
                        //    Logger.WriteError(ex);

                        //    opeCurrent?.SetResultException(ex);
                        //}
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
