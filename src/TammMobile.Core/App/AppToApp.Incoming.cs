using System;
using System.Text;
using TammMobile.Core.Diagnostics;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.TammMobile.WorkOrders;

namespace TammMobile.Core.App;

public partial class AppToApp
{
    public AppToAppExecutionResult TryValidateAndDecodeIncoming(string wfmCode)
    {
        try
        {
            IncomingData.WorkOrder = null;

            if (IncomingData is null)
                return AppToAppExecutionResult.AbsentOrMalformedWorkOrder;

            if (IncomingData.WFMCode != wfmCode)
                return AppToAppExecutionResult.UnknownIntegrationCode;

            if (IncomingData.UserName.IsNullOrWhiteSpace()
                || IncomingData.Password.IsNullOrWhiteSpace()
                || IncomingData.ExternalCompanyId.IsNullOrWhiteSpace())
                return AppToAppExecutionResult.WrongCredentials;

            if (!TryExtractWorkOrder())
                return AppToAppExecutionResult.AbsentOrMalformedWorkOrder;

            return AppToAppExecutionResult.Executed;
        }
        catch (Exception ex)
        {
            Application.Logger.WriteError(ex);
            return AppToAppExecutionResult.UnexpectedErrorInTheApplication;
        }
    }

    private bool TryExtractWorkOrder()
    {
        try
        {
            byte[] rawContent = IncomingData.RawContent;

            string json = Encoding.UTF8.GetString(rawContent, 0, rawContent.Length);

            Application.Logger.WriteEntry(TMLogTag.ThirdParty, TMLogDetail.Request, null, null, json);

            IncomingData.WorkOrder = json.DeserializeJson<TammMobileWorkOrderV1>(TrnJsonSettings.Default);
            return true;
        }
        catch (Exception ex)
        {
            Application.Logger.WriteError(ex);
            IncomingData.WorkOrder = null;
            return false;
        }
    }
}