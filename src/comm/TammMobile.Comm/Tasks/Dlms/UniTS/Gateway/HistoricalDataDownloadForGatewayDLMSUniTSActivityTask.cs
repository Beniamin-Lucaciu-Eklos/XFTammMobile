using System;
using System.Threading.Tasks;
using TammMobile.Comm.Dlms;
using TammMobile.Comm.Tasks.Dlms.Readings;
using TammMobile.Comm.Tasks.Dlms.Readings.Enrolling;
using TammMobile.Core.Activities;
using TammMobile.Core.Devices;
using Terranova.CrossPlatform.Core.Abstractions.Tap;
using ClientResources = TammMobile.Resources.ResourcesHelper;

namespace TammMobile.Comm.Tasks.Dlms.UniTS.Gateway
{
    public class HistoricalDataDownloadForGatewayDLMSUniTSActivityTask : DLMSHistoricalDataDownloadActivityTask
    {
        public HistoricalDataDownloadForGatewayDLMSUniTSActivityTask(DLMSDeviceAdapter adapter, IDeviceActivity activity)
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

                if (valuesForWriting.IsNotEnrolledListToBeDownloaded.Value)
                {
                    var opeCurrent = Activity.CurrentSequence.AddIfSupported(DeviceOperationKind.NED_R);

                    if (opeCurrent is not null)
                    {
                        try
                        {
                            int? resultNumber = null;
                            NotEnrolledDetectedDevicesListForUniTSDownloader downloader = new (this, opeCurrent);
                            await downloader.DoItAsync().ConfigureAwait(false);
                            resultNumber = downloader.ResultNumber;
                        }
                        catch (Exception ex)
                        {
                            Logger.WriteError(ex);

                            opeCurrent?.SetResultException(ex);
                        }
                    }
                }

                if (valuesForWriting.IsEnrolledListToBeDownloaded.Value)
                {
                    var opeCurrent = Activity.CurrentSequence.AddIfSupported(DeviceOperationKind.EDL_R);

                    if (opeCurrent is not null)
                    {
                        try
                        {
                            int? resultNumber = null;
                            EnrolledDetectedDevicesListForUniTSDownloader downloader = new (this, opeCurrent);
                            await downloader.DoItAsync().ConfigureAwait(false);
                            resultNumber = downloader.ResultNumber;
                        }
                        catch (Exception ex)
                        {
                            Logger.WriteError(ex);

                            opeCurrent?.SetResultException(ex);
                        }
                    }
                }

                if (valuesForWriting.IsWhiteListToBeDownloaded.Value)
                {
                    var opeCurrent = Activity.CurrentSequence.AddIfSupported(DeviceOperationKind.WHL_R);

                    if (opeCurrent is not null)
                    {
                        try
                        {
                            int? resultNumber = null;
                            WhiteListDevicesForUniTSDownloader downloader = new (this, opeCurrent);
                            await downloader.DoItAsync().ConfigureAwait(false);
                            resultNumber = downloader.ResultNumber;
                        }
                        catch (Exception ex)
                        {
                            Logger.WriteError(ex);

                            opeCurrent?.SetResultException(ex);
                        }
                    }
                }

                if (valuesForWriting.IsBlackListToBeDownloaded.Value)
                {
                    var opeCurrent = Activity.CurrentSequence.AddIfSupported(DeviceOperationKind.BLL_R);

                    if (opeCurrent is not null)
                    {
                        try
                        {
                        }
                        catch (Exception ex)
                        {
                            Logger.WriteError(ex);

                            opeCurrent?.SetResultException(ex);
                        }
                    }
                }

                return new TrnTaskOutcome<Exception>(null);
            }
            catch (Exception ex)
            {
                Logger.WriteError(ex);

                return new TrnTaskOutcome<Exception>(ex);
            }
            finally
            {
                await Adapter.DisconnectAsync(force: false, CancellationToken).ConfigureAwait(false);
            }
        }

        protected override void PreparePendingOperations()
        {
            throw new NotImplementedException();
        }
    }
}
