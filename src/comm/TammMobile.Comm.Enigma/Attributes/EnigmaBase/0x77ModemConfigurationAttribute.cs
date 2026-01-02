using System;
using System.Linq;
using System.Text;
using TammMobile.Comm.Enigma.Types;
using TammMobile.Comm.Enigma.Extensions;
using TammMobile.Core.Devices;
using TammMobile.Core.Activities;
using Terranova.CrossPlatform.Core.Abstractions;

namespace TammMobile.Comm.Enigma.Attributes.EnigmaBase
{
    public class ModemConfigurationAttribute : EnigmaFieldBase<ModemConfigurationStructure>
    {
        protected static readonly MicroOperationParam SupportedMicroOpeParam = MicroOperationParam.Unassigned;
        protected static readonly ModelParam[] SupportedModelParams = new ModelParam[]
        {
            ModelParam.EnigmaNext,
            ModelParam.EnigmaDroneKompact,
        };

        public ModemConfigurationAttribute()
            : this(null)
        {
        }

        public ModemConfigurationAttribute(IDevice device)
            : base(0x77, TMDeviceFieldWriteMode.Program, device, SupportedMicroOpeParam, SupportedModelParams)
        {
            Value = new ModemConfigurationStructure();
        }

        public static TMDeviceFieldInfo CreateInfo()
        {
            return new TMDeviceFieldInfo(typeof(ModemConfigurationAttribute), SupportedMicroOpeParam, SupportedModelParams);
        }

        protected override void OnAcknowledgeReading(ITMDeviceData valuesForReading)
        {
            var enigmaValues = valuesForReading.Enigma;

            DoSafe(() => valuesForReading.Enigma.RawReadModemConfiguration.SetValue(Value, ValueException),
                    ex => valuesForReading.Enigma.RawReadModemConfiguration.Invalidate(ex));

            DoSafe(() => valuesForReading.SimTelephoneNumber.SetValue(Value.QSimPhoneNumber.Value.ToASCIIDecodedStringNullIfEmpty(), ValueException),
                    ex => valuesForReading.SimTelephoneNumber.Invalidate(ex));

            DoSafe(() => valuesForReading.SimPin.SetValue(Value.QSimPin.Value.ToASCIIDecodedStringNullIfEmpty(), ValueException),
                    ex => valuesForReading.SimPin.Invalidate(ex));

            //EX999DK Actually not implemented for DK
            //DoSafe(() => enigmaValues.GSMNetworkCouplingStrategy.SetValue(ExtractGsmNetworkConnectionStrategy(Value.QGsmNetworkCouplingStrategy.Value), ValueException),
            //        ex => enigmaValues.GSMNetworkCouplingStrategy.Invalidate(ex));

            //EX999DK Actually not implemented for DK
            //DoSafe(() => enigmaValues.TelephoneOperatorsRoamingCodes.SetValue(ExtractFirstRoamingCode(Value.QTelephoneOperatorsRoamingCodes.Value).ToASCIIDecodedString(), ValueException),
            //        ex => enigmaValues.TelephoneOperatorsRoamingCodes.Invalidate(ex));

            DoSafe(() =>
                    {
                        valuesForReading.AwakeningTime1.SetValue(Value.QModemPowerOnStrategyAtEndOfMetrologicalDay.Value.WakeUpMinutes, ValueException);
                    },
                    ex =>
                    {
                        valuesForReading.AwakeningTime1.Invalidate();
                    });
        }

        protected override void OnAcknowledgeWriting(ITMDeviceData valuesForReading, ITMDeviceData valuesForWriting)
        {
            var enigmaForReading = valuesForReading.Enigma;
            var enigmaForWriting = valuesForWriting.Enigma;

            valuesForReading.Enigma.RawReadModemConfiguration.SetValue(Value, ValueException);

            valuesForReading.SimTelephoneNumber.SetValue(valuesForWriting.SimTelephoneNumber.Value, valuesForWriting.SimTelephoneNumber.ValueException);

            valuesForReading.SimPin.SetValue(valuesForWriting.SimPin.Value, valuesForWriting.SimPin.ValueException);

            //EX999DK Actually not implemented for DK
            //    enigmaForReading.GSMNetworkCouplingStrategy.SetValue(enigmaForWriting.GSMNetworkCouplingStrategy.Value, enigmaForWriting.GSMNetworkCouplingStrategy.ValueException);

            //EX999DK Actually not implemented for DK
            //    enigmaForReading.TelephoneOperatorsRoamingCodes.SetValue(enigmaForWriting.TelephoneOperatorsRoamingCodes.Value, enigmaForWriting.TelephoneOperatorsRoamingCodes.ValueException);

            valuesForReading.AwakeningTime1.SetValue(valuesForWriting.AwakeningTime1.Value);
        }

        public override void SetValue(ITMDeviceData valuesForReading, ITMDeviceData valuesForWriting)
        {
            var enigmaForReading = valuesForReading.Enigma;
            var enigmaForWriting = valuesForWriting.Enigma;

            ModemConfigurationStructure lastReadStructure = (ModemConfigurationStructure)enigmaForReading.RawReadModemConfiguration.Value;

            ModemConfigurationStructure newValue = new ModemConfigurationStructure();
            newValue.GetValuesFrom(lastReadStructure);

            newValue.QSimPhoneNumber.Value = valuesForWriting.SimTelephoneNumber.Value.ToByteArrayWithZerosIfNull(lastReadStructure.QSimPhoneNumber.Size);

            if (!valuesForWriting.SimPin.Value.IsNullOrEmpty())
                newValue.QSimPin.Value = valuesForWriting.SimPin.Value.ToByteArrayWithZerosIfNull(lastReadStructure.QSimPin.Size);
            else
                newValue.QSimPin.Value = new byte[lastReadStructure.QSimPin.Size];

            //EX999DK Actually not implemented for DK
            //    originalStructure.QGsmNetworkCouplingStrategy.Value = ConvertGsmNetworkConnectionStrategyToByte(enigmaForWriting.GSMNetworkCouplingStrategy.Value);

            //EX999DK Actually not implemented for DK
            //QSetTelephoneOperatorsRoamingCodes(enigmaForReading, enigmaForWriting);

            if (enigmaForWriting.IsResetModemPowerOnCurrentCount.IsValid
                && enigmaForWriting.IsResetModemPowerOnCurrentCount.Value)
            {
                newValue.ApplyBlockCodesDefaultValues();
                newValue.QBlockCodes.TouchValue();
            }

            newValue.ApplyModemPowerOnStrategyDefaultValues();
            newValue.QPowerOnMonthlyStrategy.TouchValue();

            newValue.QModemPowerOnStrategyAtEndOfMetrologicalDay.Value.WakeUpMinutes = valuesForWriting.AwakeningTime1.Value.Value;
            newValue.QModemPowerOnStrategyAtEndOfMetrologicalDay.TouchValue();

            SetValue(newValue);
        }

        private EnigmaNetworkCouplingStrategy ExtractGsmNetworkConnectionStrategy(byte value)
        {
            switch (value)
            {
                case 1:
                    return EnigmaNetworkCouplingStrategy.ForcedCouplingFirstOperator;
                case 2:
                    return EnigmaNetworkCouplingStrategy.ForcedCouplingSecondOperator;
                case 3:
                    return EnigmaNetworkCouplingStrategy.ForcedCouplingThirdOperator;
                case 4:
                    return EnigmaNetworkCouplingStrategy.ForcedCouplingFourthOperator;
                case 5:
                    return EnigmaNetworkCouplingStrategy.CyclicallyAttemptBetweenAllFourOperators;
                case 0:
                default:
                    return EnigmaNetworkCouplingStrategy.AutomaticAttachmentToNetwork;
            }
        }

        private byte ConvertGsmNetworkConnectionStrategyToByte(EnigmaNetworkCouplingStrategy value)
        {
            switch (value)
            {
                case EnigmaNetworkCouplingStrategy.ForcedCouplingFirstOperator:
                    return 1;
                case EnigmaNetworkCouplingStrategy.ForcedCouplingSecondOperator:
                    return 2;
                case EnigmaNetworkCouplingStrategy.ForcedCouplingThirdOperator:
                    return 3;
                case EnigmaNetworkCouplingStrategy.ForcedCouplingFourthOperator:
                    return 4;
                case EnigmaNetworkCouplingStrategy.CyclicallyAttemptBetweenAllFourOperators:
                    return 5;
                case EnigmaNetworkCouplingStrategy.AutomaticAttachmentToNetwork:
                default:
                    return 0;
            }
        }

        private byte[] ExtractFirstRoamingCode(byte[] values)
        {
            return values.Take(5).ToArray();
        }

        private void QSetTelephoneOperatorsRoamingCodes(IEnigmaDeviceValues enigmaForReading, IEnigmaDeviceValues enigmaForWriting)
        {
            if (enigmaForWriting.TelephoneOperatorsRoamingCodes.Value != enigmaForReading.TelephoneOperatorsRoamingCodes.Value)
            {
                byte[] content = new byte[Value.QTelephoneOperatorsRoamingCodes.Size];

                byte[] firstRoamingCode = Encoding.ASCII.GetBytes(enigmaForWriting.TelephoneOperatorsRoamingCodes.Value);
                Buffer.BlockCopy(firstRoamingCode, 0, content, 0, firstRoamingCode.Length);

                Value.QTelephoneOperatorsRoamingCodes.Value = content;
            }
        }


        public override ModemConfigurationStructure Value { get; protected set; }
    }
}
