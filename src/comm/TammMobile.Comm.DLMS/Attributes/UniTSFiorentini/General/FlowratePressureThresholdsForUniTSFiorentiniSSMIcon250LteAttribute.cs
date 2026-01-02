using TammMobile.Comm.Dlms.Types.General.Fiorentini;
using TammMobile.Core.Activities;
using TammMobile.Core.Devices;
using Tsm.Dlms.Type;

namespace TammMobile.Comm.Dlms.Attributes.UniTSFiorentini.General
{
    public class FlowratePressureThresholdsForUniTSFiorentiniSSMIcon250LteAttribute : DLMSAttribute<DLMSFlowrateThresholdsForSSMIcon250Lte>
    {
        protected static readonly MicroOperationParam SupportedMicroOpeParam = MicroOperationParam.Unassigned;
        protected static readonly TammDeviceFieldModelParam[] SupportedModelParams = new TammDeviceFieldModelParam[] { TammDeviceFieldModelParam.FLOWRATE_PRESSURE_THRESHOLDS_FIORENTINI_SSM_ICON250_LTE };

        public FlowratePressureThresholdsForUniTSFiorentiniSSMIcon250LteAttribute(ITMDevice device)
            : this(new byte[] { 7, 128, 93, 39, 255, 46 }, 1, 2, device)
        {
        }

        public FlowratePressureThresholdsForUniTSFiorentiniSSMIcon250LteAttribute(byte[] obis, ushort classId, byte id, ITMDevice device)
            : base(obis, classId, id, device, SupportedMicroOpeParam, SupportedModelParams)
        {
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(FlowratePressureThresholdsForUniTSFiorentiniSSMIcon250LteAttribute), SupportedMicroOpeParam, SupportedModelParams);
        }

        protected override void OnAcquireValue(object value)
        {
            DlmsData[] dlmsData = ((object[])value) as DlmsData[];

            var flowrateThresholds = new DLMSFlowrateThresholdsForSSMIcon250Lte();
            flowrateThresholds.HighHighThresholdFlowRate = (ushort)dlmsData[0].Value;
            flowrateThresholds.HighThresholdFlowRate = (ushort)dlmsData[1].Value;

            SetValue(flowrateThresholds);
        }

        protected override void OnAcknowledgeReading(IDeviceValues valuesForReading)
        {
            valuesForReading.MaximumFlowrateThreshold.SetValue(Value.HighHighThresholdFlowRate);
            valuesForReading.HighFlowrateThreshold.SetValue(Value.HighThresholdFlowRate);
        }

        public override void InvalidateReading(TammDeviceValueException exInvalidate, IDeviceValues valuesForReading)
        {
            valuesForReading.MaximumFlowrateThreshold.Invalidate(exInvalidate);
            valuesForReading.HighFlowrateThreshold.Invalidate(exInvalidate);
        }

        public override DLMSFlowrateThresholdsForSSMIcon250Lte Value { get; protected set; }
    }
}
