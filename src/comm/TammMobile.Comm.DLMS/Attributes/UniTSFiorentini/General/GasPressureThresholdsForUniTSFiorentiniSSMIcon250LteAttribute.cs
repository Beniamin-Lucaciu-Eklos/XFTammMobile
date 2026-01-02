using System;
using System.Globalization;
using TammMobile.Comm.Dlms.Types.General.Fiorentini;
using TammMobile.Core.Activities;
using TammMobile.Core.Devices;
using Tsm.Dlms.Type;

namespace TammMobile.Comm.Dlms.Attributes.UniTSFiorentini.General
{
    public class GasPressureThresholdsForUniTSFiorentiniSSMIcon250LteAttribute : DLMSAttribute<DLMSPressureThresholdsForSSMIcon250Lte>
    {
        protected static readonly MicroOperationParam SupportedMicroOpeParam = MicroOperationParam.Unassigned;
        protected static readonly TammDeviceFieldModelParam[] SupportedModelParams = new TammDeviceFieldModelParam[] { TammDeviceFieldModelParam.PRESSURE_THRESHOLDS_FIORENTINI_SSM_ICON250_LTE };

        public GasPressureThresholdsForUniTSFiorentiniSSMIcon250LteAttribute(ITMDevice device)
            : this(new byte[] { 7, 128, 93, 39, 255, 45 }, 1, 2, device)
        {
        }

        public GasPressureThresholdsForUniTSFiorentiniSSMIcon250LteAttribute(byte[] obis, ushort classId, byte id, ITMDevice device)
            : base(obis, classId, id, device, SupportedMicroOpeParam, SupportedModelParams)
        {
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(GasPressureThresholdsForUniTSFiorentiniSSMIcon250LteAttribute), SupportedMicroOpeParam, SupportedModelParams);
        }

        public override Tsm.Dlms.Type.DlmsData TypedValue
        {
            get
            {
                DlmsStruct content = new DlmsStruct(
                                     new DlmsDoubleLong(Convert.ToInt32(Value.LowLowThresholdPressure, CultureInfo.InvariantCulture)),
                                     new DlmsDoubleLong(Convert.ToInt32(Value.LowThresholdPressure, CultureInfo.InvariantCulture)),
                                     new DlmsDoubleLong(Convert.ToInt32(Value.HighThresholdPressure, CultureInfo.InvariantCulture)),
                                     new DlmsDoubleLong(Convert.ToInt32(Value.HighHighThresholdPressure, CultureInfo.InvariantCulture))
                                     );
                return content;
            }
        }

        public override void SetValue(IDeviceValues valuesForReading, IDeviceValues valuesForWriting)
        {
            DLMSPressureThresholdsForSSMIcon250Lte gasPressure = new DLMSPressureThresholdsForSSMIcon250Lte();
            gasPressure.LowLowThresholdPressure = Convert.ToInt32(valuesForWriting.MinimumPressureThreshold.Value, CultureInfo.InvariantCulture);
            gasPressure.LowThresholdPressure = Convert.ToInt32(valuesForWriting.LowPressureThreshold.Value, CultureInfo.InvariantCulture);
            gasPressure.HighThresholdPressure = Convert.ToInt32(valuesForWriting.HighPressureThreshold.Value, CultureInfo.InvariantCulture);
            gasPressure.HighHighThresholdPressure = Convert.ToInt32(valuesForWriting.MaximumPressureThreshold.Value, CultureInfo.InvariantCulture);

            SetValue(gasPressure);
        }

        protected override void OnAcquireValue(object value)
        {
            DlmsData[] dlmsData = ((object[])value) as DlmsData[];

            var pressureThresholds = new DLMSPressureThresholdsForSSMIcon250Lte
            {
                LowLowThresholdPressure = Convert.ToInt32(dlmsData[0].Value, CultureInfo.InvariantCulture),
                LowThresholdPressure = Convert.ToInt32(dlmsData[1].Value, CultureInfo.InvariantCulture),
                HighThresholdPressure = Convert.ToInt32(dlmsData[2].Value, CultureInfo.InvariantCulture),
                HighHighThresholdPressure = Convert.ToInt32(dlmsData[3].Value, CultureInfo.InvariantCulture)
            };

            SetValue(pressureThresholds);
        }

        protected override void OnAcknowledgeReading(IDeviceValues valuesForReading)
        {
            valuesForReading.MinimumPressureThreshold.SetValue(Value.LowLowThresholdPressure);
            valuesForReading.LowPressureThreshold.SetValue(Value.LowThresholdPressure);
            valuesForReading.HighPressureThreshold.SetValue(Value.HighThresholdPressure);
            valuesForReading.MaximumPressureThreshold.SetValue(Value.HighHighThresholdPressure);
        }

        protected override void OnAcknowledgeWriting(IDeviceValues valuesForReading, IDeviceValues valuesForWriting)
        {
            valuesForReading.MinimumPressureThreshold.SetValue(valuesForWriting.MinimumPressureThreshold.Value, valuesForWriting.MinimumPressureThreshold.ValueException);
            valuesForReading.LowPressureThreshold.SetValue(valuesForWriting.LowPressureThreshold.Value, valuesForWriting.LowPressureThreshold.ValueException);
            valuesForReading.HighPressureThreshold.SetValue(valuesForWriting.HighPressureThreshold.Value, valuesForWriting.HighPressureThreshold.ValueException);
            valuesForReading.MaximumPressureThreshold.SetValue(valuesForWriting.MaximumPressureThreshold.Value, valuesForWriting.MaximumPressureThreshold.ValueException);


            valuesForReading.CommunicationPrioritySsmIcon250Lte.SetValue(valuesForWriting.CommunicationPrioritySsmIcon250Lte.Value, valuesForWriting.CommunicationPrioritySsmIcon250Lte.ValueException);
        }

        public override void InvalidateReading(TammDeviceValueException exInvalidate, IDeviceValues valuesForReading)
        {
            valuesForReading.MinimumPressureThreshold.Invalidate(exInvalidate);
            valuesForReading.LowPressureThreshold.Invalidate(exInvalidate);
            valuesForReading.HighPressureThreshold.Invalidate(exInvalidate);
            valuesForReading.MaximumPressureThreshold.Invalidate(exInvalidate);
        }

        public override DLMSPressureThresholdsForSSMIcon250Lte Value { get; protected set; }
    }
}
