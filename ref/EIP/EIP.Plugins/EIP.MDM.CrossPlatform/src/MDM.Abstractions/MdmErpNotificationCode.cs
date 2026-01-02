using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Resources;

namespace Terranova.EIP.Plugin.MDM.Abstractions
{
    [ExcludeFromCodeCoverage]
    public abstract class MdmErpNotificationCode
    {
        public const string ResourcePrefix = nameof(MdmErpNotificationCode);

        public const string Commissioning = "COMM";
        public const string _2GEnabling = "2GED";
        public const string WorkOrdersPerformance = "CMOP";
        public const string ReachabilityStatus = "REAS";
        public const string InstallationStatus = "INSS";

        public static readonly List<string> KnownErpNotificationCode = new List<string> {
                Commissioning,
                _2GEnabling ,
                WorkOrdersPerformance,
                ReachabilityStatus,
                InstallationStatus,
        };
    }

    public static class MdmErpNotificationCodeExtensions
    {
        public static string GetErpNotificationCodeResource(this string notificationCode, ITrnResourcesService manager, CultureInfo culture)
        {
            string notificationCodeResource = manager.GetConstantResource(MdmErpNotificationCode.ResourcePrefix, notificationCode, culture);
            return notificationCodeResource;
        }

        public static bool IsKnownErpNotificationCode(this string erpNotificationCode)
        {
            return !erpNotificationCode.IsNullOrWhiteSpace() && MdmErpNotificationCode.KnownErpNotificationCode.Contains(erpNotificationCode);
        }
    }
}
