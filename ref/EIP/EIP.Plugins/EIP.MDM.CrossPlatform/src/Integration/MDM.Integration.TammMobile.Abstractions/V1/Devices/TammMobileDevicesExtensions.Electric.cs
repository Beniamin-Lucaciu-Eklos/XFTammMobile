using System.Collections.Generic;
using Terranova.Tamm.Abstractions.Devices.TammMobile;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.TammMobile.Devices
{
    public static partial class TammMobileDevicesExtensions
    {
        private static readonly List<string> ThreePhaseEnelDevices = new List<string> {
            MdmElectricMeterCode.GIST,
            MdmElectricMeterCode.GISS,
            MdmElectricMeterCode.GETIS,
            MdmElectricMeterCode.GESIS,
        };

        public static string GetEnelDeviceMeterCode(this string serialNumber, bool asGroupedModel)
        {
            string meterCode = null;

            if (serialNumber?.Length > 6)
            {
                switch (serialNumber[6])
                {
                    case 'A':
                    case 'Q':
                        meterCode = MdmElectricMeterCode.GISM;
                        break;
                    case 'B':
                    case 'P':
                        meterCode = MdmElectricMeterCode.GIST;
                        break;
                    case 'C':
                    case 'N':
                        meterCode = MdmElectricMeterCode.GISS;
                        break;
                    case 'L':
                    case 'K':
                        meterCode = MdmElectricMeterCode.GEMIS;
                        break;
                    case 'M':
                    case 'X':
                        meterCode = MdmElectricMeterCode.GETIS;
                        break;
                    case 'J':
                    case 'Y':
                        meterCode = MdmElectricMeterCode.GESIS;
                        break;
                    default:
                        meterCode = null;
                        break;
                }
            }

            if (asGroupedModel)
            {
                switch (GetDeviceElectricConnectionKindByMeterCode(meterCode))
                {
                    case TammMobileDeviceElectricConnectionKind.Direct:
                        meterCode = MdmElectricMeterCode.EnelDirect;
                        break;
                    case TammMobileDeviceElectricConnectionKind.SemiDirect:
                        meterCode = MdmElectricMeterCode.EnelSemiDirect;
                        break;
                    default:
                        meterCode = null;
                        break;
                }
            }

            return meterCode;
        }

        public static bool IsThreePhaseEnelDevice(this string serialNumber)
        {
            var model = GetEnelDeviceMeterCode(serialNumber, false);

            return ThreePhaseEnelDevices.Contains(model);
        }

        public static bool IsSemiDirectElectricDeviceBySerialNumber(this string serialNumber)
        {
            return IsSemiDirectElectricDeviceByMeterCode(GetEnelDeviceMeterCode(serialNumber, false));
        }

        public static bool IsSemiDirectElectricDeviceByMeterCode(this string meterCode)
        {
            return GetDeviceElectricConnectionKindCoreByMeterCode(meterCode) == TammMobileDeviceElectricConnectionKind.SemiDirect;
        }

        public static TammMobileDeviceElectricConnectionKind GetDeviceElectricConnectionKindByMeterCode(this string meterCode)
        {
            return GetDeviceElectricConnectionKindCoreByMeterCode(meterCode);
        }

        private static TammMobileDeviceElectricConnectionKind GetDeviceElectricConnectionKindCoreByMeterCode(string meterCode)
        {
            switch (meterCode)
            {
                case MdmElectricMeterCode.GISM:
                case MdmElectricMeterCode.GIST:
                case MdmElectricMeterCode.GEMIS:
                case MdmElectricMeterCode.GETIS:
                case MdmElectricMeterCode.EnelDirect:
                    return TammMobileDeviceElectricConnectionKind.Direct;

                case MdmElectricMeterCode.GISS:
                case MdmElectricMeterCode.GESIS:
                case MdmElectricMeterCode.EnelSemiDirect:
                    return TammMobileDeviceElectricConnectionKind.SemiDirect;

                default:
                    return TammMobileDeviceElectricConnectionKind.Unknown;
            }
        }
    }
}