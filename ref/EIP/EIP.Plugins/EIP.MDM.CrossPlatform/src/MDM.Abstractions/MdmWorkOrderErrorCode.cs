using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using Terranova.CrossPlatform.Core.Abstractions.Resources;

namespace Terranova.EIP.Plugin.MDM.Abstractions
{
    [ExcludeFromCodeCoverage]
    public abstract class MdmWorkOrderErrorCode
    {
        public const string ResourcePrefix = nameof(MdmWorkOrderErrorCode);

        public const string Expired = "Expired";
        public const string Canceled = "Canceled";
        public const string MasterfilesValidationFailed = "MasterfilesValidationFailed";
        public const string NotificationFailed = "NotificationFailed";
        public const string NoDataRetrieved = "NoDataRetrieved";
        public const string CommandCreationFailed = "CommandCreationFailed";
        public const string ExecutionMacroPhaseFailed = "ExecutionMacroPhaseFailed";
        public const string HesCommunicationPhaseFailed = "HesCommunicationPhaseFailed";
        public const string DuplicateWorkOrder = "DuplicateWorkOrder";
        public const string CancellationFailed = "CancellationFailed";
    }

    public static class MdmWorkOrderErrorCodeExtensions
    {
        public static string GetWorkOrderErrorCodeResource(this string workOrderErrorCode, ITrnResourcesService manager, CultureInfo culture)
        {
            string workOrderErrorCodeResource = manager.GetConstantResource(MdmWorkOrderErrorCode.ResourcePrefix, workOrderErrorCode, culture);
            return workOrderErrorCodeResource;
        }
    }
}
