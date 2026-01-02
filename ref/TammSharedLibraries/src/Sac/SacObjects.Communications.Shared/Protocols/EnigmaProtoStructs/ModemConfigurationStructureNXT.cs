using SharedDataStore;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using Tsm.TShield.DataType;

namespace SACObjects.Communications.Protocols
{
    public class ModemConfigurationStructureNxt : EnigmaStructure
    {
        public readonly TShieldQualifiedByteArray QSimPhoneNumber = new TShieldQualifiedByteArray(14);
        public readonly TShieldQualifiedByteArray QSimPin = new TShieldQualifiedByteArray(4);
        public readonly TShieldQualifiedByteArray QTelephoneOperatorsRoamingCodes = new TShieldQualifiedByteArray(20);

        private const int BlockCodesFieldSize = 4;
        public readonly TShieldQualifiedByteArray QBlockCodes = new TShieldQualifiedByteArray(BlockCodesFieldSize);
        private const byte DefaultCurrentPowerOnCount = 0;

        public readonly TShieldQualifiedByte QGsmNetworkCouplingStrategy = new TShieldQualifiedByte();

        private const int PowerOnStrategyAtEndOfMetrologicalDayFieldSize = 12;
        public readonly TShieldQualifiedByteArray QPowerOnStrategyAtEndOfMetrologicalDay = new TShieldQualifiedByteArray(PowerOnStrategyAtEndOfMetrologicalDayFieldSize);
        private static readonly byte[] DefaultPowerOnStrategyAtEndOfMetrologicalDay = new byte[PowerOnStrategyAtEndOfMetrologicalDayFieldSize];


        private const int WeeklyWindowsFieldSize = 12;
        public readonly TShieldQualifiedByteArray QWeeklyWindows = new TShieldQualifiedByteArray(WeeklyWindowsFieldSize);
        private const byte DefaultWeeklyWindowsDailyActivation = 0x7F;

        public ModemConfigurationStructureNxt(EnigmaDeviceType devType) : base(EnigmaStructID.ConfigModemStart, devType)
        {
        }

        public static bool AreBlockCodesDefaultsCompliant(byte[] value)
        {
            return value != null && value.Length == BlockCodesFieldSize && value[0] == DefaultCurrentPowerOnCount;
        }

        public static byte[] ForceBlockCodesToDefaults(byte[] value)
        {
            return new byte[] { DefaultCurrentPowerOnCount, value[1], value[2], value[3] };
        }

        public static bool ArePowerOnStrategyAtEndOfMetrologicalDayDefaultsCompliant(byte[] value)
        {
            return value != null
                    && value.Length == PowerOnStrategyAtEndOfMetrologicalDayFieldSize
                    && value.SequenceEqual(DefaultPowerOnStrategyAtEndOfMetrologicalDay);
        }

        public static byte[] ForcePowerOnStrategyAtEndOfMetrologicalDayToDefaults(byte[] value)
        {
            return DefaultPowerOnStrategyAtEndOfMetrologicalDay;
        }

        public static bool AreWeeklyWindowsDefaultsCompliant(byte[] value)
        {
            return value != null && value.Length == WeeklyWindowsFieldSize && value[0] == DefaultWeeklyWindowsDailyActivation;
        }

        public static byte[] ForceWeeklyWindowsToDefaults(byte[] value, TimeSpan wakeup)
        {
            byte[] valueWithDefaults = new List<byte>(value).ToArray();
            valueWithDefaults[0] = DefaultWeeklyWindowsDailyActivation;
            valueWithDefaults[1] = (byte)wakeup.Hours;
            valueWithDefaults[2] = (byte)wakeup.Minutes;
            return valueWithDefaults;
        }

        public override void ReadFrom(Stream src)
        {
            QSimPhoneNumber.ReadFrom(src);
            QSimPin.ReadFrom(src);
            QTelephoneOperatorsRoamingCodes.ReadFrom(src);
            QBlockCodes.ReadFrom(src);
            QGsmNetworkCouplingStrategy.ReadFrom(src);
            QPowerOnStrategyAtEndOfMetrologicalDay.ReadFrom(src);
            QWeeklyWindows.ReadFrom(src);
        }

        public override void WriteTo(Stream dst)
        {
            QSimPhoneNumber.WriteTo(dst);
            QSimPin.WriteTo(dst);
            QTelephoneOperatorsRoamingCodes.WriteTo(dst);
            QBlockCodes.WriteTo(dst);
            QGsmNetworkCouplingStrategy.WriteTo(dst);
            QPowerOnStrategyAtEndOfMetrologicalDay.WriteTo(dst);
            QWeeklyWindows.WriteTo(dst);
        }

        public override void SetValue(EnigmaObject dkObject, byte channel, object value)
        {
            switch (dkObject)
            {
                case EnigmaObject.SimPhoneNumber:
                    QSimPhoneNumber.Value = (byte[])value;
                    break;

                case EnigmaObject.SimPin:
                    QSimPin.Value = (byte[])value;
                    break;

                case EnigmaObject.TelephoneOperatorsRoamingCodes:
                    QTelephoneOperatorsRoamingCodes.Value = (byte[])value;
                    break;

                case EnigmaObject.BlockCodes:
                    QBlockCodes.Value = (byte[])value;
                    break;

                case EnigmaObject.GsmNetworkCouplingStrategy:
                    QGsmNetworkCouplingStrategy.Value = (byte)value;
                    break;

                case EnigmaObject.PowerOnStrategyAtEndOfMetrologicalDay:
                    QPowerOnStrategyAtEndOfMetrologicalDay.Value = (byte[])value;
                    break;

                    //case EnigmaObject.WeeklyWindows:
                    //    QWeeklyWindows.Value = (byte[])value;
                    //    break;
            }
        }

        public override bool ExtractData(IStrategyResult sr)
        {
            if (sr.CurrentDeviceConfiguration.SimData == null)
                sr.CurrentDeviceConfiguration.SimData = new SIMDataGroup();

            sr.CurrentDeviceConfiguration.SimData.TelephoneNumber = Encoding.ASCII.GetString(QSimPhoneNumber.Value, 0, QSimPhoneNumber.Size).Replace('\0', ' ').Trim();

            sr.CurrentDeviceConfiguration.SimData.PIN = Encoding.ASCII.GetString(QSimPin.Value, 0, QSimPin.Size).Replace('\0', ' ').Trim();
            return true;
        }
    }
}