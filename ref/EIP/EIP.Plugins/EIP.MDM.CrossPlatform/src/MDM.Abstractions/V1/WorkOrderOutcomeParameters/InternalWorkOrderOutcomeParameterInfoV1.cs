using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.CrossPlatform.Core.Abstractions.Resources;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkOrderOutcomeParameters
{
    [ExcludeFromCodeCoverage]
    public class InternalWorkOrderOutcomeParameterInfoV1 : ITrnDto
    {
        public string Code { get; set; }

        public string Value { get; set; }

        public string WorkForceValue { get; set; }
    }

    public static class InternalWorkOrderOutcomeParameterInfoExtensions
    {
        public static WorkOrderOutcomeParameterInfoV1 ToWorkOrderOutcomeParameterInfoV1(this InternalWorkOrderOutcomeParameterInfoV1 internalOutcomeParameter, ITrnContext context)
        {
            if (internalOutcomeParameter != null)
            {
                return new WorkOrderOutcomeParameterInfoV1()
                {
                    Value = internalOutcomeParameter.Value,
                    WorkForceValue = internalOutcomeParameter.WorkForceValue,
                    Description = internalOutcomeParameter.Value?.GetWorkOrderOutcomeParameterInfoResource(context.Resources, context.User.GetCultureInfo()),
                };
            }
            else
                return null;
        }
    }

    public static class MdmWorkOrderOutcomeParameterInfoExtensions
    {
        public const string ResourcePrefix = "MdmWorkOrderOutcomeParameterInfoCode";

        public static string GetWorkOrderOutcomeParameterInfoResource(this string mdmWorkOrderOutcomeParameterInfoCode, ITrnResourcesService manager, CultureInfo culture)
        {
            string workOrderOutcomeParameterInfoResource = manager.GetConstantResource(ResourcePrefix, mdmWorkOrderOutcomeParameterInfoCode, culture);
            return workOrderOutcomeParameterInfoResource;
        }
    }
}
