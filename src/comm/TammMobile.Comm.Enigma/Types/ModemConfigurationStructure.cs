using TammMobile.Comm.Enigma.Extensions;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using Terranova.CrossPlatform.Core.Abstractions;
using Tsm.TShield;
using Tsm.TShield.DataType;

namespace TammMobile.Comm.Enigma.Types
{
    public class ModemConfigurationStructure : IEnigmaStructure<ModemConfigurationStructure>
    {
        public readonly QualifiedByteArray QSimPhoneNumber = new QualifiedByteArray(14);
        public readonly QualifiedByteArray QSimPin = new QualifiedByteArray(4);
        public readonly QualifiedByteArray QTelephoneOperatorsRoamingCodes = new QualifiedByteArray(20);

        private const int BlockCodesFieldSize = 4;
        public readonly QualifiedByteArray QBlockCodes = new QualifiedByteArray(BlockCodesFieldSize);
        private const byte DefaultBlockCodesCurrentPowerOnCount = 0;

        public readonly QualifiedByte QGsmNetworkCouplingStrategy = new QualifiedByte();

        public readonly QualifiedField<ModemPowerOnStrategyAtEndOfMetrologicalDay> QModemPowerOnStrategyAtEndOfMetrologicalDay =
                        new QualifiedField<ModemPowerOnStrategyAtEndOfMetrologicalDay>(
                            s => new ModemPowerOnStrategyAtEndOfMetrologicalDay(s), (s, v) => v.WriteTo(s));
        private const byte DefaultPowerOnEnablingAtEndOfMetrologicalDay = 1;


        private const int PowerOnMonthlyStrategyFieldSize = 4;
        public readonly QualifiedByteArray QPowerOnMonthlyStrategy = new QualifiedByteArray(PowerOnMonthlyStrategyFieldSize);
        private static readonly byte[] DisabledPowerOnMonthlyStrategy = new byte[PowerOnMonthlyStrategyFieldSize];

        public bool HaveBlockCodesDefaultValues()
        {
            return QBlockCodes.Value[0] == DefaultBlockCodesCurrentPowerOnCount;
        }

        public void ApplyBlockCodesDefaultValues()
        {
            QBlockCodes.Value[0] = DefaultBlockCodesCurrentPowerOnCount;
        }

        public bool HasModemPowerOnStrategyDefaultValues()
        {
            return QModemPowerOnStrategyAtEndOfMetrologicalDay.Value.PowerOnEnablingAtEndOfMetrologicalDay == DefaultPowerOnEnablingAtEndOfMetrologicalDay
                    && QPowerOnMonthlyStrategy.Value.SequenceEqual(DisabledPowerOnMonthlyStrategy);
        }

        public void ApplyModemPowerOnStrategyDefaultValues()
        {
            QModemPowerOnStrategyAtEndOfMetrologicalDay.Value.PowerOnEnablingAtEndOfMetrologicalDay = DefaultPowerOnEnablingAtEndOfMetrologicalDay;
            DisabledPowerOnMonthlyStrategy.CopyTo(QPowerOnMonthlyStrategy.Value, 0);
        }

        public void ReadFrom(Stream src)
        {
            try
            {
                QSimPhoneNumber.ReadFrom(src);
                QSimPin.ReadFrom(src);
                QTelephoneOperatorsRoamingCodes.ReadFrom(src);
                QBlockCodes.ReadFrom(src);
                QGsmNetworkCouplingStrategy.ReadFrom(src);
                QModemPowerOnStrategyAtEndOfMetrologicalDay.ReadFrom(src);
                QPowerOnMonthlyStrategy.ReadFrom(src);
            }
            catch (Exception ex)
            {
                TrnLogger.Instance.WriteError(ex);
                throw;
            }
        }

        public void WriteTo(Stream dst)
        {
            try
            {
                QSimPhoneNumber.WriteTo(dst);
                QSimPin.WriteTo(dst);
                QTelephoneOperatorsRoamingCodes.WriteTo(dst);
                QBlockCodes.WriteTo(dst);
                QGsmNetworkCouplingStrategy.WriteTo(dst);
                QModemPowerOnStrategyAtEndOfMetrologicalDay.WriteTo(dst);
                QPowerOnMonthlyStrategy.WriteTo(dst);
            }
            catch (Exception ex)
            {
                TrnLogger.Instance.WriteError(ex);
                throw;
            }
        }

        public void GetValuesFrom(ModemConfigurationStructure other)
        {
            GetValuesFrom(other, false);
        }

        public void GetValuesFrom(ModemConfigurationStructure other, bool modifiedOnly)
        {
            QSimPhoneNumber.GetValuesFrom(other.QSimPhoneNumber, modifiedOnly);
            QSimPin.GetValuesFrom(other.QSimPin, modifiedOnly);
            QTelephoneOperatorsRoamingCodes.GetValuesFrom(other.QTelephoneOperatorsRoamingCodes, modifiedOnly);
            QBlockCodes.GetValuesFrom(other.QBlockCodes, modifiedOnly);
            QGsmNetworkCouplingStrategy.GetValuesFrom(other.QGsmNetworkCouplingStrategy, modifiedOnly);
            QModemPowerOnStrategyAtEndOfMetrologicalDay.GetValuesFrom(other.QModemPowerOnStrategyAtEndOfMetrologicalDay, modifiedOnly);
            QPowerOnMonthlyStrategy.GetValuesFrom(other.QPowerOnMonthlyStrategy, modifiedOnly);
        }

        public override string ToString()
        {
            try
            {
                StringBuilder sb = new StringBuilder();
                sb.AppendFormat("SimPhoneNumber = {0}", QSimPhoneNumber.Value.ValueToString())
                  .Append(", ")
                  .AppendFormat("SimPin = {0}", QSimPin.Value.ValueToString())
                  .Append(", ")
                  .AppendFormat("TelephoneOperatorsRoamingCodes = {0}", QTelephoneOperatorsRoamingCodes.Value.ValueToString())
                  .Append(", ")
                  .AppendFormat("BlockCodes = {0}", QBlockCodes.Value.ValueToString())
                  .Append(", ")
                  .AppendFormat("GsmNetworkCouplingStrategy = {0}", QGsmNetworkCouplingStrategy.Value.ValueToString())
                  .Append(", ")
                  .AppendFormat("PowerOnStrategyAtEndOfMetrologicalDay = {0}", QModemPowerOnStrategyAtEndOfMetrologicalDay.Value.ValueToString())
                  .Append(", ")
                  .AppendFormat("PowerOnMonthlyStrategy = {0}", QPowerOnMonthlyStrategy.Value.ValueToString());

                return sb.ToString();
            }
            catch (Exception ex)
            {
                TrnLogger.Instance.WriteError(ex);
                return base.ToString();
            }
        }
    }
}