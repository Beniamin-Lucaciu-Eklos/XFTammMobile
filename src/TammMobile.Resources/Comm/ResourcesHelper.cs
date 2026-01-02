using System.Globalization;

namespace TammMobile.Resources.Comm
{
    public static class ResourcesHelper
    {
        public static string GetValveOutputStateDescription(bool state)
        {
            return state ? Resources.ValveOutputStateOpened : Resources.ValveOutputStateClosed;
        }

        public static string GetValveLastClosureCauseDescription(bool state)
        {
            return state ? Resources.ValveOutputStateOpened : Resources.ValveOutputStateClosed;
        }

        public static string GetPM1RFModeDescription(bool rfMode)
        {
            return rfMode ? Resources.PM1RFModeActive : Resources.PM1RFModeInactive;
        }

        public static string GetPM1IsOrfanoDescription(bool isOrfano)
        {
            return isOrfano ? Resources.PM1IsOrfano : Resources.PM1IsNotOrfano;
        }

        public static string GetPM1IsAffiliatedDescription(bool isAffiliated)
        {
            return isAffiliated ? Resources.PM1IsAffiliated : Resources.PM1IsNotAffiliated;
        }

        public static string GetNetworkStatusConnectionStateDescription(bool isNetworkStatusConnectionStateOk)
        {
            return isNetworkStatusConnectionStateOk ? Resources.NetworkStatusConnectionStateKo : Resources.NetworkStatusConnectionStateOk;
        }

        public static string GetNetworkStatusCommunicationSessionDescription(bool isCommunicationTimeout)
        {
            return isCommunicationTimeout ? Resources.NetworkStatusCommunicationSessionTimeout : Resources.NetworkStatusCommunicationSessionValid;
        }

        public static string GetLocalizedDBDescription<T>(T enumEntry, CultureInfo culture = null)
        {
            return TammMobile.Resources.ResourcesHelper.GetLocalizedDBDescription(Resources.ResourceManager, enumEntry, culture);
        }

        //public static string GetModemStatusDescription(ModemStatus status)
        //{
        //    switch (status)
        //    {
        //        case ModemStatus.On:
        //            return Resources.ModemStatusOn;

        //        case ModemStatus.Off:
        //        default:
        //            return Resources.ModemStatusOff;
        //    }
        //}
    }
}
