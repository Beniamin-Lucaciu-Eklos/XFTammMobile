using System;
using TammMobile.Core.Activities;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.TammMobile.WorkOrders;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkOrders;

namespace TammMobile.Core.App;

public static class AppToAppExtensions
{
    public static bool IsInstallationActivity(this AppToAppIncomingData incoming)
    {
        if (incoming?.WorkOrder is not null)
        {
            var workOrder = incoming.WorkOrder;

            var isInstallation = workOrder.Code == MdmWorkOrderCode.Installation
                                    || workOrder.Code == MdmWorkOrderCode.EmergencySubstitution
                                    || workOrder.Code == MdmWorkOrderCode.EmergencyInstallation
                                    || ((workOrder.Code == MdmWorkOrderCode.Substitution
                                            || workOrder.Code == MdmWorkOrderCode.SubstitutionWithoutReprogramming
                                            || workOrder.Code == MdmWorkOrderCode.Shifting)
                                        && incoming.ActivityCode == MdmCommandCode.Installation);
            return isInstallation;
        }
        else
            return false;
    }

    public static Tuple<TammMobileWorkOrderDeviceV1, TammMobileWorkOrderExecutionDataV1> GetActivityParameters(this AppToAppIncomingData incoming)
    {
        if (incoming?.WorkOrder is not null)
        {
            var workOrder = incoming.WorkOrder;
            TammMobileWorkOrderDeviceV1 device;
            TammMobileWorkOrderExecutionDataV1 executionData;

            if (workOrder.Code == MdmWorkOrderCode.Substitution
                || workOrder.Code == MdmWorkOrderCode.SubstitutionWithoutReprogramming
                || workOrder.Code == MdmWorkOrderCode.Shifting)
            {
                if (incoming.ActivityCode == MdmCommandCode.Installation)
                {
                    device = workOrder.AdditionalDevice;
                    executionData = workOrder.AdditionalExecutionData;
                }
                else
                {
                    device = workOrder.Device;
                    executionData = workOrder.ExecutionData;
                }
            }
            else if (workOrder.Code == MdmWorkOrderCode.Installation
                || workOrder.Code == MdmWorkOrderCode.EmergencySubstitution
                || workOrder.Code == MdmWorkOrderCode.EmergencyInstallation)
            {
                device = workOrder.AdditionalDevice;
                executionData = workOrder.AdditionalExecutionData;
            }
            else
            {
                device = workOrder.Device;
                executionData = workOrder.ExecutionData;
            }

            return new Tuple<TammMobileWorkOrderDeviceV1, TammMobileWorkOrderExecutionDataV1>(device, executionData);
        }
        else
            return new Tuple<TammMobileWorkOrderDeviceV1, TammMobileWorkOrderExecutionDataV1>(null, null);
    }
}