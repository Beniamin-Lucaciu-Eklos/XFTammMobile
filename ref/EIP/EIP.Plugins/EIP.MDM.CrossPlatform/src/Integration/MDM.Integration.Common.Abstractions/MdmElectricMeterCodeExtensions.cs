namespace Terranova.EIP.Plugin.MDM.Abstractions
{
    public static class MdmElectricMeterCodeExtensions
    {
        public static bool IsEnel2GDevice(this string meterCode)
        {
            return MdmElectricMeterCode.Enel2GMeterCodes.Contains(meterCode);
        }

        public static bool IsEnel1GDevice(this string meterCode)
        {
            return MdmElectricMeterCode.Enel1GMeterCodes.Contains(meterCode);
        }

        public static bool IsEnel1GOrComparableDevice(this string meterCode)
        {
            return !IsEnel2GDevice(meterCode);
        }
    }
}
