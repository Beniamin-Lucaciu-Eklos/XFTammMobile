using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using TammMobile.Comm.Dlms.Types.General;
using TammMobile.Comm.Dlms.Types.General.Fiorentini;
using TammMobile.Comm.Shared.Types.Valve;
using TammMobile.Core;
using TammMobile.Core.Devices;
using Terranova.CrossPlatform.Core.Abstractions;

namespace TammMobile.Comm.Dlms
{
    public static class DLMSExtensions
    {
        public static string GatewayPeerMacAddressToLdn(this byte[] systemTitle)
        {
            int mid = (systemTitle[1] << 8) | (systemTitle[0]);

            var sb = new StringBuilder(16);

            sb.Append((char)(((mid >> 10) & 0x1F) + 64));
            sb.Append((char)(((mid >> 5) & 0x1F) + 64));
            sb.Append((char)((mid & 0x1F) + 64));
            sb.Append('*');

            string HexAlphabet = "0123456789ABCDEF";

            sb.Append(HexAlphabet[(int)(systemTitle[7] >> 4)]);
            sb.Append(HexAlphabet[(int)(systemTitle[7] & 0xF)]);
            sb.Append(HexAlphabet[(int)(systemTitle[6] >> 4)]);
            sb.Append(HexAlphabet[(int)(systemTitle[6] & 0xF)]);
            sb.Append(HexAlphabet[(int)(systemTitle[5] >> 4)]);
            sb.Append(HexAlphabet[(int)(systemTitle[5] & 0xF)]);
            sb.Append(HexAlphabet[(int)(systemTitle[4] >> 4)]);
            sb.Append(HexAlphabet[(int)(systemTitle[4] & 0xF)]);
            sb.Append(HexAlphabet[(int)(systemTitle[3] >> 4)]);
            sb.Append(HexAlphabet[(int)(systemTitle[3] & 0xF)]);
            sb.Append(HexAlphabet[(int)(systemTitle[2] >> 4)]);
            sb.Append(HexAlphabet[(int)(systemTitle[2] & 0xF)]);

            return sb.ToString();
        }

        public static DLMSFieldBase FindWith(this List<DLMSFieldBase> attributes, byte[] obis, ushort classId, byte id)
        {
            DLMSFieldBase attribute = attributes.First(x => x.TSMAttribute.Obis == obis && x.TSMAttribute.ClassId == classId && x.TSMAttribute.AttributeId == id);
            return attribute;
        }

        public static Tsm.Dlms.Type.DlmsData ToVisibleString(this string data)
        {
            return new Tsm.Dlms.Type.DlmsVisibleString(!data.IsNullOrWhiteSpace() ? data : char.MinValue.ToString());
        }

        public static Tsm.Dlms.Type.DlmsData ToOctetString(this string data, int fixedLength)
        {
            byte[] val = !data.IsNullOrWhiteSpace() ? ASCIIEncoding.ASCII.GetBytes(data) : null;
            byte[] fixedLengthVal = new byte[fixedLength];
            if (val is not null)
                Array.Copy(val, fixedLengthVal, val.Length <= fixedLength ? val.Length : fixedLength);

            return fixedLengthVal.ToOctetString();
        }

        public static Tsm.Dlms.Type.DlmsData ToOctetString(this string data)
        {
            byte[] value = !data.IsNullOrWhiteSpace() ? ASCIIEncoding.ASCII.GetBytes(data) : null;
            return value.ToOctetString();
        }

        public static Tsm.Dlms.Type.DlmsData ToOctetString(this byte[] data)
        {
            byte[] value = data is not null && data.Length > 0 ? data : new byte[0];
            return new Tsm.Dlms.Type.DlmsOctetString(value);
        }

        public static Tsm.Dlms.Type.DlmsData ToSamgasOctetString(this string data)
        {
            byte[] value = !data.IsNullOrWhiteSpace() ? ASCIIEncoding.ASCII.GetBytes(data) : null;
            return value.ToSamgasOctetString();
        }

        public static Tsm.Dlms.Type.DlmsData ToSamgasOctetString(this string data, int fixedLength)
        {
            byte[] val = !data.IsNullOrWhiteSpace() ? ASCIIEncoding.ASCII.GetBytes(data) : null;
            byte[] fixedLengthVal = new byte[fixedLength];
            if (val is not null)
                Array.Copy(val, fixedLengthVal, val.Length <= fixedLength ? val.Length : fixedLength);

            return fixedLengthVal.ToSamgasOctetString();
        }

        public static Tsm.Dlms.Type.DlmsData ToSamgasOctetString(this byte[] data)
        {
            byte[] value = data is not null && data.Length > 0 ? data : ASCIIEncoding.ASCII.GetBytes(char.MinValue.ToString());
            return new Tsm.Dlms.Type.DlmsOctetString(value);
        }

        public static Tsm.Dlms.Type.DlmsData ToWatertechOctetString(this string data, int fixedLength)
        {
            byte[] val = !data.IsNullOrWhiteSpace() ? ASCIIEncoding.ASCII.GetBytes(data) : null;
            byte[] fixedLengthVal = new byte[fixedLength];
            if (val is not null)
                Array.Copy(val, fixedLengthVal, val.Length <= fixedLength ? val.Length : fixedLength);

            return fixedLengthVal.ToWatertechOctetString();
        }

        public static Tsm.Dlms.Type.DlmsData ToWatertechOctetString(this byte[] data)
        {
            byte[] value = data is not null && data.Length > 0 ? data : ASCIIEncoding.ASCII.GetBytes(char.MinValue.ToString());
            return new Tsm.Dlms.Type.DlmsOctetString(value);
        }

        public static IValueInfo[] ConvertToValueInfo(this HDLCRawField[] values)
        {
            IValueInfo[] valueInfos = values.Select(x => (IValueInfo)x).ToArray();
            return valueInfos;
        }

        public static HDLCRawField[] ConvertToHDLCRawField(this IValueInfo[] values)
        {
            HDLCRawField[] hdlcProperties = values.Select(x => (HDLCRawField)x).ToArray();
            return hdlcProperties;
        }

        public static IValueInfo[] ConvertToValueInfo(this List<DLMSFieldBase> values)
        {
            IValueInfo[] valueInfos = values.Select(x => (IValueInfo)x).ToArray();
            return valueInfos;
        }

        public static List<DLMSFieldBase> ConvertToDLMSProperty(this IValueInfo[] values)
        {
            var dlmsProperties = values.Select(x => (DLMSFieldBase)x).ToList();
            return dlmsProperties;
        }

        public static DLMSRFDeviceAddress ToRFDeviceAddress(this IDeviceValues values)
        {
            ushort? disco = values.Disco.Value.TryParseAsUshort(CultureInfo.InvariantCulture);
            DLMSRFDeviceAddress rfda = new DLMSRFDeviceAddress(disco is not null ? disco.Value : (ushort)0);
            return rfda;
        }

        public static DLMSLeakageTestParameters ToLeakageTestParameters(this IDeviceValues values)
        {
            DLMSLeakageTestParameters lkg = new DLMSLeakageTestParameters();
            lkg.TestDuration = values.LeakageTestDuration.IfNotNull(x => x.Value.IfNotNull(y => y.Value));
            lkg.GasFlow = values.LeakageGasFlow.IfNotNull(x => x.Value.IfNotNull(y => y.Value));
            return lkg;
        }

        public static ValveConfigurationPGV ToValveConfigurationPGVFlags(this IDeviceValues values)
        {
            ValveConfigurationPGV pgv = new ValveConfigurationPGV();

            pgv.MustBeClosedWhenCommAbsenceForAConfigurableTime = values.ValveMustBeClosedWhenCommAbsenceForAConfigurableTime.Value;
            pgv.MustBeClosedWhenTamperingAttemptsAboveThreshold = values.ValveMustBeClosedWhenTamperingAttemptsAboveThreshold.Value;

            pgv.MustBeClosedWhenCriticalBatteryLevel = values.ValveMustBeClosedWhenCriticalBatteryLevel.Value;
            pgv.MustBeClosedWhenUnauthorizedBatteryChange = values.ValveMustBeClosedWhenUnauthorizedBatteryChange.Value;
            pgv.MustBeClosedWhenTooLongBatteryChange = values.ValveMustBeClosedWhenTooLongBatteryChange.Value;
            pgv.MustBeClosedWhenMeasuringSystemFault = values.ValveMustBeClosedWhenMeasuringSystemFault.Value;
            pgv.CannotBeClosedOnSpecialDays = values.ValveCannotBeClosedOnSpecialDays.Value;
            pgv.PINNeededForOpening = values.ValvePINNeededForOpening.Value;
            pgv.MandatoryTestOnLossInOpening = values.ValveMandatoryTestOnLossInOpening.Value;

            return pgv;
        }

        public static DLMSValveConfigurationPGVForFiorentiniSSMIcon250LTE ToValveConfigurationPGVFlagsForFiorentiniSSMIcon250LTE(this IDeviceValues values)
        {
            DLMSValveConfigurationPGVForFiorentiniSSMIcon250LTE pgv = new DLMSValveConfigurationPGVForFiorentiniSSMIcon250LTE();

            pgv.MustBeClosedWhenCommAbsenceForAConfigurableTime = values.ValveMustBeClosedWhenCommAbsenceForAConfigurableTime.Value;
            pgv.MustBeClosedWhenTamperingAttemptsAboveThreshold = values.ValveMustBeClosedWhenTamperingAttemptsAboveThreshold.Value;
            pgv.MustBeClosedWhenCriticalBatteryLevel = values.ValveMustBeClosedWhenCriticalBatteryLevel.Value;
            pgv.MustBeCloseWhenPowerRestoredAfterInterruption = values.ValveMustBeCloseWhenPowerRestoredAfterInterruption.Value;
            pgv.MustBeClosedWhenMeasuringSystemFault = values.ValveMustBeClosedWhenMeasuringSystemFault.Value;
            pgv.MustBeClosedWhenEnableLeakageTestAndFail = values.ValveMustBeClosedWhenEnableLeakageTestAndFail.Value;
            pgv.MustBeClosedWhenFlowRemainAboveThresholdAtLeastOneMinute = values.ValveMustBeClosedWhenFlowRemainAboveThresholdAtLeastOneMinute.Value;
            pgv.MustBeClosedWhenPressureIsOutOfRange = values.ValveMustBeClosedWhenPressureIsOutOfRange.Value;
            pgv.MustBeClosedWhenGasTemperatureIsOutOfRange = values.ValveMustBeClosedWhenGasTemperatureIsOutOfRange.Value;
            pgv.MustBeClosedWhenAmbientTemperatureIsOutOfRange = values.ValveMustBeClosedWhenAmbientTemperatureIsOutOfRange.Value;
            pgv.MustBeClosedWhenAirDetectedIntoGasPipe = values.ValveMustBeClosedWhenAirDetectedIntoGasPipe.Value;
            pgv.MustBeClosedWhenEarthquakeIsDetected = values.ValveMustBeClosedWhenEarthquakeIsDetected.Value;

            return pgv;
        }

        public static DLMSCommunicationBandsToUseForSSMIcon250Lte ToCommunicationBandsConfigurationFiorentiniSSMIcon250LTE(this IDeviceValues values)
        {
            DLMSCommunicationBandsToUseForSSMIcon250Lte cb = new DLMSCommunicationBandsToUseForSSMIcon250Lte();

            cb.CommunicationBandCatMLte01 = values.SetCommunicationBandCatMLte01.Value;
            cb.CommunicationBandCatMLte02 = values.SetCommunicationBandCatMLte02.Value;
            cb.CommunicationBandCatMLte03 = values.SetCommunicationBandCatMLte03.Value;
            cb.CommunicationBandCatMLte04 = values.SetCommunicationBandCatMLte04.Value;
            cb.CommunicationBandCatMLte05 = values.SetCommunicationBandCatMLte05.Value;
            cb.CommunicationBandCatMLte08 = values.SetCommunicationBandCatMLte08.Value;
            cb.CommunicationBandCatMLte12 = values.SetCommunicationBandCatMLte12.Value;
            cb.CommunicationBandCatMLte13 = values.SetCommunicationBandCatMLte13.Value;
            cb.CommunicationBandCatMLte18 = values.SetCommunicationBandCatMLte18.Value;
            cb.CommunicationBandCatMLte19 = values.SetCommunicationBandCatMLte19.Value;
            cb.CommunicationBandCatMLte20 = values.SetCommunicationBandCatMLte20.Value;
            cb.CommunicationBandCatMLte25 = values.SetCommunicationBandCatMLte25.Value;
            cb.CommunicationBandCatMLte26 = values.SetCommunicationBandCatMLte26.Value;
            cb.CommunicationBandCatMLte27 = values.SetCommunicationBandCatMLte27.Value;
            cb.CommunicationBandCatMLte28 = values.SetCommunicationBandCatMLte28.Value;
            cb.CommunicationBandCatMLte31 = values.SetCommunicationBandCatMLte31.Value;
            cb.CommunicationBandCatMLte66 = values.SetCommunicationBandCatMLte66.Value;
            cb.CommunicationBandCatMLte72 = values.SetCommunicationBandCatMLte72.Value;
            cb.CommunicationBandCatMLte73 = values.SetCommunicationBandCatMLte73.Value;
            cb.CommunicationBandCatMLte85 = values.SetCommunicationBandCatMLte85.Value;

            cb.CommunicationBandNBIoTLte01 = values.SetCommunicationBandNBIoTLte01.Value;
            cb.CommunicationBandNBIoTLte02 = values.SetCommunicationBandNBIoTLte02.Value;
            cb.CommunicationBandNBIoTLte03 = values.SetCommunicationBandNBIoTLte03.Value;
            cb.CommunicationBandNBIoTLte04 = values.SetCommunicationBandNBIoTLte04.Value;
            cb.CommunicationBandNBIoTLte05 = values.SetCommunicationBandNBIoTLte05.Value;
            cb.CommunicationBandNBIoTLte08 = values.SetCommunicationBandNBIoTLte08.Value;
            cb.CommunicationBandNBIoTLte12 = values.SetCommunicationBandNBIoTLte12.Value;
            cb.CommunicationBandNBIoTLte13 = values.SetCommunicationBandNBIoTLte13.Value;
            cb.CommunicationBandNBIoTLte18 = values.SetCommunicationBandNBIoTLte18.Value;
            cb.CommunicationBandNBIoTLte19 = values.SetCommunicationBandNBIoTLte19.Value;
            cb.CommunicationBandNBIoTLte20 = values.SetCommunicationBandNBIoTLte20.Value;
            cb.CommunicationBandNBIoTLte25 = values.SetCommunicationBandNBIoTLte25.Value;
            cb.CommunicationBandNBIoTLte28 = values.SetCommunicationBandNBIoTLte28.Value;
            cb.CommunicationBandNBIoTLte31 = values.SetCommunicationBandNBIoTLte31.Value;
            cb.CommunicationBandNBIoTLte66 = values.SetCommunicationBandNBIoTLte66.Value;
            cb.CommunicationBandNBIoTLte71 = values.SetCommunicationBandNBIoTLte71.Value;
            cb.CommunicationBandNBIoTLte72 = values.SetCommunicationBandNBIoTLte72.Value;
            cb.CommunicationBandNBIoTLte73 = values.SetCommunicationBandNBIoTLte73.Value;
            cb.CommunicationBandNBIoTLte85 = values.SetCommunicationBandNBIoTLte85.Value;

            return cb;
        }

        public static DLMSPAPLogin ToPAPLogin(this IDeviceValues values)
        {
            DLMSPAPLogin pap = new DLMSPAPLogin(values.Username.Value, values.Password.Value);
            return pap;
        }
    }
}
