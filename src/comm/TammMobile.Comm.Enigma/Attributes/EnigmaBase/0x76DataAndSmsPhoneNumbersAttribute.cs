using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using TammMobile.Comm.Enigma.Types;
using TammMobile.Comm.Enigma.Extensions;
using TammMobile.Core.Devices;
using TammMobile.Core.Activities;
using Terranova.CrossPlatform.Core.Abstractions;

namespace TammMobile.Comm.Enigma.Attributes.EnigmaBase
{
    public class DataAndSmsPhoneNumbersAttribute : EnigmaFieldBase<DataAndSmsPhoneNumbersStructure>
    {
        protected static readonly MicroOperationParam SupportedMicroOpeParam = MicroOperationParam.Unassigned;
        protected static readonly ModelParam[] SupportedModelParams = new ModelParam[]
        {
            ModelParam.EnigmaNext,
            ModelParam.EnigmaDroneKompact,
        };

        public DataAndSmsPhoneNumbersAttribute()
            : this(null)
        {
        }

        public DataAndSmsPhoneNumbersAttribute(IDevice device)
            : base(0x76, TMDeviceFieldWriteMode.Program, device, SupportedMicroOpeParam, SupportedModelParams)
        {
            Value = new DataAndSmsPhoneNumbersStructure();
        }

        public static TMDeviceFieldInfo CreateInfo()
        {
            return new TMDeviceFieldInfo(typeof(DataAndSmsPhoneNumbersAttribute), SupportedMicroOpeParam, SupportedModelParams);
        }

        protected override void OnAcknowledgeReading(ITMDeviceData valuesForReading)
        {
            var enigmaValues = valuesForReading.Enigma;

            DoSafe(() => enigmaValues.PrimaryDataClientNumber.SetValue(Value.QPrimaryDataClientNumber.Value.ToASCIIDecodedStringEmptyIfNull(), ValueException),
                    ex => enigmaValues.PrimaryDataClientNumber.Invalidate(ex));

            DoSafe(() => enigmaValues.SMSMainClientNumber.SetValue(Value.QSMSMainClientNumber.Value.ToASCIIDecodedStringEmptyIfNull(), ValueException),
                    ex => enigmaValues.SMSMainClientNumber.Invalidate(ex));

            DoSafe(() => enigmaValues.SMSPostcardsClientNumber.SetValue(Value.QSMSPostcardsClientNumber.Value.ToASCIIDecodedStringEmptyIfNull(), ValueException),
                    ex => enigmaValues.SMSPostcardsClientNumber.Invalidate(ex));

            DoSafe(() => enigmaValues.SMSAlarmsClientNumber.SetValue(Value.QSMSAlarmsClientNumber.Value.ToASCIIDecodedStringEmptyIfNull(), ValueException),
                    ex => enigmaValues.SMSAlarmsClientNumber.Invalidate(ex));
        }

        protected override void OnAcknowledgeWriting(ITMDeviceData valuesForReading, ITMDeviceData valuesForWriting)
        {
            var enigmaForReading = valuesForReading.Enigma;
            var enigmaForWriting = valuesForWriting.Enigma;

            if (Value.QPrimaryDataClientNumber.IsValueTouched())
                enigmaForReading.PrimaryDataClientNumber.SetValue(enigmaForWriting.PrimaryDataClientNumber.Value, enigmaForWriting.PrimaryDataClientNumber.ValueException);

            if (Value.QSMSMainClientNumber.IsValueTouched())
                enigmaForReading.SMSMainClientNumber.SetValue(enigmaForWriting.SMSMainClientNumber.Value, enigmaForWriting.SMSMainClientNumber.ValueException);

            if (Value.QSMSPostcardsClientNumber.IsValueTouched())
                enigmaForReading.SMSPostcardsClientNumber.SetValue(enigmaForWriting.SMSPostcardsClientNumber.Value, enigmaForWriting.SMSPostcardsClientNumber.ValueException);

            if (Value.QSMSAlarmsClientNumber.IsValueTouched())
                enigmaForReading.SMSAlarmsClientNumber.SetValue(enigmaForWriting.SMSAlarmsClientNumber.Value, enigmaForWriting.SMSAlarmsClientNumber.ValueException);
        }

        public override void SetValue(ITMDeviceData valuesForReading, ITMDeviceData valuesForWriting)
        {
            var enigmaForReading = valuesForReading.Enigma;
            var enigmaForWriting = valuesForWriting.Enigma;

            QSetClientNumber(Value.QPrimaryDataClientNumber,
                                    enigmaForReading.PrimaryDataClientNumber.Value,
                                    enigmaForWriting.PrimaryDataClientNumber.Value);

            QSetClientNumber(Value.QSMSMainClientNumber,
                                    enigmaForReading.SMSMainClientNumber.Value,
                                    enigmaForWriting.SMSMainClientNumber.Value);

            QSetClientNumber(Value.QSMSPostcardsClientNumber,
                                    enigmaForReading.SMSPostcardsClientNumber.Value,
                                    enigmaForWriting.SMSPostcardsClientNumber.Value);

            QSetClientNumber(Value.QSMSAlarmsClientNumber,
                                    enigmaForReading.SMSAlarmsClientNumber.Value,
                                    enigmaForWriting.SMSAlarmsClientNumber.Value);

            SetValue(Value);
        }

        private void QSetClientNumber(QualifiedByteArray destination, string valueForReading, string valueForWriting)
        {
            if (!valueForWriting.IsNullOrWhiteSpace() && !valueForWriting.StartsWith("+"))
                valueForWriting = "+" + valueForWriting;

            if (valueForWriting != valueForReading)
                destination.Value = valueForWriting.ToByteArrayWithZerosIfNull(destination.Size);
        }

        public override DataAndSmsPhoneNumbersStructure Value { get; protected set; }
    }
}