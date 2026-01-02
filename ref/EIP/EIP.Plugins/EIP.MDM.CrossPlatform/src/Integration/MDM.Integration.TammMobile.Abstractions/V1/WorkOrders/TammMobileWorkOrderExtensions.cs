using System.Collections.Generic;
using System.Text;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.TammMobile.WorkOrders;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkOrders
{
    public static class TammMobileWorkOrderExtensions
    {
        public static byte[] SafeEncode(this TammMobileWorkOrderV1 tammMobileWorkOrder, TrnDtoSettings dtoSettings)
        {
            var bytes = tammMobileWorkOrder is not null ? Encoding.UTF8.GetBytes(tammMobileWorkOrder.SerializeAsJson(dtoSettings.Json)) : null;
            return bytes;
        }

        public static TammMobileWorkOrderV1 SafeDecode(this byte[] tammMobileData, ITrnContext context)
        {
            if (tammMobileData is null)
                return null;

            var jsonTammMobile = Encoding.UTF8.GetString(tammMobileData);
            TammMobileWorkOrderV1 tammMobileWorkOrder = jsonTammMobile.TryDeserializeJson<TammMobileWorkOrderV1>(context);

            return tammMobileWorkOrder;
        }

        public static List<TammMobileActivityOutcomeV1> ExtractTammMobileWorkOrder(this byte[] workForceResult, ITrnContext context)
        {
            List<TammMobileActivityOutcomeV1> outcome = null;

            if (workForceResult is not null)
            {
                string jsonTammMobile = Encoding.UTF8.GetString(workForceResult);

                outcome = jsonTammMobile.DeserializeJson<List<TammMobileActivityOutcomeV1>>(context);
            }

            return outcome;
        }

        public static TammMobileWorkOrderProgrammingParametersV1 GetProgrammingParameters(this TammMobileWorkOrderV1 tammMobileWorkOrder, string activityCode)
        {
            if (tammMobileWorkOrder is null)
                return null;

            switch (activityCode)
            {
                case MdmCommandCode.Installation:
                    return tammMobileWorkOrder.AdditionalExecutionData?.ProgrammingParameters;

                default:
                    return tammMobileWorkOrder.ExecutionData?.ProgrammingParameters;
            }
        }
    }
}