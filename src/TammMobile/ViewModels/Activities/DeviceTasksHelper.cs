using System;
using System.Threading;
using System.Threading.Tasks;
using TammMobile.Comm.Device;
using TammMobile.Core;
using TammMobile.Core.Activities;
using TammMobile.Core.Devices;
using TammMobile.Core.Devices.Comm;
using TammMobile.Core.Diagnostics;
using TammMobile.Core.Security;
using TammMobile.Core.Services.DataReadings;
using TammMobile.Core.Services.Devices;
using TammMobile.Core.UnitsOfWork;
using TammMobile.Events;
using TammMobile.Resources;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Tap;
using Terranova.CrossPlatform.Mobile.Core.Navigation;

namespace TammMobile.ViewModels.Activities;

public static class DeviceTasksHelper
{
    //TMBL Device Identify And Read
    public static async Task<TrnTaskOutcome<DeviceIdentificationOutcome>> IdentifyAndReadDeviceAsync
    (
        IDeviceIdentificationInfo identificationInfo,
        SequenceModelParam smpRead,
        IDeviceActivityPerformerViewModel performer,
        IDeviceUnitOfWork uow,
        ITrnNavigationService navigation,
        CancellationToken cancellationToken
    )
    {
        uow.Logger.WriteTrace(nameof(IdentifyAndReadDeviceAsync), TMLogTag.DeviceActivity);

        try
        {
            IDeviceModel desiredModel = identificationInfo.DeviceModel;

            IDeviceModel currentModel = identificationInfo.IdentifyReason == IdentifyReason.Detect
                                            ? desiredModel
                                            : uow.Context.Stage.Device.Model;

            var communicator = uow.Context.Comm.Communicator;
            using (var holder = await communicator.GetExclusiveAccessAsync(performer, performer))
            {
                try
                {
                    await holder.Context.StopBackgroundWorksAsync();

                    IDeviceDetector detector = new DeviceDetector(nameof(IdentifyAndReadDeviceAsync), navigation, uow);

                    IDeviceIdentificationInfo detectInfo = identificationInfo.Clone();
                    detectInfo.SerialNumber = identificationInfo.SerialNumber;
                    detectInfo.DeviceModel.Acquire(currentModel);

                    if (uow.Context.Stage.Device.Keys.Kind == DeviceSecurityKeysSourceKind.Downloaded
                        && detectInfo.IdentifyReason != IdentifyReason.Detect)
                    {
                        detectInfo.MustDownloadKeys = false;
                    }

                    if (currentModel.Supports(TammDeviceFieldModelParam.SKIP_PUBLIC_IDENTIFICATION))
                        await detector.DetectAndValidateDeviceWithNoPublicProfileAsync(detectInfo, holder, communicator);
                    else
                        await detector.DetectAndValidateAsync(detectInfo, holder, communicator);

                    ITMDevice detectedDevice = holder.Context.Adapter?.Device;

                    if (detectedDevice is null || detectedDevice.CommSessionData.IdentificationCanceled)
                    {
                        return new TrnTaskOutcome<DeviceIdentificationOutcome>(new TrnCanceledException());
                    }

                    if (!detectedDevice.CommSessionData.IsConnected)
                    {
                        return new TrnTaskOutcome<DeviceIdentificationOutcome>(new TrnCanceledException());
                    }

                    uow.Context.Stage.Device.Acquire(detectedDevice);

                    IDeviceActivity readDiagnosticsActivity = await ReadContentAsync(holder, uow.Context.Stage, smpRead, uow, navigation);

                    if (readDiagnosticsActivity.ValuesForWriting.IsTotalizersReadingsToBeDownloaded.Value)
                    {
                        await ReconciliateDataSearchResultAsync(navigation, uow, uow.Context.Stage.Device, readDiagnosticsActivity.ValuesForWriting, cancellationToken)
                                .ConfigureAwait(false);
                    }

                    await holder.Context.StartOrResumeBackgroundWorksAsync();

                    return new TrnTaskOutcome<DeviceIdentificationOutcome>(new DeviceIdentificationOutcome
                    {
                        Device = detectedDevice,
                        ActivityForReading = readDiagnosticsActivity
                    });
                }
                catch (Exception ex)
                {
                    _ = ex;
                    throw;
                }
            }
        }
        catch (Exception ex)
        {
            uow.Logger.WriteError(ex);
            await navigation.ShowErrorAsync(ex);
            return new TrnTaskOutcome<DeviceIdentificationOutcome>(ex);
        }
    }

    private static async Task<IDeviceActivity> ReadContentAsync
    (
        IDeviceCommContextHolder holder,
        ITMStage stage,
        SequenceModelParam smpRead,
        IDeviceUnitOfWork uow,
        ITrnNavigationService navigation
    )
    {
        try
        {
            IDeviceActivity activityForReading = stage.CreateActivityIfNeeded(DeviceActivityCode.ReadDiagnostics);
            IDeviceSequence sequenceForReading = activityForReading.CreateSequenceIfNeededAndMakeCurrent(smpRead);

            activityForReading.ClearSequence(sequenceForReading.Id, true);

            if (activityForReading.StartDate is null)
                activityForReading.StartDate = DateTime.Now;

            string title = "ReadingDevice".GetClientResource();

            ITrnTask<Exception> tReadDeviceData = DeviceActivityTaskFactory.Create(activityForReading, holder.Context.Adapter);

            var readResult = await navigation.ShowProgressAsync(tReadDeviceData, uow);

            if (!readResult.Canceled)
            {
                if (readResult.IsSuccess)
                {
                    activityForReading.ReconciliateSequenceResult(sequenceForReading.Id);
                }
                else
                    throw readResult.Exception;
            }

            return activityForReading;
        }
        catch (Exception ex)
        {
            _ = ex;
            throw;
        }
    }

    public static async Task ReconciliateDataSearchResultAsync(ITrnNavigationService navigationService, ITMUnitOfWork uow, ITMDevice device, IDeviceValues valuesForWriting, CancellationToken cancellationToken)
    {
        using (var taskSaveAndExportDeviceData = new SaveAndExportDeviceDataTask(uow, device, valuesForWriting))
        {
            await navigationService.ShowProgressAsync(taskSaveAndExportDeviceData, uow).ConfigureAwait(false);
        }

        TMContentEvent.ResolveAndPublish
        (
            new TMContentEventPayload
            {
                TargetContent = TMContentEvent.DataArchiveTargetContent,
                RefreshRequested = true
            }
        );
    }
}
