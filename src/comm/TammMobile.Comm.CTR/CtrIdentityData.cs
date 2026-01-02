using TammMobile.Comm.Ctr.Attributes;
using TammMobile.Comm.Ctr.Maps;
using TammMobile.Comm.Ctr.Types;
using TammMobile.Core.Activities;
using TammMobile.Core.Devices;

namespace TammMobile.Comm.Ctr;

public interface ICtrIdentityData : IDeviceIdentityData
{
    PdrAttribute Pdr { get; }

    MeterInfoAttribute MeterInfo { get; }

    bool IsMeterInfoSupported { get; }
}

public class CtrIdentityData : DeviceIdentityData, ICtrIdentityData
{
    public CtrIdentityData(ITMDevice device)
        : base(device)
    {
        Initialize();
    }

    private void Initialize()
    {
        DeviceOperationMap operationMap = CtrOperationMapResolver.DoIt(Model.Kind, Model.ModelVersion);

        Pdr = operationMap.CreateFieldIfSupported<PdrAttribute>(Device, DeviceOperationKind.PDR_G, TammDeviceFieldModelParam.PDR, true);
        Pdr.SetValue(Device.SupplyPointCode.Value);

        MeterInfo = operationMap.CreateFieldIfSupported<MeterInfoAttribute>(Device, DeviceOperationKind.GDI_G, TammDeviceFieldModelParam.CTR_ALL_PAR, true);
        if (IsMeterInfoSupported)
        {
            var meterInfo = new MeterInfoExtended();
            meterInfo.MeterInfo.VF = Device.FirmwareVersion.Value;
            meterInfo.MeterInfo.CIA = Device.DeviceId.Value;
            meterInfo.MeterInfo.CCA = Device.ManufacturerID.Value;
            meterInfo.MeterInfo.CAP = Device.DeviceClass.Value;
            meterInfo.CCode = Device.DeviceCode.Value;

            MeterInfo.SetValue(meterInfo);
        }
    }

    public PdrAttribute Pdr { get; private set; }

    public MeterInfoAttribute MeterInfo { get; private set; }

    public bool IsPdrSupported => Pdr is not null;

    public bool IsMeterInfoSupported => MeterInfo is not null;
}