using System;
using System.Threading.Tasks;
using TammMobile.App;
using TammMobile.Core.Activities;
using TammMobile.Core.Devices.Models;
using TammMobile.Core.Services.Configuration;
using TammMobile.Core.Services.Web;
using TammMobile.Core.UnitsOfWork;
using TammMobile.Resources;
using TammMobile.ViewModels;
using TammMobile.ViewModels.Devices;
using TammMobile.ViewModels.Devices.Electric.GME;
using TammMobile.ViewModels.Devices.Electric.SMPR;
using TammMobile.ViewModels.Devices.Electric.SMPR.Simulation;
using TammMobile.ViewModels.Devices.Electric.SMPR.WorkForceActivities;
using TammMobile.Views;
using TammMobile.Views.Cards.Gas;
using TammMobile.Views.Devices;
using TammMobile.Views.Devices.Electric.GME;
using TammMobile.Views.Devices.Electric.SMPR;
using TammMobile.Views.Devices.Electric.SMPR.WorkForceActivities;
using TammMobile.Views.Devices.Gas.Communication;
using TammMobile.Views.Devices.Water.Configurator.Communication;
using Terranova.CrossPlatform.Mobile.Core.Navigation;
using Terranova.CrossPlatform.Mobile.Core.ViewModels;
using Terranova.CrossPlatform.Mobile.MVVM.Common;

namespace TammMobile;

public static class TMDialogServiceExtensions
{
    public static Task<TrnMessageBoxResult> ShowErrorAsync(this ITrnNavigationService dialog, Exception ex)
    {
        return dialog.ShowErrorAsync("General_Error".GetClientResource(), ex);
    }

    public static Task<TrnMessageBoxResult> ShowErrorAsync(this ITrnNavigationService dialog, string message)
    {
        return dialog.ShowErrorAsync("General_Error".GetClientResource(), message);
    }

    public static Task<ITrnDialogOutcome> ShowDeviceOperationsOutcomePageAsync(this ITrnNavigationService dialog, ProceedEventArgs executionResult)
    {
        string pageName = nameof(DeviceOperationsOutcomePage);

        var parameters = new DeviceOperationsOutcomeNavigationParameters(pageName, executionResult);

        return dialog.ShowDialogAsync(pageName, parameters);
    }

    public static Task<ITrnDialogOutcome> ShowVersionPageAsync(this ITrnNavigationService dialog)
    {
        string pageName = nameof(AppVersionPage);
        var parameters = BuildDialogParameters(pageName);
        return dialog.ShowDialogAsync(pageName, parameters);
    }

    public static Task<ITrnDialogOutcome<IDeviceIdentificationInfo>> ShowDeviceConnectorDialogAsync(this ITrnNavigationService dialog, IDeviceIdentificationInfo identificationInfo)
    {
        string pageName = nameof(DeviceConnectorDialog);
        var parameters = BuildDialogParameters(pageName);
        parameters.Add(nameof(IDeviceIdentificationInfo), identificationInfo);
        return dialog.ShowDialogAsync<IDeviceIdentificationInfo>(pageName, parameters);
    }

    public static Task<ITrnDialogOutcome<WorkForceActivityCreationKind?>> ShowWorkForceActivitiesAddMenuAsync(this ITrnNavigationService dialog)
    {
        string pageName = nameof(SMPRWorkForceActivitiesAddMenu);
        var parameters = BuildDialogParameters(pageName);
        return dialog.ShowDialogAsync<WorkForceActivityCreationKind?>(pageName, parameters);
    }

    public static Task<ITrnDialogOutcome<IWorkForceActivityNoteInfo>> ShowWorkForceActivityNoteDialogAsync(this ITrnNavigationService dialog, IWorkForceActivityNoteInfo activityNoteInfo)
    {
        string pageName = nameof(SMPRWorkForceActivityNoteDialog);
        var parameters = BuildDialogParameters(pageName);
        parameters.Add(nameof(IWorkForceActivityNoteInfo), activityNoteInfo);
        return dialog.ShowDialogAsync<IWorkForceActivityNoteInfo>(pageName, parameters);
    }

    public static Task<ITrnDialogOutcome> ShowSacCommunicationTestWithCommunicationParametersDialogAsync(this ITrnNavigationService dialog, TrnDialogParameters parameters)
    {
        string pageName = nameof(GasSacCommunicationTestWithCommunicationParametersDialog);
        return dialog.ShowDialogAsync(pageName, parameters);
    }

    public static Task<ITrnDialogOutcome> ShowWaterSacCommunicationTestWithCommunicationParametersDialogAsync(this ITrnNavigationService dialog, TrnDialogParameters parameters)
    {
        string pageName = nameof(WaterSacCommunicationTestWithCommunicationParametersDialog);
        return dialog.ShowDialogAsync(pageName, parameters);
    }

    public static Task<ITrnDialogOutcome> ShowSacCommunicationTestWithMessageDialogAsync(this ITrnNavigationService dialog, TrnDialogParameters parameters)
    {
        string pageName = nameof(SacCommunicationTestFiorentiniSsmIcon250Dialog);
        return dialog.ShowDialogAsync(pageName, parameters);
    }

    public static async Task<bool> AskConfirmContinuationForSelectedDeviceModelKindAsync(this ITrnNavigationService dialog,
        DeviceModelKind selectedDeviceModelKind,
        DeviceModelKind detectedDeviceModelKind,
        string detectedDeviceSerialNumber,
        ITMUnitOfWork uow)
    {
        string pageName = nameof(ConfirmDeviceModelKindDialog);
        var parameters = new ConfirmDeviceModelKindDialogParameters(selectedDeviceModelKind, detectedDeviceModelKind, detectedDeviceSerialNumber, uow);
        var outcomeResult = await dialog.ShowDialogAsync(pageName, parameters);
        var outcomeConfirmDeviceModelDialogNavigationParameters = new ConfirmDeviceModelKindDialogParameters(outcomeResult.Parameters);
        return outcomeConfirmDeviceModelDialogNavigationParameters.Result == ConfirmDeviceModelDialogResult.ConfirmContinue;
    }

    public static Task<ITrnDialogOutcome<string>> ShowCommDeviceSelectionDialogAsync(this ITrnNavigationService dialog)
    {
        string pageName = nameof(CommDeviceSelectionDialog);
        var parameters = new TrnDialogParameters();
        return dialog.ShowDialogAsync<string>(pageName, parameters);
    }

    //TMBL SM-PR SIMULATE ShowDialog
    public static Task<ITrnDialogOutcome<ISMPRSimulationInfo>> ShowSMPRSimulationDialogAsync(this ITrnNavigationService dialog, ISMPRSimulationInfo simulationInfo)
    {
        string pageName = nameof(Views.Devices.Electric.SMPR.SMPRSimulationDialog);
        var parameters = BuildDialogParameters(pageName);

        var currentPage = PageUtilities.GetCurrentPage(TMApplication.Current.MainPage);
        if (!(currentPage.BindingContext is ViewModels.Devices.Electric.SMPR.SMPRActivityBaseViewModel))
            throw new ArgumentException($"CurrentPage {currentPage.Title}- BindingContext is not of type {nameof(ViewModels.Devices.Electric.SMPR.SMPRActivityBaseViewModel)}");
        simulationInfo.ActivityPerformViewModel = currentPage.BindingContext as ViewModels.Devices.Electric.SMPR.SMPRActivityBaseViewModel;

        parameters.Add(nameof(ISMPRSimulationInfo), simulationInfo);
        return dialog.ShowDialogAsync<ISMPRSimulationInfo>(pageName, parameters);
    }

    public static Task<ITrnDialogOutcome<ActivityWarningDialogResult>> ShowActivityWarningDialogAsync(this ITrnNavigationService dialog)
    {
        string pageName = nameof(SMPRActivityWarningDialog);
        var parameters = BuildDialogParameters(pageName);
        return dialog.ShowDialogAsync<ActivityWarningDialogResult>(pageName, parameters);
    }

    public static Task<ITrnDialogOutcome> ShowMDMCommunicationTestDialogAsync(this ITrnNavigationService dialog)
    {
        string pageName = nameof(GMEMDMCommunicationTestDialog);
        var parameters = BuildDialogParameters(pageName);
        return dialog.ShowDialogAsync(pageName, parameters);
    }

    public static Task<ITrnDialogOutcome> ShowDeviceCommunicationTestResultDialogAsync(this ITrnNavigationService dialog,
        DeviceCommunicationTestDetailOutcome outcome)
    {
        string pageName = nameof(GMEDeviceCommunicationTestResultDialog);
        var parameters = BuildDialogParameters(pageName);
        parameters.Add(nameof(GMEDeviceCommunicationTestResultDialogViewModel.Outcome), outcome);
        return dialog.ShowDialogAsync(pageName, parameters);
    }

    public static Task<ITrnDialogOutcome> ShowBatteryRemaingItronCorusPageAsync(this ITrnNavigationService dialog)
    {
        string pageName = nameof(GasBatteryRemainingForItronCorusPage);
        var parameters = BuildDialogParameters(pageName);
        return dialog.ShowDialogAsync(pageName, parameters);
    }

    public static Task<ITrnDialogOutcome> ShowSigilloHWSwitchProgItronCorusDialogAsync(this ITrnNavigationService dialog)
    {
        string pageName = nameof(GasSigilloHWSwitchProgItronCorusDialog);
        var parameters = BuildDialogParameters(pageName);
        return dialog.ShowDialogAsync(pageName, parameters);
    }

    public static Task<ITrnDialogOutcome> ShowSigilloHWSwitchProgFiorentiniExplorerMiniForVmDialogAsync(this ITrnNavigationService dialog)
    {
        string pageName = nameof(GasSigilloHWSwitchProgFiorentiniExplorerMiniForVmDialog);
        var parameters = BuildDialogParameters(pageName);
        return dialog.ShowDialogAsync(pageName, parameters);
    }

    public static Task<ITrnDialogOutcome> ShowSigilloHWSwitch11FiorentiniExplorerMiniDialogAsync(this ITrnNavigationService dialog)
    {
        string pageName = nameof(GasSigilloHWSwitch11FiorentiniExplorerMiniDialog);
        var parameters = BuildDialogParameters(pageName);
        return dialog.ShowDialogAsync(pageName, parameters);
    }

    public static Task<ITrnDialogOutcome> ShowSigilloHWEcorDialogAsync(this ITrnNavigationService dialog)
    {
        string pageName = nameof(GasSigilloHWEcorDialog);
        var parameters = BuildDialogParameters(pageName);
        return dialog.ShowDialogAsync(pageName, parameters);
    }

    public static Task<ITrnDialogOutcome> ShowSigilloHWSwitchProgDedImpFcDialogAsync(this ITrnNavigationService dialog)
    {
        string pageName = nameof(GasSigilloHWSwitchProgDedImpFcDialog);
        var parameters = BuildDialogParameters(pageName);
        return dialog.ShowDialogAsync(pageName, parameters);
    }   

    public static Task<ITrnDialogOutcome> ShowSacCommunicationTestForItronCorusDialogAsync(this ITrnNavigationService dialog)
    {
        string pageName = nameof(GasSacCommunicationTestForItronCorusDialog);
        var parameters = BuildDialogParameters(pageName);
        return dialog.ShowDialogAsync(pageName, parameters);
    }

    public static Task<ITrnDialogOutcome> ShowSigilloHWSwitchProgTecnosystemPitagoraDialogAsync(this ITrnNavigationService dialog)
    {
        string pageName = nameof(GasSigilloHWSwitchProgTecnosystemPitagoraDialog);
        var parameters = BuildDialogParameters(pageName);
        return dialog.ShowDialogAsync(pageName, parameters);
    }

    public static Task<ITrnDialogOutcome> ShowSigilloHWSwitch11FiorentiniExplorerPlusDialogAsync(this ITrnNavigationService dialog)
    {
        string pageName = nameof(GasSigilloHWSwitch11FiorentiniExplorerPlusDialog);
        var parameters = BuildDialogParameters(pageName);
        return dialog.ShowDialogAsync(pageName, parameters);
    }

    public static Task<ITrnDialogOutcome> ShowSigilloHWSwitchProgFiorentiniExplorerPlusForVmDialogAsync(this ITrnNavigationService dialog)
    {
        string pageName = nameof(GasSigilloHWSwitchProgFiorentiniExplorerPlusForVmDialog);
        var parameters = BuildDialogParameters(pageName);
        return dialog.ShowDialogAsync(pageName, parameters);
    }

    public static Task<ITrnDialogOutcome> ShowSigilloHWSwitchServizioCPLEcor3DialogAsync(this ITrnNavigationService dialog)
    {
        string pageName = nameof(GasSigilloHWSwitchServizioCPLEcor3Dialog);
        var parameters = BuildDialogParameters(pageName);
        return dialog.ShowDialogAsync(pageName, parameters);
    }

    public static Task<ITrnDialogOutcome> ShowSigilloHWSwitchProgMetrixMX3000DialogAsync(this ITrnNavigationService dialog)
    {
        string pageName = nameof(GasSigilloHWSwitchProgMetrixMX3000Dialog);
        var parameters = BuildDialogParameters(pageName);
        return dialog.ShowDialogAsync(pageName, parameters);
    }

    public static Task<ITrnDialogOutcome> ShowSigilloHWSwitchProgFastModusDialogAsync(this ITrnNavigationService dialog)
    {
        string pageName = nameof(GasShowSigilloHWSwitchProgFastModusDialog);
        var parameters = BuildDialogParameters(pageName);
        return dialog.ShowDialogAsync(pageName, parameters);
    }

    private static TrnDialogParameters BuildDialogParameters(string name)
    {
        var parameters = new TrnDialogParameters { PageName = name };
        return parameters;
    }
}
