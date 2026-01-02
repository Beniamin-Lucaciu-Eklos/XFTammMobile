using TammMobile.Comm.Dlms.Attributes.DlmsBase.General;
using TammMobile.Comm.Dlms.Attributes.LLSCP.LandisGyr.Firmware;
using TammMobile.Comm.Dlms.Attributes.UniTS.General;
using TammMobile.Core.Activities;
using TammMobile.Core.Devices;
using Terranova.EIP.Plugin.MDM.Abstractions;

namespace TammMobile.Comm.Dlms
{
    public interface IDLMSIdentityData : IDeviceIdentityData
    {
        LdnBaseAttribute Ldn { get; }

        bool IsLdnSupported { get; }

        MeteringPointIdBaseAttribute SupplyPointCode { get; }

        bool IsSupplyPointCodeSupported { get; }

        IMFrameCounterBaseAttribute IMFrameCounter { get; }

        bool IsIMFrameCounterSupported { get; }

        MGOfflineFrameCounterBaseAttribute MgFrameCounter { get; }

        bool IsMgFrameCounterSupported { get; }

        //TMBL [CR] remove from here
        FirmwareVersionForUniTSLandisGyrZMDAttribute LandisFirmwareVersion { get; }

        bool IsLandisFirmwareVersionSupported { get; }
    }

    public class DLMSIdentityData : DeviceIdentityData, IDLMSIdentityData
    {
        public DLMSIdentityData(ITMDevice device)
            : base(device)
        {
            Initialize();
        }

        private void Initialize()
        {
            DeviceOperationMap operationMap = DLMSOperationMapResolver.DoIt(Model.Kind, Model.ModelVersion);

            Ldn = operationMap.CreateFieldIfSupported<LdnForUniTSAttribute>(Device, DeviceOperationKind.SRN_G, TammDeviceFieldModelParam.LDN, true);
            if (IsLdnSupported)
            {
                Ldn.SetValue(Device.SerialNumber.Value);
            }
            
            IMFrameCounter = operationMap.CreateFieldIfSupported<IMFrameCounterBaseAttribute>(Device, DeviceOperationKind.FRC_G, TammDeviceFieldModelParam.IM_FRAME_COUNTER, true);
            if (IsIMFrameCounterSupported)
            {
                IMFrameCounter.SetValue(Device.IMFrameCounter.Value);
            }

            MgFrameCounter = operationMap.CreateFieldIfSupported<MGOfflineFrameCounterBaseAttribute>(Device, DeviceOperationKind.FRC_G, TammDeviceFieldModelParam.MG_FRAME_COUNTER, true);
            if (IsMgFrameCounterSupported)
            {
                MgFrameCounter.SetValue(Device.MGFrameCounter.Value);
            }

            if (Model.Service != MdmServiceKind.Electric)
            {
                SupplyPointCode = operationMap.CreateFieldIfSupported<MeteringPointIdBaseAttribute>(Device, DeviceOperationKind.PDR_G, TammDeviceFieldModelParam.PDR, true);
            }
            else
            {
                SupplyPointCode = operationMap.CreateFieldIfSupported<MeteringPointIdBaseAttribute>(Device, DeviceOperationKind.MPI_G, TammDeviceFieldModelParam.POD, true);
            }

            if (IsSupplyPointCodeSupported)
            {
                SupplyPointCode.SetValue(Device.SupplyPointCode.Value);
            }

            if (Model.ProtocolVersion == ProtocolVersion.DLMS_LLSCP_LANDISGYR)
            {
                LandisFirmwareVersion = new FirmwareVersionForUniTSLandisGyrZMDAttribute(Device);
            }

            if (IsLandisFirmwareVersionSupported)
            {
                LandisFirmwareVersion.SetValue(Device.FirmwareVersion.Value);
            }
        }

        public LdnBaseAttribute Ldn { get; private set; }

        public bool IsLdnSupported => Ldn is not null;

        public IMFrameCounterBaseAttribute IMFrameCounter { get; private set; }

        public bool IsIMFrameCounterSupported => IMFrameCounter is not null;

        public MGOfflineFrameCounterBaseAttribute MgFrameCounter { get; private set; }

        public bool IsMgFrameCounterSupported => MgFrameCounter is not null;

        public MeteringPointIdBaseAttribute SupplyPointCode { get; private set; }

        public bool IsSupplyPointCodeSupported => SupplyPointCode is not null;

        //TMBL [CR] remove from here
        public FirmwareVersionForUniTSLandisGyrZMDAttribute LandisFirmwareVersion { get; private set; }

        public bool IsLandisFirmwareVersionSupported => LandisFirmwareVersion is not null;
    }
}