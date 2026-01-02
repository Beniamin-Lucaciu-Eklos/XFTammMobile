using System.Text;
using TammMobile.Comm.Dlms.Types;
using TammMobile.Core.Activities;
using TammMobile.Core.Devices;
using Terranova.CrossPlatform.Core.Abstractions;

namespace TammMobile.Comm.Dlms.Attributes.UniTS.Communication
{
    public abstract class AutoConnectDestinationListForPushSetupBaseUniTS12Attribute : DLMSAttribute<DLMSDestinationParameters>
    {
        protected static readonly MicroOperationParam SupportedMicroOpeParam = MicroOperationParam.Unassigned;

        public AutoConnectDestinationListForPushSetupBaseUniTS12Attribute(byte[] obis, ushort classId, byte id, ITMDevice device, MicroOperationParam microOpeParam, params TammDeviceFieldModelParam[] modelParams)
            : base(obis, classId, id, device, microOpeParam, modelParams)
        {
            Value = new DLMSDestinationParameters();
        }

        public override Tsm.Dlms.Type.DlmsData TypedValue
        {
            get
            {
                Tsm.Dlms.Type.DlmsData TransportService = new Tsm.Dlms.Type.DlmsEnum(Value.TransportService);
                Tsm.Dlms.Type.DlmsData Destination = new Tsm.Dlms.Type.DlmsOctetString(ComposeDestination(Value.IpAddress, Value.Port));
                Tsm.Dlms.Type.DlmsData Message = new Tsm.Dlms.Type.DlmsEnum(Value.Message);
                return new Tsm.Dlms.Type.DlmsStruct(TransportService, Destination, Message);
            }
        }

        private static byte[] ComposeDestination(string ipAddress, string port)
        {
            string address = ipAddress + ":" + port;// $"{ipAddress}:{port}";
            byte[] destination = Encoding.ASCII.GetBytes(address);
            return destination;
        }

        protected override void OnAcquireValue(object value)
        {
            object[] destStructure = (object[])value;
            Value.TransportService = DLMSDestinationParameters.OriginalTransportService = ((Tsm.Dlms.Type.DlmsEnum)destStructure[0]).Value;

            Value.Message = DLMSDestinationParameters.OriginalMessage = ((Tsm.Dlms.Type.DlmsEnum)destStructure[2]).Value;

            byte[] destination = ((Tsm.Dlms.Type.DlmsOctetString)destStructure[1]).Value;
            string[] addressItems = Encoding.ASCII.GetString(destination).Split(':');

            Value.IpAddress = addressItems[0].RemoveNullTerminator();
            Value.Port = addressItems[1].RemoveNullTerminator();
        }

        public override void SetValue(IDeviceValues valuesForReading, IDeviceValues valuesForWriting)
        {
            DLMSDestinationParameters destinationParameters = new DLMSDestinationParameters();

            destinationParameters.TransportService = DLMSDestinationParameters.OriginalTransportService;
            destinationParameters.Message = DLMSDestinationParameters.OriginalMessage;
            destinationParameters.IpAddress = valuesForWriting.IPAddress.Value;
            destinationParameters.Port = valuesForWriting.Port.Value;

            SetValue(destinationParameters);

        }

        protected override void OnAcknowledgeReading(IDeviceValues valuesForReading)
        {
            if (Value is not null)
            {
                valuesForReading.IPAddress.SetValue(Value.IpAddress, ValueException);
                valuesForReading.Port.SetValue(Value.Port, ValueException);
            }
            else
            {
                valuesForReading.IPAddress.SetValue(null, null);
                valuesForReading.Port.SetValue(null, null);
            }
        }

        protected override void OnAcknowledgeWriting(IDeviceValues valuesForReading, IDeviceValues valuesForWriting)
        {
            valuesForReading.IPAddress.SetValue(valuesForWriting.IPAddress.Value, valuesForWriting.IPAddress.ValueException);
            valuesForReading.Port.SetValue(valuesForWriting.Port.Value, valuesForWriting.Port.ValueException);
        }

        public override void InvalidateReading(TammDeviceValueException exInvalidate, IDeviceValues valuesForReading)
        {
            valuesForReading.IPAddress.Invalidate(exInvalidate);
            valuesForReading.Port.Invalidate(exInvalidate);
        }

        public override DLMSDestinationParameters Value { get; protected set; }

        public override bool IsValid { get { return ValueException is null && Value is not null; } }

    }
}

