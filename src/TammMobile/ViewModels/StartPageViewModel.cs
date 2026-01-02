using Microsoft.Extensions.DependencyInjection;
using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using TammMobile.Core;
using TammMobile.Core.App;
using TammMobile.Core.Diagnostics;
using TammMobile.Core.Security;
using TammMobile.Core.Services.Configuration;
using TammMobile.Core.Services.Devices;
using TammMobile.Core.UnitsOfWork;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Diagnostics;
using Terranova.CrossPlatform.Mobile.Core.Navigation;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.TammMobile;

namespace TammMobile.ViewModels
{
    public class StartPageViewModel : TMViewModel<IConfigurationUnitOfWork>
    {
        public StartPageViewModel(ITrnNavigationService navigationService, ITMUnitOfWorkFactory<IConfigurationUnitOfWork> uowFactory)
            : base(navigationService, uowFactory)
        {
        }

        protected override async void OnNavigatedTo(Terranova.CrossPlatform.Mobile.Core.Navigation.ITrnNavigationParameters parameters)
        {
            base.OnNavigatedTo(parameters);

            await StartInvokeOnMainThreadAsync(StartAsync);
        }

        //TMBL App Nav Start Page
        public async Task StartAsync()
        {
            try
            {
                CancellationToken cancellationToken = CancellationToken.None;

                await UnitOfWork.Context.ClearAsync();

                await UnitOfWork.LoadAndConsolidateAppSettingsAsync(cancellationToken);

                if (UnitOfWork.Context.Application.IsAppToApp)
                {
                    await StartAppToAppAsync(cancellationToken);
                }
                else
                {
                    await StartStandAloneAppAsync(cancellationToken);
                }
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                await Navigation.ShowErrorAsync(ex);
                await Navigation.NavigateToStartPageAsync();
            }
        }

        //TMBL App Nav StartAppToApp
        private async Task StartAppToAppAsync(CancellationToken cancellationToken)
        {
            UnitOfWork.Context.SwitchStage(TMStageKind.None, TammMobileHandHeldRequestSource.WorkOrder);

            var appToApp = UnitOfWork.Context.Application.AppToApp;
            try
            {
                using (UnitOfWork.HoldConnection())
                {
                    if (await appToApp.TerminateIfNotExecutedAsync(ValidateConfigurationAppToAppAsync(cancellationToken), UnitOfWork.Context))
                        return;

                    if (appToApp.TerminateIfNotExecuted(appToApp.TryValidateAndDecodeIncoming(UnitOfWork.Context.Application.Options.WFMCode), UnitOfWork.Context))
                        return;
                }

                using (var uowLogin = UnitOfWork.Context.Services.GetRequiredService<ITMUnitOfWorkFactory<ILoginUnitOfWork>>().Create().Value)
                {
                    uowLogin.Name = UnitOfWork.Name;

                    if (await appToApp.TerminateIfNotExecutedAsync(appToApp.LoginAsync(uowLogin, cancellationToken), UnitOfWork.Context))
                        return;
                }

                bool isAuthorizedProfile = UnitOfWork.Context.User.SwFeatureCodes?.Any(x => x == TMSwFeatureCodes.Main_App2AppWorkOrder_STWO) ?? false;
                if (!isAuthorizedProfile)
                {
                    appToApp.TerminateIfNotExecuted(AppToAppExecutionResult.UnauthorizedProfile, UnitOfWork.Context);
                    return;
                }

                appToApp.BuildOutcome(UnitOfWork.Context);

                using var uowDevice = UnitOfWork.Context.Services.GetRequiredService<ITMUnitOfWorkFactory<IDeviceUnitOfWork>>().Create().Value;

                var opeParameters = ActivityPagesHelper.BuildActivityPageParameters(uowDevice.Context.Application.PlatformService.IncomingData,
                                                                                    uowDevice.Context.Application.PlatformService.OutcomingData,
                                                                                    uowDevice);

                string activityPageName = ActivityPagesHelper.GetWorkOrderActivityPage(uowDevice.Context.Application.PlatformService.IncomingData.ActivityCode,
                                                                                        uowDevice.Context.Application.PlatformService.IncomingData.WorkOrder);

                if (!activityPageName.IsNullOrWhiteSpace())
                {
                    await Navigation.NavigateAsRootToAsync(activityPageName, opeParameters);
                }
                else
                {
                    appToApp.TerminateIfNotExecuted(AppToAppExecutionResult.AbsentOrMalformedWorkOrder, UnitOfWork.Context);
                }
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                appToApp?.TerminateIfNotExecuted(AppToAppExecutionResult.UnexpectedErrorInTheApplication, UnitOfWork.Context);
            }
        }

        //TMBL App Nav StartStandAlone
        private async Task StartStandAloneAppAsync(CancellationToken cancellationToken)
        {
            UnitOfWork.Context.SwitchStage(TMStageKind.None, TammMobileHandHeldRequestSource.StandAlone);

            var configurationCheckResult = await ValidateConfigurationAsync(cancellationToken);

            if (configurationCheckResult.Status != ConfigurationCheckStatus.ConfigurationDone)
            {
                var errorMessage = configurationCheckResult.ErrorMessage;

                UnitOfWork.Logger.WriteEntry(TMLogTag.ConfigurationCheck, null, TrnLogEntryResult.Fail, errorMessage);

                await Navigation.ShowMessageAsync(UnitOfWork.Context.Application.Title, errorMessage);

                await Navigation.NavigateToSettingsPageAsync();
            }
            else
            {
                await Navigation.NavigateToLoginPageAsync();
            }
        }

        private async Task<ConfigurationCheckResult> ValidateConfigurationAsync(CancellationToken cancellationToken)
        {
            var result = await UnitOfWork.CheckConfigurationAsync(ConfigurationCheckModes.WebServiceAddress
                                                                    | ConfigurationCheckModes.InitialConfiguration, cancellationToken);
            return result;
        }

        private async Task<AppToAppExecutionResult> ValidateConfigurationAppToAppAsync(CancellationToken cancellationToken)
        {
            var result = await ValidateConfigurationAsync(cancellationToken);
            return result.Status == ConfigurationCheckStatus.ConfigurationDone
                                        ? AppToAppExecutionResult.Executed
                                        : AppToAppExecutionResult.ApplicationNotConfigured;
        }

        public override void Destroy()
        {
            base.Destroy();
        }
    }
}