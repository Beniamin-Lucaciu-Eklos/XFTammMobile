using System;
using System.Threading.Tasks;
using TammMobile.Comm.Dlms;
using TammMobile.Comm.Tasks.Dlms.LLSCP.Actaris;
using TammMobile.Comm.Tasks.Dlms.LLSCP.Iskra;
using TammMobile.Comm.Tasks.Dlms.LLSCP.Landis;
using TammMobile.Comm.Tasks.Dlms.Readings;
using TammMobile.Core.Activities;
using TammMobile.Core.Devices;
using TammMobile.Resources;
using Terranova.CrossPlatform.Core.Abstractions.Tap;
using ClientResources = TammMobile.Resources.ResourcesHelper;

namespace TammMobile.Comm.Tasks.Dlms.Meter
{
    public class HistoricalDataDownloadForMeterEEDLMSActivityTask : DLMSHistoricalDataDownloadActivityTask
    {
        public HistoricalDataDownloadForMeterEEDLMSActivityTask(DLMSDeviceAdapter adapter, IDeviceActivity activity)
            : base(adapter, activity)
        {
        }

        //TMBL [TRACE]
        protected override async Task<TrnTaskOutcome<Exception>> DoWorkAsync()
        {
            Activity.CurrentSequence.RemoveAll();

            IDeviceValues valuesForWriting = Activity.ValuesForWriting;
            try
            {
                if (!CanPerform(ClientResources.GetResourceString("StartCommunication")))
                    throw new TaskCanceledException();

                //Ma a che servono le seguenti righe? Abbiamo già creato i valuesForWriting dal Device dentro il GMEHistoricalDataDownloadPageViewModel
                Activity.Device.DemandActiveEnergyImportScaler.SetValue(valuesForWriting.DemandActiveEnergyImportScaler.Value);
                Activity.Device.MaxActiveEnergyImportScaler.SetValue(valuesForWriting.MaxActiveEnergyImportScaler.Value);
                Activity.Device.TotalActiveEnergyImportScaler.SetValue(valuesForWriting.TotalActiveEnergyImportScaler.Value);


                //Consumi giornalieri
                if (valuesForWriting.IsDailyTotalizersToBeDownloaded.Value)
                {
                    var opeCurrent = Activity.CurrentSequence.AddIfSupported(DeviceOperationKind.DLP_R);

                    if (opeCurrent is not null)
                    {
                        throw new NotImplementedException();
                    }
                }

                //Totalizzatori mensili
                if (valuesForWriting.IsBillingPeriodTotalizersToBeDownloaded.Value)
                {
                    var opeCurrent = Activity.CurrentSequence.AddIfSupported(DeviceOperationKind.DML_R);

                    if (opeCurrent is not null)
                    {
                        try
                        {
                            await Adapter.ConnectAsync(Adapter.Device.Model.ProtocolVersion.GetDlmsDefaultAssociationKind(),
                                                        Activity.Device.Model.CommParameters.LongOperationResponseTimeout,
                                                        CancellationToken)
                                            .ConfigureAwait(false);

                            int? resultNumber = null;
                            if (Activity.Device.Model.Supports(SequenceModelParam.SEQUENCE_MONTLY_BILLING_PROFILE_DOWNLOAD_ACTARIS_EE_DLMS))
                            {
                                MonthlyBillingProfileCaptureObjectsForActarisSL7000Downloader downloader = new MonthlyBillingProfileCaptureObjectsForActarisSL7000Downloader(this, opeCurrent);
                                await downloader.DoItAsync().ConfigureAwait(false);
                                resultNumber = downloader.ResultNumber;
                            }
                            else if (Activity.Device.Model.Supports(SequenceModelParam.SEQUENCE_MONTLY_BILLING_PROFILE_DOWNLOAD_LANDIS_EE_DLMS))
                            {
                                MonthlyLoadProfileForLandisGyrZMDDownloader downloader = new MonthlyLoadProfileForLandisGyrZMDDownloader(this, opeCurrent);
                                await downloader.DoItAsync().ConfigureAwait(false);
                                resultNumber = downloader.ResultNumber;
                            }
                            else if (Activity.Device.Model.Supports(SequenceModelParam.SEQUENCE_MONTLY_BILLING_PROFILE_DOWNLOAD_ISKRA_MT880_EE_DLMS2))
                            {
                                MonthlyBillingProfileCaptureObjectsIskraMT880Downloader downloader = new MonthlyBillingProfileCaptureObjectsIskraMT880Downloader(this, opeCurrent);
                                await downloader.DoItAsync().ConfigureAwait(false);
                                resultNumber = downloader.ResultNumber;
                            }
                            else
                            {
                                throw new NotImplementedException();
                            }

                            opeCurrent?.SetResult(DeviceOperationResult.Successful, true, null, resultNumber.HasValue ? string.Format(ResourcesHelper.GetResourceString("ResultNumber"), resultNumber.Value) : null);

                            await Adapter.DisconnectAsync(CancellationToken).ConfigureAwait(false);
                        }
                        catch (Exception ex)
                        {
                            Logger.WriteError(ex);

                            opeCurrent?.SetResultException(ex);

                            await Adapter.DisconnectAsync(force: true, CancellationToken).ConfigureAwait(false);
                        }
                    }
                }

                //Curve
                if (valuesForWriting.IsQuarterHourlyTracesToBeDownloaded.Value)
                {
                    var opeCurrent = Activity.CurrentSequence.AddIfSupported(DeviceOperationKind.DTL_R);

                    if (opeCurrent is not null)
                    {
                        try
                        {
                            await Adapter.ConnectAsync(Adapter.Device.Model.ProtocolVersion.GetDlmsDefaultAssociationKind(),
                                Activity.Device.Model.CommParameters.LongOperationResponseTimeout, CancellationToken).ConfigureAwait(false);

                            int? resultNumber = null;
                            if (Activity.Device.Model.Supports(SequenceModelParam.SEQUENCE_TRACE_PROFILE_DOWNLOAD_ACTARIS_EE_DLMS))
                            {
                                QuarterHourlyLoadProfileCaptureObjectsForActarisSL7000Downloader downloader = new QuarterHourlyLoadProfileCaptureObjectsForActarisSL7000Downloader(this, opeCurrent);
                                await downloader.DoItAsync().ConfigureAwait(false);
                                resultNumber = downloader.ResultNumber;
                            }
                            else if (Activity.Device.Model.Supports(SequenceModelParam.SEQUENCE_TRACE_PROFILE_DOWNLOAD_LANDIS_EE_DLMS))
                            {
                                QuarterHourlyLoadProfileForLandisGyrZMDDownloader downloader = new QuarterHourlyLoadProfileForLandisGyrZMDDownloader(this, opeCurrent);
                                await downloader.DoItAsync().ConfigureAwait(false);
                                resultNumber = downloader.ResultNumber;
                            }
                            else if (Activity.Device.Model.Supports(SequenceModelParam.SEQUENCE_TRACE_PROFILE_DOWNLOAD_ISKRA_MT880_EE_DLMS2))
                            {
                                QuarterHourlyLoadProfileCaptureObjectsForIskraMT880Downloader downloader = new QuarterHourlyLoadProfileCaptureObjectsForIskraMT880Downloader(this, opeCurrent);
                                await downloader.DoItAsync().ConfigureAwait(false);
                                resultNumber = downloader.ResultNumber;
                            }
                            else
                            {
                                throw new NotImplementedException();
                            }

                            opeCurrent?.SetResult(DeviceOperationResult.Successful, true, null, resultNumber.HasValue ? string.Format(ResourcesHelper.GetResourceString("ResultNumber"), resultNumber.Value) : null);

                            await Adapter.DisconnectAsync(CancellationToken).ConfigureAwait(false);
                        }
                        catch (Exception ex)
                        {
                            Logger.WriteError(ex);

                            opeCurrent?.SetResultException(ex);

                            await Adapter.DisconnectAsync(force: true, CancellationToken).ConfigureAwait(false);
                        }
                    }
                }

                //Eventi
                if (valuesForWriting.IsNonMetrologicalEventsToBeDownloaded.Value)
                {
                    var opeCurrent = Activity.CurrentSequence.AddIfSupported(DeviceOperationKind.DLE_R);

                    if (opeCurrent is not null)
                    {
                        try
                        {
                            await Adapter.ConnectAsync(Adapter.Device.Model.ProtocolVersion.GetDlmsDefaultAssociationKind(),
                                                        Activity.Device.Model.CommParameters.LongOperationResponseTimeout,
                                                        CancellationToken)
                                            .ConfigureAwait(false);

                            int? resultNumber = null;
                            if (Activity.Device.Model.Supports(SequenceModelParam.SEQUENCE_LOGBOOK_EVENTS_DOWNLOAD_ACTARIS_EE_DLMS))
                            {
                                LogbookEventsCaptureObjectsForActarisSL7000Downloader downloader = new LogbookEventsCaptureObjectsForActarisSL7000Downloader(this, opeCurrent);
                                await downloader.DoItAsync().ConfigureAwait(false);
                                resultNumber = downloader.ResultNumber;
                            }
                            else if (Activity.Device.Model.Supports(SequenceModelParam.SEQUENCE_LOGBOOK_EVENTS_DOWNLOAD_LANDIS_EE_DLMS))
                            {
                                NonMetrologicalEventsForLandisGyrZMDDownloader downloader = new NonMetrologicalEventsForLandisGyrZMDDownloader(this, opeCurrent);
                                await downloader.DoItAsync().ConfigureAwait(false);
                                resultNumber = downloader.ResultNumber;
                            }
                            else if (Activity.Device.Model.Supports(SequenceModelParam.SEQUENCE_LOGBOOK_EVENTS_DOWNLOAD_ISKRA_MT880_EE_DLMS2))
                            {
                                LogbookEventsCaptureObjectsForIskraMT880Downloader downloader = new LogbookEventsCaptureObjectsForIskraMT880Downloader(this, opeCurrent);
                                await downloader.DoItAsync().ConfigureAwait(false);
                                resultNumber = downloader.ResultNumber;
                            }
                            else
                            {
                                throw new NotImplementedException();
                            }

                            opeCurrent.SetResult(DeviceOperationResult.Successful, true, null, resultNumber.HasValue ? string.Format(ResourcesHelper.GetResourceString("ResultNumber"), resultNumber.Value) : null);

                            await Adapter.DisconnectAsync(CancellationToken).ConfigureAwait(false);
                        }
                        catch (Exception ex)
                        {
                            Logger.WriteError(ex);

                            opeCurrent?.SetResultException(ex);

                            await Adapter.DisconnectAsync(force: true, CancellationToken).ConfigureAwait(false);
                        }
                    }
                }

                if (valuesForWriting.IsPowerContractEventsToBeDownloaded.Value)
                {
                    var opeCurrent = Activity.CurrentSequence.AddIfSupported(DeviceOperationKind.DPC_R);
                    if (opeCurrent is not null)
                    {
                        try
                        {
                            throw new NotImplementedException();
                        }
                        catch (Exception ex)
                        {
                            Logger.WriteError(ex);

                            opeCurrent?.SetResultException(ex);

                            await Adapter.DisconnectAsync(force: true, CancellationToken).ConfigureAwait(false);
                        }
                    }
                }

                if (valuesForWriting.IsFirmwareEventsToBeDownloaded.Value)
                {
                    var opeCurrent = Activity.CurrentSequence.AddIfSupported(DeviceOperationKind.DFE_R);
                    if (opeCurrent is not null)
                    {
                        try
                        {
                            throw new NotImplementedException();
                        }
                        catch (Exception ex)
                        {
                            Logger.WriteError(ex);

                            opeCurrent?.SetResultException(ex);

                            await Adapter.DisconnectAsync(force: true, CancellationToken).ConfigureAwait(false);
                        }
                    }
                }

                if (valuesForWriting.IsSynchronizationEventsToBeDownloaded.Value)
                {
                    var opeCurrent = Activity.CurrentSequence.AddIfSupported(DeviceOperationKind.DSY_R);
                    if (opeCurrent is not null)
                    {
                        try
                        {
                            throw new NotImplementedException();
                        }
                        catch (Exception ex)
                        {
                            Logger.WriteError(ex);

                            opeCurrent?.SetResultException(ex);

                            await Adapter.DisconnectAsync(force: true, CancellationToken).ConfigureAwait(false);
                        }
                    }
                }

                if (valuesForWriting.IsConfigurationEventsToBeDownloaded.Value)
                {
                    var opeCurrent = Activity.CurrentSequence.AddIfSupported(DeviceOperationKind.DCO_R);
                    if (opeCurrent is not null)
                    {
                        try
                        {
                            throw new NotImplementedException();
                        }
                        catch (Exception ex)
                        {
                            Logger.WriteError(ex);

                            opeCurrent?.SetResultException(ex);

                            await Adapter.DisconnectAsync(force: true, CancellationToken).ConfigureAwait(false);
                        }
                    }
                }

                if (valuesForWriting.IsDisconnectControlEventsToBeDownloaded.Value)
                {
                    var opeCurrent = Activity.CurrentSequence.AddIfSupported(DeviceOperationKind.DDC_R);
                    if (opeCurrent is not null)
                    {
                        try
                        {
                            throw new NotImplementedException();
                        }
                        catch (Exception ex)
                        {
                            Logger.WriteError(ex);

                            opeCurrent?.SetResultException(ex);

                            await Adapter.DisconnectAsync(force: true, CancellationToken).ConfigureAwait(false);
                        }
                    }
                }

                if (valuesForWriting.IsPowerFailuresEventsToBeDownloaded.Value)
                {
                    var opeCurrent = Activity.CurrentSequence.AddIfSupported(DeviceOperationKind.DPQ_R);
                    if (opeCurrent is not null)
                    {
                        try
                        {
                            throw new NotImplementedException();
                        }
                        catch (Exception ex)
                        {
                            Logger.WriteError(ex);

                            opeCurrent?.SetResultException(ex);

                            await Adapter.DisconnectAsync(force: true, CancellationToken).ConfigureAwait(false);
                        }
                    }
                }

                if (valuesForWriting.IsQualityOfServiceEventsToBeDownloaded.Value)
                {
                    var opeCurrent = Activity.CurrentSequence.AddIfSupported(DeviceOperationKind.DFQ_R);
                    if (opeCurrent is not null)
                    {
                        try
                        {
                            throw new NotImplementedException();
                        }
                        catch (Exception ex)
                        {
                            Logger.WriteError(ex);

                            opeCurrent?.SetResultException(ex);

                            await Adapter.DisconnectAsync(force: true, CancellationToken).ConfigureAwait(false);
                        }
                    }
                }

                if (valuesForWriting.IsFraudEventsToBeDownloaded.Value)
                {
                    var opeCurrent = Activity.CurrentSequence.AddIfSupported(DeviceOperationKind.DFD_R);
                    if (opeCurrent is not null)
                    {
                        try
                        {
                            throw new NotImplementedException();
                        }
                        catch (Exception ex)
                        {
                            Logger.WriteError(ex);

                            opeCurrent?.SetResultException(ex);

                            await Adapter.DisconnectAsync(force: true, CancellationToken).ConfigureAwait(false);
                        }
                    }
                }

                if (valuesForWriting.IsDemandManagementEventsToBeDownloaded.Value)
                {
                    var opeCurrent = Activity.CurrentSequence.AddIfSupported(DeviceOperationKind.DDM_R);
                    if (opeCurrent is not null)
                    {
                        try
                        {
                            throw new NotImplementedException();
                        }
                        catch (Exception ex)
                        {
                            Logger.WriteError(ex);

                            opeCurrent?.SetResultException(ex);

                            await Adapter.DisconnectAsync(force: true, CancellationToken).ConfigureAwait(false);
                        }
                    }
                }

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