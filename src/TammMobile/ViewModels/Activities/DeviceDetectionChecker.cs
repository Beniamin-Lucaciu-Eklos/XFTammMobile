using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using TammMobile.Core;
using TammMobile.Core.Devices;
using TammMobile.Core.Devices.Models;
using TammMobile.Core.Services.Devices;
using TammMobile.Resources;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Mobile.Core.Navigation;
using Terranova.CrossPlatform.Mobile.Core.ViewModels;
using ClientResources = TammMobile.Resources.ResourcesHelper;

namespace TammMobile.ViewModels.Activities
{
    public interface IDeviceDetectionChecker
    {
        Task<bool> CheckIfActivitiesSupportedAsync(IDeviceModel model);
        Task<(bool, IDeviceModel)> CheckIfModelExpectedAsync(IdentifyReason identifyReason);
        Task<bool> CheckIfSerialNumberExpectedAsync(IDeviceIdentity identity);
        Task<bool> CheckSoftwareModulesAsync(IDeviceIdentity identity);
        Task<bool> LoadAndCheckLicensedModelsAsync(string serialNumber);
    }

    //TMBL Device Detection Checker
    public class DeviceDetectionChecker
    {
        private readonly ITrnNavigationService Navigation;
        private readonly IDeviceUnitOfWork UnitOfWork;
        private readonly string _title;

        public DeviceDetectionChecker(string title, ITrnNavigationService navigation, IDeviceUnitOfWork unitOfWork)
        {
            Navigation = navigation;
            UnitOfWork = unitOfWork;
            _title = title;
        }

        public async Task<bool> LoadAndCheckKnownMatchingModelsAsync(IDeviceIdentity identity)
        {
            KnownMatchingModels = KnownDeviceModels.Instance.FindKnownModelsBy(identity);

            if (!HasKnownMatchingModels)
            {
                string message = string.Format("MessageErrorUnknowDetectedDeviceModel".GetClientResource(), GetSerialNumberDescription(identity.SerialNumber.Value));
                UnitOfWork.Logger.WriteError(b => b.Add($"IDENTIFICATION ERROR: {message}"));
                await Navigation.ShowErrorAsync(_title, message);

                return false;
            }

            return true;
        }

        public async Task<bool> CheckSoftwareModulesByDeviceIdentityAsync(IDeviceIdentity identity)
        {
            bool isLicensed = KnownDeviceModels.IsModelLicensed(identity.Model, identity.SerialNumber.Value, identity.NonMetrologicalFirmwareVersion.Value, UnitOfWork.Context.User.CompanyId, UnitOfWork.Context.Application.SoftwareOptions);
            if (!isLicensed)
            {
                string message = string.Format("DeviceWithoutSoftwareLicenseMask".GetClientResource(), GetSerialNumberDescription(identity.SerialNumber.Value));
                UnitOfWork.Logger.WriteError(b => b.Add($"IDENTIFICATION ERROR: {message}"));
                await Navigation.ShowErrorAsync(_title, message);
                return false;
            }

            return true;
        }

        public async Task<bool> CheckIfSerialNumberExpectedForAppToAppAsync(IDeviceIdentity identity)
        {
            var application = UnitOfWork.Context.Application;

            if (application.IsAppToApp
                && !application.AppToApp.IsSerialNumberExpected(identity.SerialNumber.Value))
            {
                string message = string.Format("MessageWarningDetectedMismatchedDeviceSerialNumberMask".GetClientResource(),
                                                GetSerialNumberDescription(identity.SerialNumber.Value), application.AppToApp.IncomingData.SerialNumber);
                return await Navigation.ShowQuestionAsync(_title, message) == TrnMessageBoxResult.Yes;
            }

            return true;
        }

        public async Task<(bool, IDeviceModel)> CheckIfModelExpectedAsync(ITMDevice device, IdentifyReason identifyReason)
        {
            IDeviceModel newChosenModel = null;
            bool isSuccess = true;
            DeviceModelKind desiredModelKind;

            var application = UnitOfWork.Context.Application;

            if (application.IsAppToApp && application.AppToApp.HasSpecifiedModel)
            {
                desiredModelKind = KnownDeviceModels.Instance.GetKnownDeviceModel(application.AppToApp.IncomingData.WorkOrder.Device.ModelCode).Kind;
            }
            else
            {
                desiredModelKind = device.Model.Kind;
            }

            IDeviceModel authorizedModel = AuthorizedModels.FirstOrDefault(x => x.Kind == desiredModelKind && x.ModelVersion == DeviceModelVersionKind.Undefined);
            if (authorizedModel is null)
            {
                authorizedModel = AuthorizedModels.First();

                if ((application.IsAppToApp
                        && application.AppToApp.HasSpecifiedModel
                        && device.Model.Kind != authorizedModel.Kind)
                    || !device.CanChangeDeviceModel)
                {
                    isSuccess = false;
                    string message = string.Format(ClientResources.GetResourceString("MessageErrorMismatchedDetectedDeviceModelMask"),
                                                    authorizedModel.Kind.GetLocalizedDescription(),
                                                    device.Model.Kind.GetLocalizedDescription());

                    UnitOfWork.Logger.WriteError(b => b.Add("IDENTIFICATION ERROR: {message}"));

                    await Navigation.AskConfirmContinuationForSelectedDeviceModelKindAsync(device.Model.Kind, authorizedModel.Kind, device.SerialNumber.Value, UnitOfWork);
                }
                else
                {
                    if (identifyReason == IdentifyReason.Detect)
                    {
                        //    string message = string.Format(ResourcesHelper.FindResourceString("MessageWarningMismatchedDetectedDeviceModelContinueMask"),
                        //           ContractsResources.GetLocalizedDeviceModelName(licensedModel.Name),
                        //           ContractsResources.GetLocalizedDeviceModelName(desiredModelName));
                        //    isSuccess = MessageBoxEx.ShowQuestion(message, Title) == MessageBoxResult.Yes;
                        isSuccess = await Navigation.AskConfirmContinuationForSelectedDeviceModelKindAsync(desiredModelKind, authorizedModel.Kind, device.SerialNumber.Value, UnitOfWork);
                        if (isSuccess)
                            newChosenModel = authorizedModel;
                    }
                    else
                    {
                        isSuccess = false;
                        string message = ClientResources.GetResourceString("MessageStopDeviceModel");
                        UnitOfWork.Logger.WriteError(b => b.Add("IDENTIFICATION ERROR: {message}"));
                        await Navigation.ShowErrorAsync(_title, message);
                    }
                }
            }

            return (isSuccess, newChosenModel);
        }

        public async Task<bool> CheckIfActivitiesSupportedForAppToAppAsync(IDeviceModel model)
        {
            var application = UnitOfWork.Context.Application;

            if (application.IsAppToApp && !application.AppToApp.AreActivitiesSupportedByModel(model))
            {
                string message = string.Format("MessageErrorUnsupportedActivitiesByDetectedDeviceMask".GetClientResource(),
                                                model.Kind.GetLocalizedDescription());

                UnitOfWork.Logger.WriteError(b => b.Add($"IDENTIFICATION ERROR: {message}"));

                await Navigation.ShowErrorAsync(_title, message);

                return false;
            }

            return true;
        }

        public async Task<bool> LoadAndCheckAuthorizedModelsAsync(string serialNumber)
        {
            AuthorizedModels = KnownDeviceModels.Instance.FilterByAuthorizedModels(KnownMatchingModels, UnitOfWork.Context.User.CompanyId, UnitOfWork.Context.Application.SoftwareOptions, UnitOfWork.Context.User.SwFeatureCodes);
            if (!HasAuthorizedModels)
            {
                string message = string.Format("DeviceWithoutSoftwareLicenseMask".GetClientResource(), GetSerialNumberDescription(serialNumber));
                //TMBL !!!! IDENTIFICATION ERROR
                UnitOfWork.Logger.WriteError(b => b.Add($"IDENTIFICATION ERROR: {message}"));
                await Navigation.ShowErrorAsync(_title, message);
                return false;
            }

            return true;
        }

        private string GetSerialNumberDescription(string serialNumber)
        {
            return !serialNumber.IsNullOrWhiteSpace() ? serialNumber : "nd";
        }

        private List<IDeviceModel> KnownMatchingModels { get; set; }

        private bool HasKnownMatchingModels => KnownMatchingModels is not null && KnownMatchingModels.Count() > 0;

        private IEnumerable<IDeviceModel> AuthorizedModels { get; set; }

        private bool HasAuthorizedModels => AuthorizedModels is not null && AuthorizedModels.Count() > 0;
    }
}
