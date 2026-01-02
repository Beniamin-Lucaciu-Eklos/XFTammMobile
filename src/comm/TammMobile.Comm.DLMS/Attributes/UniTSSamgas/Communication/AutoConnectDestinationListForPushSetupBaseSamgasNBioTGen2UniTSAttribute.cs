using System;
using TammMobile.Comm.Dlms.Attributes.UniTS.Communication;
using TammMobile.Comm.Dlms.Helpers;
using TammMobile.Comm.Dlms.Types;
using TammMobile.Core.Activities;
using TammMobile.Core.Devices;

namespace TammMobile.Comm.Dlms.Attributes.UniTSNBIoT.Communication
{
    public abstract class AutoConnectDestinationListForPushSetupBaseSamgasNBioTGen2UniTSAttribute : AutoConnectDestinationListForPushSetupBaseUniTS12Attribute
    {
        public AutoConnectDestinationListForPushSetupBaseSamgasNBioTGen2UniTSAttribute(byte[] obis, ushort classId, byte id, ITMDevice device, MicroOperationParam microOpeParam, params TammDeviceFieldModelParam[] modelParams)
            : base(obis, classId, id, device, microOpeParam, modelParams)
        { }

        public override Tsm.Dlms.Type.DlmsData TypedValue
        {
            get
            {
                Tsm.Dlms.Type.DlmsData TransportService = new Tsm.Dlms.Type.DlmsEnum(Value.TransportService);
                Tsm.Dlms.Type.DlmsData Destination = new Tsm.Dlms.Type.DlmsOctetString(DLMSHelper.ComposeNBioTDestinationForSamgasGen2(Value.IpAddress, Value.Port));
                Tsm.Dlms.Type.DlmsData Message = new Tsm.Dlms.Type.DlmsEnum(Value.Message);
                return new Tsm.Dlms.Type.DlmsStruct(TransportService, Destination, Message);
            }
        }

        protected override void OnAcquireValue(object value)
        {
            object[] destStructure = (object[])value;
            Value.TransportService = DLMSDestinationParameters.OriginalTransportService = (byte)destStructure[0];

            byte[] Destination = (byte[])destStructure[1];
            Value.Message = DLMSDestinationParameters.OriginalMessage = (byte)(destStructure[2]);
            Value.IpAddress = string.Format("{0}.{1}.{2}.{3}", Destination[3], Destination[4], Destination[5], Destination[6]);
            Value.Port = (((UInt16)Destination[7] * 256) + (UInt16)Destination[8]).ToString();
        }

        public override void SetValue(IDeviceValues valuesForReading, IDeviceValues valuesForWriting)
        {

            DLMSDestinationParameters destinationParameters = new DLMSDestinationParameters();

            destinationParameters.TransportService = 1;
            destinationParameters.Message = 0;
            destinationParameters.IpAddress = valuesForWriting.IPAddress.Value;
            destinationParameters.Port = valuesForWriting.Port.Value;

            SetValue(destinationParameters);

        }
    }
}

