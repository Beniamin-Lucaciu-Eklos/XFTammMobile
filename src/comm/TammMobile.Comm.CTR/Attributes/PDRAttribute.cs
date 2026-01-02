using SACObjects.Communications.Protocols;
using SACObjects.Communications.Strategies;
using TammMobile.Comm.Ctr.Layers;
using TammMobile.Comm.Shared.Sac;
using TammMobile.Core.Activities;
using TammMobile.Core.Devices;

namespace TammMobile.Comm.Ctr.Attributes;

public class PdrAttribute : CtrStringAttribute
{
    protected static readonly MicroOperationParam SupportedMicroOpeParam = MicroOperationParam.Unassigned;
    protected static readonly TammDeviceFieldModelParam[] SupportedModelParams = new TammDeviceFieldModelParam[] { TammDeviceFieldModelParam.PDR };

    public PdrAttribute(ITMDevice device)
        : base(CtrObj.Pdr, device, SupportedMicroOpeParam, SupportedModelParams)
    {
    }

    public static DeviceFieldInfo CreateInfo()
    {
        return new DeviceFieldInfo(typeof(PdrAttribute), SupportedMicroOpeParam, SupportedModelParams);
    }

    public override object GetTypedValue(ICtrLayer layer)
    {
        ICtrBaseStrategy strategy = layer.GetStrategy();

        byte[] ctrValue = strategy.DataManager.FormatValue(ObjId, Value);
        return ctrValue;
    }

    protected override void OnAcquireValue(TMSacStrategyResult value)
    {
        var parsedValue = value.CurrentDeviceConfiguration.PDR ?? string.Empty;

        if (parsedValue.Length > 14)
            parsedValue.Substring(parsedValue.Length - 14, 14);
        else
            parsedValue.PadLeft(14, '0');

        SetValue(parsedValue);
    }

    public override void SetValue(IDeviceValues valuesForReading, IDeviceValues valuesForWriting)
    {
        SetValue(valuesForWriting.SupplyPointCode.Value);
    }

    protected override void OnAcknowledgeReading(IDeviceValues valuesForReading)
    {
        valuesForReading.SupplyPointCode.SetValue(Value, ValueException);

        if (Device.Model.Supports(TammDeviceFieldModelParam.SERIAL_NUMBER_BY_PDR))
        {
            valuesForReading.SerialNumber.SetValue(Value, ValueException);
        }
    }

    protected override void OnAcknowledgeWriting(IDeviceValues valuesForReading, IDeviceValues valuesForWriting)
    {
        valuesForReading.SupplyPointCode.SetValue(valuesForWriting.SupplyPointCode.Value, valuesForWriting.SupplyPointCode.ValueException);
    }

    public override void InvalidateReading(TammDeviceValueException exInvalidate, IDeviceValues valuesForReading)
    {
        valuesForReading.SupplyPointCode.Invalidate(exInvalidate);
    }

    protected override string BuildDescriptiveValue(IDeviceValues values)
    {
        return Value;
    }
}
