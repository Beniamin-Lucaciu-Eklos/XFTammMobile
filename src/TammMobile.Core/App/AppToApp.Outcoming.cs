using System;
using System.Threading.Tasks;

namespace TammMobile.Core.App;

public partial class AppToApp
{
    public async Task<bool> TerminateIfNotExecutedAsync(Task<AppToAppExecutionResult> getResult, ITMContext context)
    {
        var result = await getResult.ConfigureAwait(false);
        return TerminateIfNotExecuted(result, context);
    }

    public bool TerminateIfNotExecuted(Func<AppToAppExecutionResult> getResult, ITMContext context)
    {
        var result = getResult();
        return TerminateIfNotExecuted(result, context);
    }

    public bool TerminateIfNotExecuted(AppToAppExecutionResult result, ITMContext context)
    {
        if (result != AppToAppExecutionResult.Executed)
        {
            AppToAppOutcomingData outcomingData = AppToAppOutcomingData.Create(context);
            outcomingData.Result = result;
            Application.PlatformService.SetOutcomingData(outcomingData);
            Application.Terminate();
            return true;
        }
        return false;
    }

    public void Terminate(bool isActivityPerformed, AppToAppOutcomingData outcomingData, ITMContext context)
    {
        AppToAppOutcomingData appToAppOutcomingData = AppToAppOutcomingData.Create(context);
        appToAppOutcomingData.Activities = outcomingData.Activities;
        appToAppOutcomingData.WorkOrderId = outcomingData.WorkOrderId;
        appToAppOutcomingData.WorkOrderExternalId = outcomingData.WorkOrderExternalId;
        appToAppOutcomingData.Result = isActivityPerformed ? AppToAppExecutionResult.Executed : AppToAppExecutionResult.Canceled;
        Application.PlatformService.SetOutcomingData(appToAppOutcomingData);
        context.Application.Terminate();
    }
}