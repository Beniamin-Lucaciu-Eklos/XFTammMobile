namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.ErpNotifications
{
    public static class ErpNotificationExtensions
    {
        public static bool IsAllowedErpNotificationCode(this string code)
        {
            bool isKnown = code.IsKnownErpNotificationCode();
            return isKnown;
        }
    }
}
