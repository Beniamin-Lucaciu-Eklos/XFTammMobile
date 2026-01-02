using System;
using System.Collections;
using System.Globalization;
using TammMobile.Core.Activities;
using TammMobile.Core.Devices;

namespace TammMobile.Comm.Dlms.Attributes.UniTSNBioT.Communication
{
    public class PP4NetworkStatusUniTSAttribute : DLMSAttribute<UniTSPP4NetworkStatusModeFlags>
    {
        protected static readonly MicroOperationParam SupportedMicroOpeParam = MicroOperationParam.Unassigned;
        protected static readonly TammDeviceFieldModelParam[] SupportedModelParams = new TammDeviceFieldModelParam[] { TammDeviceFieldModelParam.PP4_NETWORK_STATUS };

        public PP4NetworkStatusUniTSAttribute(ITMDevice device)
            : this(device, SupportedMicroOpeParam, SupportedModelParams)
        {
        }

        public PP4NetworkStatusUniTSAttribute(ITMDevice device, MicroOperationParam supportedMicroOpeParam, TammDeviceFieldModelParam[] supportedModelParams)
            : base(new byte[] { 0, 1, 96, 5, 4, 255 }, 1, 2, device, supportedMicroOpeParam, supportedModelParams)
        {
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(PP4NetworkStatusUniTSAttribute), SupportedMicroOpeParam, SupportedModelParams);
        }

        protected override void OnAcquireValue(object value)
        {
            BitArray ba = new BitArray(new int[] { Convert.ToUInt16(value, CultureInfo.InvariantCulture) });

            var pp4NetworkFlags = new UniTSPP4NetworkStatusModeFlags();
            pp4NetworkFlags.SetFlag(UniTSPP4NetworkStatusMode.RfMode, (bool)ba[0]);
            pp4NetworkFlags.SetFlag(UniTSPP4NetworkStatusMode.NetworkAttachError, (bool)ba[1]);
            pp4NetworkFlags.SetFlag(UniTSPP4NetworkStatusMode.SacConnection, (bool)ba[2]);
            pp4NetworkFlags.SetFlag(UniTSPP4NetworkStatusMode.Orphan, (bool)ba[3]);
            pp4NetworkFlags.SetFlag(UniTSPP4NetworkStatusMode.StrategyBit4, (bool)ba[4]);
            pp4NetworkFlags.SetFlag(UniTSPP4NetworkStatusMode.StrategyBit5, (bool)ba[5]);
            pp4NetworkFlags.SetFlag(UniTSPP4NetworkStatusMode.LocalCommunication, (bool)ba[6]);
            pp4NetworkFlags.SetFlag(UniTSPP4NetworkStatusMode.CommunicationTimeout, (bool)ba[7]);

            Value = pp4NetworkFlags;
        }

        protected override void OnAcknowledgeReading(IDeviceValues valuesForReading)
        {
            valuesForReading.PP4NetworkStatus.SetValue(Value, ValueException);
        }

        public bool IsSACConnectionTestSuccesful()
        {
            return Value.GetFlag(UniTSPP4NetworkStatusMode.SacConnection);
        }

        public override UniTSPP4NetworkStatusModeFlags Value { get; protected set; }
    }
}
