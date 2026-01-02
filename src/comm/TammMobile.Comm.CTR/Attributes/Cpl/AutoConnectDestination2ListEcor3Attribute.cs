using SACObjects.Communications.Protocols;
using System.Text;
using System;
using TammMobile.Comm.Ctr.Layers;
using TammMobile.Comm.Shared.Sac;
using TammMobile.Core.Activities;
using TammMobile.Core.Devices;
using SharedDataStore;
using SACObjects.Communications.Strategies;

namespace TammMobile.Comm.Ctr.Attributes.Cpl
{
    public class AutoConnectDestination2ListEcor3Attribute : CtrDeviceField<RemoteClient>
    {
        protected static readonly MicroOperationParam SupportedMicroOpeParam = MicroOperationParam.Unassigned;
        protected static readonly TammDeviceFieldModelParam[] SupportedModelParams = new TammDeviceFieldModelParam[] { TammDeviceFieldModelParam.SAC_2_CPL_CONCORDIA_ECOR3 };

        public AutoConnectDestination2ListEcor3Attribute(ITMDevice device)
            : base(CtrObj.RifTelSAC4, device, SupportedMicroOpeParam, SupportedModelParams)
        {
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(AutoConnectDestination2ListEcor3Attribute), SupportedMicroOpeParam, SupportedModelParams);
        }

        public override void SetValue(IDeviceValues valuesForReading, IDeviceValues valuesForWriting)
        {
            RemoteClient rif1 = valuesForWriting.Client1.Value;
            RemoteClient rif2 = valuesForWriting.Client2.Value;

            if (rif1 != null && rif1.Type == CommunicationType.GPRS)
            {
                SetValue(valuesForWriting.Client1.Value);
            }
            else if (rif2 != null && rif2.Type == CommunicationType.GPRS)
            {
                SetValue(valuesForWriting.Client2.Value);
            }
            else
                SetValue(new RemoteClient());
        }

        protected override void OnAcknowledgeReading(IDeviceValues valuesForReading)
        {
            valuesForReading.Client2.SetValue(Value, ValueException);
        }

        protected override void OnAcknowledgeWriting(IDeviceValues valuesForReading, IDeviceValues valuesForWriting)
        {
            valuesForReading.Client2.SetValue(valuesForWriting.Client2.Value, valuesForWriting.Client2.ValueException);
        }

        public override void InvalidateReading(TammDeviceValueException exInvalidate, IDeviceValues valuesForReading)
        {
            valuesForReading.Client2.Invalidate(exInvalidate);
        }

        protected override void OnAcquireValue(TMSacStrategyResult value)
        {
            if (value.CurrentDeviceConfiguration.SacReferences != null
                && value.CurrentDeviceConfiguration.SacReferences.Entries != null
                && value.CurrentDeviceConfiguration.SacReferences.Entries.Count > 0
                && value.CurrentDeviceConfiguration.SacReferences.Entries[0] != null)
            {
                var sre = value.CurrentDeviceConfiguration.SacReferences.Entries[0];
                if (sre.Tipo == Tipo.Gprs)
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

        public override RemoteClient Value { get; protected set; }
    }
}