using System;
using System.Threading;
using System.Threading.Tasks;
using TammMobile.Comm.Device;
using TammMobile.Core;
using TammMobile.Core.Activities;
using TammMobile.Core.Data;
using TammMobile.Core.Devices;
using TammMobile.Core.Devices.Comm;
using TammMobile.Core.Devices.Models;
using TammMobile.Core.Devices.Models.Helpers;
using TammMobile.Core.Diagnostics;
using TammMobile.Core.Security;
using TammMobile.Core.Services.Devices;
using TammMobile.Core.UIHelpers;
using TammMobile.Resources;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Tap;
using Terranova.CrossPlatform.Mobile.Core.Navigation;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Devices;

namespace TammMobile.ViewModels.Activities
{
    public interface IDeviceDetector
    {
        Task<bool> DetectAndValidateAsync
        (
            IDeviceIdentificationInfo identificationInfo,
            IDeviceCommContextHolder holder,
            IDeviceCommunicator communicator
        );

        Task<bool> DetectAndValidateDeviceWithNoPublicProfileAsync
        (
            IDeviceIdentificationInfo identificationInfo,
            IDeviceCommContextHolder holder,
            IDeviceCommunicator communicator
        );
    }

    public class DeviceDetector : IDeviceDetector
    {
        private readonly string _title;

        private ITMStage _stage { get; }

        private ITMDevice _device => _stage.Device;

        private readonly ITrnNavigationService Navigation;
        private readonly IDeviceUnitOfWork UnitOfWork;
        private readonly DeviceDetectionChecker Checker;

        public DeviceDetector(string id, ITrnNavigationService navigation, IDeviceUnitOfWork unitOfWork)
        {
            _title = "DetectingDevice".GetClientResource();

            Navigation = navigation;
            UnitOfWork = unitOfWork;

            _stage = new TMStage(id, UnitOfWork.Context.User, UnitOfWork.Logger);

            Checker = new DeviceDetectionChecker(_title, navigation, UnitOfWork);
        }

        private void InitializeDevice(IDeviceIdentificationInfo identificationInfo)
        {
            if (identificationInfo.IdentifyReason == IdentifyReason.Write)
            {
                if (!identificationInfo.SerialNumber.IsNullOrWhiteSpace())
                    _device.SerialNumber.SetValue(identificationInfo.SerialNumber);
                else
                    _device.SerialNumber.Invalidate();
            }

            _device.Model.Acquire(identificationInfo.DeviceModel);
            _device.Keys.Acquire(identificationInfo.Keys);
            _device.CanChangeDeviceModel = identificationInfo.CanChangeDeviceModel;
            _device.CommSessionData.CurrentBaudRate = identificationInfo.SelectedBaudRate;
        }

        //TMBL Device Detect And Validate
        public async Task<bool> DetectAndValidateAsync
        (
            IDeviceIdentificationInfo identificationInfo,
            IDeviceCommContextHolder holder,
            IDeviceCommunicator communicator
        )
        {
            IDeviceModel newChosenModel = null;
            bool mustDownloadKeys = identificationInfo.IdentifyReason == IdentifyReason.Detect ? identificationInfo.MustDownloadKeys : false;

            InitializeDevice(identificationInfo);

            bool isSuccess = false;

            while (true)
            {
                UnitOfWork.Logger.WriteTrace($"{nameof(DetectAndValidateAsync)} {_device.Model.Kind}", TMLogTag.DeviceActivity);

                await holder.Context.UseDeviceAsync(_device);

                isSuccess = await DetectDeviceAsync(holder.Context.Adapter);

                if (!isSuccess)
                {
                    if (identificationInfo.IdentifyReason == IdentifyReason.Detect)
                    {
                        await ForgetIdentifiedDeviceAsync(holder, UnitOfWork.Context.Stage, null);
                    }
                    else
                    {
                        _device.CommSessionData.IsConnected = false;
                        await holder.Context.UseDeviceAsync(_device);
                    }
                    break;
                }

                if (identificationInfo.IdentifyReason == IdentifyReason.Detect)
                {
                    // 1) Ricavare i modelli conosciuti che matchano in qualche modo con l'identificativo e il protocollo
                    if (isSuccess)
                        isSuccess = await Checker.LoadAndCheckKnownMatchingModelsAsync(_device);

                    if (!isSuccess)
                        UnitOfWork.Logger.WriteError($"Unknown device: {_device.Model.Kind} with serial number {_device.SerialNumber.Value}", TMLogTag.DeviceActivity);

                    // 2) Filtrare i modelli che matchano con i moduli sw abilitati e la profilazione
                    if (isSuccess)
                        isSuccess = await Checker.LoadAndCheckAuthorizedModelsAsync(_device.SerialNumber.Value);

                    if (!isSuccess)
                    {
                        string neededModule = _device.Model.DeviceModules.ValueToString();
                        string authorizationMessage = null;
                        string moduleMessage = null;

                        if (!UnitOfWork.Context.Application.SoftwareOptions.IsEnabled(UnitOfWork.Context.User.CompanyId, neededModule))
                        {
                            moduleMessage = $"Needed modules {_device.Model.DeviceModules.ValueToString()}.";
                        }
                        else
                        {
                            authorizationMessage = SoftwareFeaturesHelper.IsProfilingEnabled(UnitOfWork.Context.User.CompanyId, UnitOfWork.Context.Application.SoftwareOptions)
                                                    ? $"Needed profile code {_device.Model.SwFeature}."
                                                    : null;
                        }

                        UnitOfWork.Logger.WriteError(b =>
                            b.Add($"Not authorized device: {_device.Model.Kind} with serial number {_device.SerialNumber.Value}).")
                            .Add(moduleMessage)
                            .Add(authorizationMessage)
                            .AddTag(TMLogTag.DeviceActivity));
                    }

                    // 3) Verificare che il model sia quello previsto, altrimenti chiedere conferma (se non in AppToApp con modello specificato)
                    if (isSuccess)
                    {
                        var checkOutcome = await Checker.CheckIfModelExpectedAsync(_device, identificationInfo.IdentifyReason);
                        isSuccess = checkOutcome.Item1;
                        newChosenModel = checkOutcome.Item2;

                        if (!isSuccess)
                        {
                            break;
                        }

                        if (isSuccess && newChosenModel is not null)
                        {
                            _device.Model.Acquire(newChosenModel);
                            _device.Keys.Acquire(identificationInfo.Keys);
                            mustDownloadKeys = identificationInfo.MustDownloadKeys;
                            continue;
                        }
                    }

                    if (isSuccess)
                    {
                        if (mustDownloadKeys)
                        {
                            isSuccess = await DownloadKeysIfNeededAsync(_device, UnitOfWork, Navigation);

                            if (isSuccess)
                                mustDownloadKeys = false;
                        }

                        if (isSuccess)
                            isSuccess = await ReadFirmwareVersionsIfNeededAsync(holder);

                        if (isSuccess)
                        {
                            newChosenModel = TryApplyVersioning(_device);
                            if (newChosenModel is not null)
                            {
                                UnitOfWork.Logger.WriteInfo($"{nameof(DetectAndValidateAsync)} Applied versioning to {newChosenModel.Kind} - {newChosenModel.ModelVersion}", TMLogTag.DeviceActivity);
                                _device.Model.Acquire(newChosenModel);
                                continue;
                            }
                        }
                    }

                    // 4) Verificare se i dati rilevati sul meter sono coperti dai moduli sw abilitati (regole custom per ciascun modello)
                    if (isSuccess)
                        isSuccess = await Checker.CheckSoftwareModulesByDeviceIdentityAsync(_device);

                }

                // 6) Se siamo in un fase di Scrittura o Refresh, verificare che la matricola rilevata corrisponda con quella di inizio Attività (fase di Detect)
                if (isSuccess && identificationInfo.IdentifyReason != IdentifyReason.Detect)
                {
                    if (!UnitOfWork.Context.Stage.Device.SerialNumber.Value.IsNullOrWhiteSpace()
                        && !_device.SerialNumber.Value.IsNullOrWhiteSpace()
                        && UnitOfWork.Context.Stage.Device.SerialNumber.Value != _device.SerialNumber.Value)
                    {
                        string message = string.Format("MessageErrorDetectedMismatchedDeviceSerialNumberMask".GetClientResource(),
                            _device.SerialNumber.Value, UnitOfWork.Context.Stage.Device.SerialNumber.Value);
                        await Navigation.ShowErrorAsync(message);

                        isSuccess = false;
                    }
                }

                //7) Se siamo in AppToApp verifico eventuali dati di incoming
                if (isSuccess && UnitOfWork.Context.Application.IsAppToApp)
                {
                    if (identificationInfo.IdentifyReason == IdentifyReason.Detect)
                        isSuccess = await Checker.CheckIfSerialNumberExpectedForAppToAppAsync(_device);

                    if (isSuccess)
                        isSuccess = await Checker.CheckIfActivitiesSupportedForAppToAppAsync(_device.Model);
                }

                _device.CommSessionData.IsConnected = isSuccess;
                
                break;
            }

            if (isSuccess)
            {
                UnitOfWork.Logger.WriteInfo($"{nameof(DetectAndValidateAsync)} Using model {_device.Model.Kind} - {_device.Model.ModelVersion}", TMLogTag.DeviceActivity);
            }

            return isSuccess;
        }

        public async Task<bool> DetectAndValidateDeviceWithNoPublicProfileAsync
        (
            IDeviceIdentificationInfo identificationInfo,
            IDeviceCommContextHolder holder,
            IDeviceCommunicator communicator
        )
        {
            UnitOfWork.Logger.WriteTrace(nameof(DetectAndValidateDeviceWithNoPublicProfileAsync), TMLogTag.DeviceActivity);

            IDeviceModel newChosenModel = null;
            bool mustDownloadKeys = identificationInfo.IdentifyReason == IdentifyReason.Detect ? identificationInfo.MustDownloadKeys : false;

            InitializeDevice(identificationInfo);

            bool isSuccess = false;

            while (true)
            {
                await holder.Context.UseDeviceAsync(_device);

                isSuccess = await DetectDeviceAsync(holder.Context.Adapter);

                if (isSuccess)
                    isSuccess = await Checker.LoadAndCheckKnownMatchingModelsAsync(_device);

                if (isSuccess)
                    isSuccess = await Checker.LoadAndCheckAuthorizedModelsAsync(_device.SerialNumber.Value);

                if (isSuccess)
                {
                    _device.Model.Acquire(newChosenModel);
                    _device.Keys.Acquire(identificationInfo.Keys);
                    _device.SerialNumber.Value = identificationInfo.SerialNumber;

                    mustDownloadKeys = identificationInfo.MustDownloadKeys;
                }

                if (isSuccess && identificationInfo.IdentifyReason == IdentifyReason.Detect)
                {
                    if (mustDownloadKeys)
                    {
                        isSuccess = await DownloadKeysIfNeededAsync(_device, UnitOfWork, Navigation);

                        if (isSuccess)
                            mustDownloadKeys = false;
                    }
                }

                if (isSuccess)
                    isSuccess = await Checker.CheckSoftwareModulesByDeviceIdentityAsync(_device);

                if (isSuccess)
                    isSuccess = await Checker.CheckIfActivitiesSupportedForAppToAppAsync(_device.Model);

                _device.CommSessionData.IsConnected = isSuccess;

                break;
            }

            return isSuccess;
        }

        //TMBL Device Detect
        private async Task<bool> DetectDeviceAsync(IDeviceAdapter adapter)
        {
            while (true)
            {
                ITrnTask<Exception> tIdentify = DeviceActivityTaskFactory.CreateForIdentifying(adapter);

                TrnTaskOutcome<Exception> identifyResult = await Navigation.ShowProgressAsync(tIdentify, UnitOfWork);

                if (identifyResult.Canceled)
                {
                    _device.CommSessionData.IdentificationCanceled = true;
                    return false;
                }
                else if (identifyResult.Exception is not null)
                {
                    if (identifyResult.Exception.GetType() == typeof(DeviceComPortIOException))
                    {
                        var dlgCommDeviceSelection = await Navigation.ShowCommDeviceSelectionDialogAsync();
                        if (!dlgCommDeviceSelection.Outcome.IsNullOrWhiteSpace())
                        {
                            var options = UnitOfWork.Context.Application.Options.GetOptions();

                            options.SerializedCommDevice = dlgCommDeviceSelection.Outcome;

                            adapter.UpdateSerializedCommDevice(options.SerializedCommDevice);

                            using (UnitOfWork.HoldConnection())
                            {
                                await UnitOfWork.DbService.SaveAppSettingsAsync(options, CancellationToken.None).ConfigureAwait(false);
                            }

                            continue;
                        }
                        else
                            return false;
                    }
                    else
                    {
                        UnitOfWork.Logger.WriteError(b => b.Add($"IDENTIFICATION ERROR: {identifyResult.Exception}"));
                        await Navigation.ShowErrorAsync(_title, identifyResult.Exception);
                        return false;
                    }
                }

                return true;
            }
        }

        public static async Task ForgetIdentifiedDeviceAsync(IDeviceCommContextHolder holder, ITMStage stage, TimeSpan? timeout)
        {
            await holder.Context.ForgetAdaptersAndProxiesAsync();
            stage.Device.CommSessionData.Clear();
        }

        private static IDeviceModel TryApplyVersioning(IDeviceIdentity target)
        {
            if (!target.Model.SupportsVersioning)
                return null;

            IDeviceModel newVersionedModel = null;

            IDeviceModel model = target.Model;

            if (model.Kind == DeviceModelKind.SamgasRseGsm
                || model.Kind == DeviceModelKind.SamgasRse169
                || model.Kind == DeviceModelKind.SamgasRseNBIoT)
            {
                newVersionedModel = SamgasRSEHelper.TryApplyVersioning(target);
            }
            //else if (model.Kind == DeviceModelKind.CewePrometer)
            //    newVersionedModel = CeweModelsHelper.TryApplyVersioning(target);
            //else if (model.Kind == DeviceModelKind.METERSIT_DOMUSNEXT_169_IEC || model.Kind == DeviceModelKind.METERSIT_DOMUSNEXT_GSM_IEC)
            //    newVersionedModel = MetersitDomusNextHelper.TryApplyVersioning(target);
            else if (model.Kind == DeviceModelKind.FiorentiniSsmAquoEv
                     || model.Kind == DeviceModelKind.FiorentiniSsmIcon250Lte
                     || model.Kind == DeviceModelKind.FiorentiniSsmIconNBIoT)
            {
                newVersionedModel = FiorentiniHelper.TryApplyVersioning(target);
            }
            else if (model.Kind == DeviceModelKind.MeterItaliaEg4Ef4Gsm)
            {
                newVersionedModel = MeterItaliaHelper.TryApplyVersioning(target);
            }
            else if (model.Kind == DeviceModelKind.MetersitDomusNextNBIoTDlms
                     || model.Kind == DeviceModelKind.MetersitDomusNextNBIoTIec
                     || model.Kind == DeviceModelKind.MetersitDomusNextGprsIec
                     || model.Kind == DeviceModelKind.MetersitDomusNextGprsDlms)
            {
                newVersionedModel = MetersitDomusNextHelper.TryApplyVersioning(target);
            }
            else if (model.Kind == DeviceModelKind.ItronGallusNet
                     || model.Kind == DeviceModelKind.ItronGallusSvg)
            {
                newVersionedModel = ItronHelper.TryApplyVersioning(target);
            }
            else if (model.Kind == DeviceModelKind.MetrixMx3000)
            {
                newVersionedModel = MetrixHelper.TryApplyVersioning(target);
            }

            return newVersionedModel;
        }

        private static async Task<bool> DownloadKeysIfNeededAsync(ITMDevice device, IDeviceUnitOfWork uow, ITrnNavigationService navigation)
        {
            if (device.Model.Supports(TammDeviceFieldModelParam.SECURITY_KEYS_FOR_COMMUNICATION))
            {
                uow.Logger.WriteTrace($"Downloading keys for {device.Model.Kind} with serial number {device.SerialNumber.Value}", TMLogTag.DeviceActivity);

                var keysFilter = device.GetSecurityKeyFilters();

                ITammMobileActivityInfoV1 activityInfo = MdmWebApiMappingHelper.BuildTammMobileActivityInfoV1
                (
                    device.SerialNumber.Value, null, device.Model, uow.Context.Stage.RequestSource, null, null, null, null
                );

                var result = await uow.DownloadDeviceSecurityKeysAsync(device.Model.Service, keysFilter, activityInfo, navigation);

                bool hasKeys = false;
                if (result.IsSuccess)
                {
                    var downloadedKeysFromServer = DeviceSecurityKeys.Create(result.Outcome, DeviceSecurityKeysSourceKind.Downloaded);

                    hasKeys = downloadedKeysFromServer.HasKeys(device.Model.SecurityKeysKindMandatoryItems);

                    if (hasKeys)
                    {
                        device.Keys.AcquireValidKeysOnly(downloadedKeysFromServer);
                        uow.Logger.WriteInfo(b => b.Add("One set of keys acquired from Server"));
                    }
                }

                if (!hasKeys)
                {
                    uow.Logger.WriteInfo(b => b.Add($"No keys acquired from Server with filters:{keysFilter.TrySerializeAsJson(uow.Context)}"));
                    await navigation.ShowErrorAsync("General_Error".GetClientResource(), "NoDeviceSecurityKeyReceived".GetClientResource());
                }

                return hasKeys;
            }

            return true;
        }

        private async Task<bool> ReadFirmwareVersionsIfNeededAsync(IDeviceCommContextHolder holder)
        {
            if (_device.Model.Supports(TammDeviceFieldModelParam.IDENTIFICATION_BY_FIRMWARE_VERSION))
            {
                IDeviceActivity activityReadFirmware = _stage.CreateTemporaryActivity(DeviceActivityCode.ReadDiagnostics);
                activityReadFirmware.CreateSequenceIfNeededAndMakeCurrent(SequenceModelParam.SEQUENCE_DEFAULT);

                ITrnTask<Exception> tReadFirmware = DeviceActivityTaskFactory.CreateForReadingFirmwareOrDefault(activityReadFirmware, holder.Context.Adapter);

                if (tReadFirmware is not null)
                {
                    TrnTaskOutcome<Exception> readFirmwareResult = await Navigation.ShowProgressAsync(tReadFirmware, UnitOfWork);

                    if (readFirmwareResult.Canceled)
                    {
                        _device.CommSessionData.IdentificationCanceled = true;
                        return false;
                    }
                    else if (readFirmwareResult.Exception is not null)
                    {
                        UnitOfWork.Logger.WriteError(b => b.Add($"IDENTIFICATION ERROR: {readFirmwareResult.Exception.Message}"));
                        await Navigation.ShowErrorAsync(_title, readFirmwareResult.Exception);
                        return false;
                    }
                }
            }

            return true;
        }
    }
}