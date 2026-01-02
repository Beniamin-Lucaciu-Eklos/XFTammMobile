using SACObjects.Communications.Protocols;
using SACObjects.Communications.Strategies;
using SharedDataStore;
using System;
using System.Text;
using TammMobile.Comm.Ctr.Layers;
using TammMobile.Comm.Shared.Sac;
using TammMobile.Core.Activities;
using TammMobile.Core.Devices;

namespace TammMobile.Comm.Ctr.Attributes
{
    public abstract class AutoConnectDestinationListAttribute : CtrDeviceField<RemoteClient>
    {
        public AutoConnectDestinationListAttribute(CtrObj objID, ITMDevice device, MicroOperationParam supportedMicroOpeParam, TammDeviceFieldModelParam[] supportedModelParams)
            : base(objID, device, supportedMicroOpeParam, supportedModelParams)
        {
        }

        protected override void OnAcquireValue(TMSacStrategyResult value)
        {
            if (value.CurrentDeviceConfiguration.SacReferences != null
                && value.CurrentDeviceConfiguration.SacReferences.Entries != null
                && value.CurrentDeviceConfiguration.SacReferences.Entries.Count > 0
                && value.CurrentDeviceConfiguration.SacReferences.Entries[0] != null)
            {
                var sre = value.CurrentDeviceConfiguration.SacReferences.Entries[0];
                if (sre.Tipo == Tipo.Sms || sre.Tipo == Tipo.Gsm)
                    Value = new RemoteClient(sre.NumTel);
                else if (sre.Tipo == Tipo.Gprs)
                    Value = new RemoteClient(sre.IP, sre.Porta);
                else
                    Value = new RemoteClient();
            }
            else
                Value = new RemoteClient();

            SetValue(Value);
        }

        protected override string BuildDescriptiveValue(IDeviceValues values)
        {
            // TODO verify format
            StringBuilder sb = new StringBuilder();
            sb.Append(string.Format("Type={0}", this.Value.Type));
            if (this.Value.IPAddress != null)
                sb.Append(string.Format(", IP={0}", this.Value.IPAddress));
            if (this.Value.Port != null)
                sb.Append(string.Format(", Port={0}", this.Value.Port));
            if (this.Value.Telephone != null)
                sb.Append(string.Format(", Tel={0}", this.Value.IPAddress));
            return sb.ToString();
        }

        public override object GetTypedValue(ICtrLayer layer)
        {
            ICtrBaseStrategy strategy = layer.GetStrategy();
            string stringValue = "";
            switch (Value.Type)
            {
                case CommunicationType.GPRS:
                    stringValue += "3;";
                    stringValue += Value.IPAddress + ";";
                    stringValue += Value.Port + ";";
                    break;
                case CommunicationType.GSM:
                    stringValue += "4;";
                    stringValue += Value.Telephone + ";";
                    break;
                case CommunicationType.None:
                    stringValue += "5;";
                    break;
                case CommunicationType.AccessServer:
                    throw new NotImplementedException();
                default:
                    stringValue += "5;";
                    break;
            }
            byte[] ctrValue = strategy.DataManager.FormatValue(ObjId, stringValue);
            return ctrValue;
        }

        //protected byte[] RemoteClientToByteArray(RemoteClient value, ProtocolVersion protocolVersion, bool isEcor3)
        //{

        //    byte[] result = new byte[21];

        //    result[0] = 4;

        //    string[] ipAddress = value.IPAddress.Split('.');

        //    result[1] = (Convert.ToByte(ipAddress[0]));
        //    result[2] = (Convert.ToByte(ipAddress[1]));
        //    result[3] = (Convert.ToByte(ipAddress[2]));
        //    result[4] = (Convert.ToByte(ipAddress[3]));

        //    ushort port = ushort.Parse(value.Port);

        //    result[5] = (byte)((port >> 8) & 0xff);
        //    result[6] = (byte)((port) & 0xff);
        //    for (int i = 7; i < 21; i++)
        //        result[i] = 0;
        //    return result;


        //}

        public override RemoteClient Value { get; protected set; }
    }
}