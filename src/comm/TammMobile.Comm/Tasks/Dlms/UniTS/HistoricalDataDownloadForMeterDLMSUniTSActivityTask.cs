using System;
using System.Threading.Tasks;
using TammMobile.Comm.Dlms;
using TammMobile.Comm.Tasks.Dlms.LLSCP.ItronCorus;
using TammMobile.Comm.Tasks.Dlms.LLSCP.ItronGallus;
using TammMobile.Comm.Tasks.Dlms.Readings;
using TammMobile.Comm.Tasks.Dlms.Readings.DailyLoadProfile;
using TammMobile.Comm.Tasks.Dlms.Readings.Events;
using TammMobile.Comm.Tasks.Dlms.UniTS.Meter.Fiorentini;
using TammMobile.Comm.Tasks.Dlms.UniTS.Meter.LandisGyr;
using TammMobile.Comm.Tasks.Dlms.UniTS.Meter.Metersit;
using TammMobile.Comm.Tasks.Dlms.UniTS.Meter.Texnopark;
using TammMobile.Comm.Tasks.Dlms.UniTS.Meter.Watertech;
using TammMobile.Core.Activities;
using TammMobile.Core.Devices;
using Terranova.CrossPlatform.Core.Abstractions.Tap;
using ClientResources = TammMobile.Resources.ResourcesHelper;

namespace TammMobile.Comm.Tasks.Dlms.UniTS
{
    public class HistoricalDataDownloadForMeterDLMSUniTSActivityTask : DLMSHistoricalDataDownloadActivityTask
    {
        public HistoricalDataDownloadForMeterDLMSUniTSActivityTask(DLMSDeviceAdapter adapter, IDeviceActivity activity)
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
                            else if (Activity.Device.Model.Supports(SequenceModelParam.SEQUENCE_METROLOGICAL_EVENT_LOGBOOK_DOWNLOAD_FIORENTNI_SSM_ICON250_DLMS_UNITS))
                            {
                                MetrologicalEventForFiorentiniIcon250LteDLMSUniTSDownloader downloader = new MetrologicalEventForFiorentiniIcon250LteDLMSUniTSDownloader(this, opeCurrent);
                                await downloader.DoItAsync().ConfigureAwait(false);
                                resultNumber = downloader.ResultNumber;
                            }
                            else if (Activity.Device.Model.Supports(SequenceModelParam.SEQUENCE_METROLOGICAL_LOGBOOK_DOWNLOAD_ITRON_CORUS_DLMS))
                            {
                                MetrologicalEventsForItronCorusDownloader downloader = new MetrologicalEventsForItronCorusDownloader(this, opeCurrent);
                                await downloader.DoItAsync().ConfigureAwait(false);
                                resultNumber = downloader.ResultNumber;
                            }
                            else if (Activity.Device.Model.Supports(SequenceModelParam.SEQUENCE_METROLOGICAL_EVENT_LOGBOOK_DOWNLOAD_METERSIT_DN_GPRS))
                            {
                                MetrologicalEventsForMetersitDnGprsDownloader downloader = new MetrologicalEventsForMetersitDnGprsDownloader(this, opeCurrent);
                                await downloader.DoItAsync().ConfigureAwait(false);
                                resultNumber = downloader.ResultNumber;
                            }
                            else
                            {
                                MetrologicalEventsForUniTSDownloader downloader = new MetrologicalEventsForUniTSDownloader(this, opeCurrent);
                                await downloader.DoItAsync().ConfigureAwait(false);
                                resultNumber = downloader.ResultNumber;
                            }

                            opeCurrent?.SetResult(DeviceOperationResult.Successful, true, null, resultNumber.HasValue ? string.Format(ClientResources.GetResourceString("ResultNumber"), resultNumber.Value) : null);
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
                            else if (Activity.Device.Model.Supports(SequenceModelParam.SEQUENCE_NON_METROLOGICAL_EVENT_LOGBOOK_DOWNLOAD_FIORENTNI_SSM_ICON250_DLMS_UNITS))
                            {
                                NonMetrologicalEventsForFiorentiniIcon250LTEDLMSUniTSDownloader downloader = new NonMetrologicalEventsForFiorentiniIcon250LTEDLMSUniTSDownloader(this, opeCurrent);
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
                            {
                                NonMetrologicalEventsForUniTSDownloader downloader = new NonMetrologicalEventsForUniTSDownloader(this, opeCurrent);
                                await downloader.DoItAsync().ConfigureAwait(false);
                                resultNumber = downloader.ResultNumber;
                            }

                            opeCurrent?.SetResult(DeviceOperationResult.Successful, true, null, resultNumber.HasValue ? string.Format(ClientResources.GetResourceString("ResultNumber"), resultNumber.Value) : null);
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
                        try
                        {
                            int? resultNumber = null;
                            if (Activity.Device.Model.Supports(SequenceModelParam.SEQUENCE_ALARM_LOGBOOK_DOWNLOAD_FIORENTNI_SSM_ICON250_DLMS_UNITS))
                            {
                                var downloader = new AlarmEventsForFiorentiniIcon250LteDownloader(this, opeCurrent);
                                await downloader.DoItAsync().ConfigureAwait(false);
                                resultNumber = downloader.ResultNumber;
                            }
                            else
                                throw new NotImplementedException();

                            opeCurrent?.SetResult(DeviceOperationResult.Successful, true, null, resultNumber.HasValue ? string.Format(ClientResources.GetResourceString("ResultNumber"), resultNumber.Value) : null);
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
                            if (Activity.Device.Model.Supports(SequenceModelParam.SEQUENCE_DAILY_LOAD_PROFILE_DOWNLOAD_LANDISGYR_169_DLMS_UNITS))
                            {
                                DailyLoadProfileForLandisGyr169DLMSUniTSDownloader downloader = new DailyLoadProfileForLandisGyr169DLMSUniTSDownloader(this, opeCurrent);
                                await downloader.DoItAsync().ConfigureAwait(false);
                                resultNumber = downloader.ResultNumber;
                            }
                            else if (Activity.Device.Model.Supports(SequenceModelParam.SEQUENCE_DAILY_LOAD_PROFILE_DOWNLOAD_ITRON_GALLUS_CELL_DLMS))
                            {
                                DailyLoadProfileForItronGallusCellDownloader downloader = new DailyLoadProfileForItronGallusCellDownloader(this, opeCurrent);
                                await downloader.DoItAsync().ConfigureAwait(false);
                                resultNumber = downloader.ResultNumber;
                            }
                            else if (Activity.Device.Model.Supports(SequenceModelParam.SEQUENCE_DAILY_TOTALIZERS_DOWNLOAD_FIORENTNI_SSM_ICON250_DLMS_UNITS))
                            {
                                DailyLoadProfileForFiorentiniIcon250LTEDownloader downloader = new DailyLoadProfileForFiorentiniIcon250LTEDownloader(this, opeCurrent);
                                await downloader.DoItAsync().ConfigureAwait(false);
                                resultNumber = downloader.ResultNumber;
                            }
                            else if (Activity.Device.Model.Supports(SequenceModelParam.SEQUENCE_DAILY_LOAD_PROFILE_DOWNLOAD_DLMS_UNITS_13))
                            {
                                DailyLoadProfileForUniTS13Downloader downloader = new DailyLoadProfileForUniTS13Downloader(this, opeCurrent);
                                await downloader.DoItAsync().ConfigureAwait(false);
                                resultNumber = downloader.ResultNumber;
                            }
                            else if (Activity.Device.Model.Supports(SequenceModelParam.SEQUENCE_DAILY_LOAD_PROFILE_DOWNLOAD_ITRON_CORUS_DLMS))
                            {
                                //TMBL[DATI_ISOLA] to be restored
                                DailyLoadProfileForItronCorusDownloader downloader = new DailyLoadProfileForItronCorusDownloader(this, opeCurrent);
                                await downloader.DoItAsync().ConfigureAwait(false);
                                resultNumber = downloader.ResultNumber;
                            }
                            else if (Activity.Device.Model.Supports(SequenceModelParam.SEQUENCE_DAILY_LOAD_PROFILE_DOWNLOAD_WATERTECH_WT_DLMS))
                            {
                                DailyLoadProfileForWatertechWtDLMSUniTSDownloader downloader = new DailyLoadProfileForWatertechWtDLMSUniTSDownloader(this, opeCurrent);
                                await downloader.DoItAsync().ConfigureAwait(false);
                                resultNumber = downloader.ResultNumber;
                            }
                            else if (Activity.Device.Model.Supports(SequenceModelParam.SEQUENCE_DAILY_LOAD_PROFILE_DOWNLOAD_WATERTECH_NTC_VBVE_AS_VMVME_DLMS))
                            {
                                DailyLoadProfileForWatertechNtcDLMSUniTSVbVeAsVmVmeDownloader downloader = new DailyLoadProfileForWatertechNtcDLMSUniTSVbVeAsVmVmeDownloader(this, opeCurrent);
                                await downloader.DoItAsync().ConfigureAwait(false);
                                resultNumber = downloader.ResultNumber;
                            }
                            else if (Activity.Device.Model.Supports(SequenceModelParam.SEQUENCE_DAILY_TOTALIZERS_DOWNLOAD_VBVE_AS_VMVME_DLMS))
                            {
                                DailyLoadProfileForDLMSUniTSVbVeAsVmVmeDownloader downloader = new DailyLoadProfileForDLMSUniTSVbVeAsVmVmeDownloader(this, opeCurrent);
                                await downloader.DoItAsync().ConfigureAwait(false);
                                resultNumber = downloader.ResultNumber;
                            }
                            else
                            {
                                var downloader = new DLMSDailyLoadProfileForUniTSDownloader(this, opeCurrent);
                                await downloader.DoItAsync().ConfigureAwait(false);
                                resultNumber = downloader.ResultNumber;
                            }

                            opeCurrent?.SetResult(DeviceOperationResult.Successful, true, null, resultNumber.HasValue ? string.Format(ClientResources.GetResourceString("ResultNumber"), resultNumber.Value) : null);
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

                            if (Activity.Device.Model.Supports(SequenceModelParam.SEQUENCE_HOURLY_LOAD_PROFILE_DOWNLOAD_RSE_GSM_DLMS_UNITS))
                            {
                                DLMSHourlyLoadProfileForRseGsmUniTSDownloader downloader = new DLMSHourlyLoadProfileForRseGsmUniTSDownloader(this, opeCurrent);
                                await downloader.DoItAsync().ConfigureAwait(false);
                                resultNumber = downloader.ResultNumber;
                            }
                            else if (Activity.Device.Model.Supports(SequenceModelParam.SEQUENCE_HOURLY_LOAD_PROFILE_DOWNLOAD_ITRON_CORUS_DLMS))
                            {
                                HourlyLoadProfileForItronCorusDownloader downloader = new HourlyLoadProfileForItronCorusDownloader(this, opeCurrent);
                                await downloader.DoItAsync().ConfigureAwait(false);
                                resultNumber = downloader.ResultNumber;
                            }
                            else if (Activity.Device.Model.Supports(SequenceModelParam.SEQUENCE_HOURLY_LOAD_PROFILE_DOWNLOAD_DLMS_UNITS_13))
                            {
                                HourlyLoadProfileForUniTS13Downloader downloader = new HourlyLoadProfileForUniTS13Downloader(this, opeCurrent);
                                await downloader.DoItAsync().ConfigureAwait(false);
                                resultNumber = downloader.ResultNumber;
                            }
                            else if (Activity.Device.Model.Supports(SequenceModelParam.SEQUENCE_HOURLY_LOAD_PROFILE_DOWNLOAD_DLMS_METERSIT_CI_NBIOT))
                            {
                                HourlyLoadProfileForMetersitCINBIoTDownloader downloader = new HourlyLoadProfileForMetersitCINBIoTDownloader(this, opeCurrent);
                                await downloader.DoItAsync().ConfigureAwait(false);
                                resultNumber = downloader.ResultNumber;
                            }
                            else
                                throw new NotImplementedException();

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