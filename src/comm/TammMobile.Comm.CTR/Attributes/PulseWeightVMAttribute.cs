using SACObjects.Communications.Protocols;
using SACObjects.Communications.Strategies;
using SharedDataStore;
using TammMobile.Comm.Ctr.Layers;
using TammMobile.Comm.Shared.Sac;
using TammMobile.Core.Activities;
using TammMobile.Core.Devices;
using Terranova.CrossPlatform.Core.Abstractions;

namespace TammMobile.Comm.Ctr.Attributes
{
    public class PulseWeightVMAttribute : CtrDeviceField<float>
    {
        protected static readonly MicroOperationParam SupportedMicroOpeParam = MicroOperationParam.Unassigned;
        protected static readonly TammDeviceFieldModelParam[] SupportedModelParams = new TammDeviceFieldModelParam[] { TammDeviceFieldModelParam.PULSE_WEIGHT_VM };

        public PulseWeightVMAttribute(ITMDevice device)
            : base(CtrObj.Imp_Vm, device, SupportedMicroOpeParam, SupportedModelParams)
        {
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(PulseWeightVMAttribute), SupportedMicroOpeParam, SupportedModelParams);
        }

        protected override void OnAcquireValue(TMSacStrategyResult value)
        {
            ConfigParametersGroup cpg = null;

            if (value.CurrentDeviceConfiguration is GasMeterConfiguration gmc)
            {
                if (gmc.ConfigParameters == null)
                    gmc.ConfigParameters = new ConfigParametersGroup();
                cpg = gmc.ConfigParameters;
            }

            SetValue((float)cpg.Imp_Vm.Value);
        }

        protected override void OnAcknowledgeReading(IDeviceValues valuesForReading)
        {
            valuesForReading.PulseWeightVM.SetValue(Value, ValueException);
        }

        public override void InvalidateReading(TammDeviceValueException exInvalidate, IDeviceValues valuesForReading)
        {
            valuesForReading.PulseWeightVM.Invalidate(exInvalidate);
        }

        protected override string BuildDescriptiveValue(IDeviceValues values)
        {
            string descriptiveValue = values.PulseWeightVM.ValueToString(false);
            return descriptiveValue;
        }

        public override float Value { get; protected set; }

        public override void SetValue(IDeviceValues valuesForReading, IDeviceValues valuesForWriting)
        {
            SetValue(valuesForWriting.PulseWeightVM.Value);
        }

        protected override void OnAcknowledgeWriting(IDeviceValues valuesForReading, IDeviceValues valuesForWriting)
        {
            valuesForReading.PulseWeightVM.SetValue(valuesForWriting.PulseWeightVM.Value, valuesForWriting.PulseWeightVM.ValueException);
        }

        public override object GetTypedValue(ICtrLayer layer)
        {
            ICtrBaseStrategy strategy = layer.GetStrategy();
            string stringValue = Value.ToString();
            byte[] ctrValue = strategy.DataManager.FormatValue(ObjId, stringValue);
            return ctrValue;
        }
    }
}

