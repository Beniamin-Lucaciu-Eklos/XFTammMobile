using System.Collections.Generic;
using System.Text;
using TammMobile.Core.Data;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.HandHeld;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.TammMobile.WorkOrders;

namespace TammMobile.Core.App;

public class ActivitiesOutcomingDataEx
{
    public string WorkOrderId { get; set; }

    public string WorkOrderExternalId { get; set; }

    public List<TammMobileActivityOutcomeV1> Activities { get; set; }
}

public class AppToAppOutcomingData : ActivitiesOutcomingDataEx
{
    public AppToAppExecutionResult Result { get; set; }

    public TammMobileInfoV1 ApplicationInfo { get; set; }

    private AppToAppOutcomingData()
    {
    }

    public static AppToAppOutcomingData Create(ITMContext context)
    {
        //TODO [BEN] fill using MdmWebApiMappingHelper.BuildTammMobileHandHeldRequestV1
        AppToAppOutcomingData appToAppOutcomingData = new AppToAppOutcomingData();
        appToAppOutcomingData.ApplicationInfo = MdmWebApiMappingHelper.GetApplicationInfo(context);
        return appToAppOutcomingData;
    }

    public static byte[] GetRawContent(List<TammMobileActivityOutcomeV1> activities, TrnJsonSettings settings)
    {
        if (activities?.Count > 0)
        {
            var jsonActivitiesOutcome = activities.SerializeAsJson(settings);
            return Encoding.UTF8.GetBytes(jsonActivitiesOutcome);
        }
        else
            return null;
    }
}