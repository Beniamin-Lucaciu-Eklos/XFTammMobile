using SharedDataStore;
using System;
using System.IO;
using System.Linq;
using System.Text;
using Tsm.TShield.DataType;

namespace SACObjects.Communications.Protocols
{
    public class ModemConfigurationStructureDk : EnigmaStructure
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

        private readonly TShieldQualifiedByteArray QMonthlyStrategy = new TShieldQualifiedByteArray(2);


        public ModemConfigurationStructureDk(EnigmaDeviceType devType) : base(EnigmaStructID.ConfigModemStart, devType)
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

        public override void ReadFrom(Stream src)
        {
            QSimPhoneNumber.ReadFrom(src);
            QSimPin.ReadFrom(src);
            QTelephoneOperatorsRoamingCodes.ReadFrom(src);
            QBlockCodes.ReadFrom(src);
            QGsmNetworkCouplingStrategy.ReadFrom(src);
            QPowerOnStrategyAtEndOfMetrologicalDay.ReadFrom(src);
            QMonthlyStrategy.ReadFrom(src);
        }

        public override void WriteTo(Stream dst)
        {
            QSimPhoneNumber.WriteTo(dst);
            QSimPin.WriteTo(dst);
            QTelephoneOperatorsRoamingCodes.WriteTo(dst);
            QBlockCodes.WriteTo(dst);
            QGsmNetworkCouplingStrategy.WriteTo(dst);
            QPowerOnStrategyAtEndOfMetrologicalDay.WriteTo(dst);
            QMonthlyStrategy.WriteTo(dst);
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
                case EnigmaObject.MonthlyStrategy:
                    QMonthlyStrategy.Value = (byte[])value;
                    break;
            }
        }

        public override bool ExtractData(IStrategyResult sr)
        {
            sr.CurrentDeviceConfiguration.SimData ??= new SIMDataGroup();
            sr.CurrentDeviceConfiguration.SimData.TelephoneNumber = Encoding.ASCII.GetString(QSimPhoneNumber.Value, 0, QSimPhoneNumber.Size).Replace('\0', ' ').Trim();
            sr.CurrentDeviceConfiguration.SimData.PIN = Encoding.ASCII.GetString(QSimPin.Value, 0, QSimPin.Size).Replace('\0', ' ').Trim();
            return true;
        }
    }
}
