using SACObjects.Communications.Protocols;
using System;
using TammMobile.Comm.Ctr.Types;
using TammMobile.Comm.Shared.Sac;
using TammMobile.Core.Activities;
using TammMobile.Core.Devices;

namespace TammMobile.Comm.Ctr.Attributes.DeD;

public class BatteriesRemainingUseTimeImpFCAttribute : CtrDeviceField<CtrBatteriesRemainingUseTimes>
{
    protected static readonly MicroOperationParam SupportedMicroOpeParam = MicroOperationParam.Unassigned;
    protected static readonly TammDeviceFieldModelParam[] SupportedModelParams = new TammDeviceFieldModelParam[] { TammDeviceFieldModelParam.REMAINING_BATTERY_IMP_FC };

    public BatteriesRemainingUseTimeImpFCAttribute(ITMDevice device)
        : base(CtrObj.BatterieAutonomiaResidua, device, SupportedMicroOpeParam, SupportedModelParams)
    {
    }

    public static DeviceFieldInfo CreateInfo()
    {
        return new DeviceFieldInfo(typeof(BatteriesRemainingUseTimeImpFCAttribute), SupportedMicroOpeParam, SupportedModelParams);
    }

    protected override void OnAcquireValue(TMSacStrategyResult value)
    {
        Value = new CtrBatteriesRemainingUseTimes(value.InternalInfo.BatteryMeasurement, value.MeterInfo.BatteryCorrector, value.MeterInfo.BatteryDataLogger, value.MeterInfo.BatteryModem);

        SetValue(Value);
    }

    protected override void OnAcknowledgeReading(IDeviceValues valuesForReading)
    {
        Action<IDeviceValue<BatteryInfo>, EstimatedSeconds> manageBattery = (deviceValue, seconds) =>
        {
            if (seconds != null)
                deviceValue.SetValue(new BatteryInfo(seconds), ValueException);
            else
                deviceValue.Invalidate();
        };

        valuesForReading.Battery0.Invalidate();
        valuesForReading.Battery1.Invalidate();
        manageBattery(valuesForReading.BatteryM1, Value.M1);
        manageBattery(valuesForReading.BatteryM2, Value.M2);
        manageBattery(valuesForReading.BatteryM3, Value.M3);
        manageBattery(valuesForReading.BatteryM4, Value.M4);

    }

    public override void InvalidateReading(TammDeviceValueException exInvalidate, IDeviceValues valuesForReading)
    {
        valuesForReading.Battery0.Invalidate(exInvalidate);
        valuesForReading.Battery1.Invalidate(exInvalidate);
        valuesForReading.BatteryM1.Invalidate(exInvalidate);
        valuesForReading.BatteryM2.Invalidate(exInvalidate);
        valuesForReading.BatteryM3.Invalidate(exInvalidate);
        valuesForReading.BatteryM4.Invalidate(exInvalidate);
    }

    protected override string BuildDescriptiveValue(IDeviceValues values)
    {
        return null;
    }

    public override CtrBatteriesRemainingUseTimes Value { get; protected set; }
}
