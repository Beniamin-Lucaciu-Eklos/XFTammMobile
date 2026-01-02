using System.Collections.Generic;
using TammMobile.Comm.Dlms.Maps;
using TammMobile.Core.Activities;
using TammMobile.Core.Devices;
using Terranova.CrossPlatform.Core.Abstractions;
using Tsm.Dlms;

namespace TammMobile.Comm.Dlms.Attributes.DlmsBase.General
{
    public abstract class LdnBaseAttribute : DLMSStringAttribute
    {
        public LdnBaseAttribute(byte[] obis, ushort classId, byte id, ITMDevice device, MicroOperationParam microOpeParam, params TammDeviceFieldModelParam[] modelParams)
            : base(obis, classId, id, device, microOpeParam, modelParams)
        {
        }

        protected override DlmsAttributeDescriptor OnAttributeCreation(byte[] obis, ushort classId, byte id)
        {
            if (Device.Model.SupportsShortName)
            {
                ushort dlmsShortName = DLMSShortNameMap.LdnShortName;
                return new DlmsAttributeDescriptor(classId, id, dlmsShortName, obis);
            }
            else
            {
                return base.OnAttributeCreation(obis, classId, id);
            }
        }

        protected override void OnAcquireValue(object value)
        {
            base.OnAcquireValue(value);

            string normalizedValue = Value;

            try
            {
                if (Value.Length == 11)
                    normalizedValue = normalizedValue.Insert(3, "R0000");

                SystemTitle = Units11291.SystemTitleFromLDN(normalizedValue);
            }
            catch
            {
                SystemTitle = null;
            }
        }

        public override void SetValue(string value)
        {
            SetValue(value, null);
        }

        public override void SetValue(string value, TammDeviceValueException valueException)
        {
            base.SetValue(value, valueException);

            try
            {
                if (!value.IsNullOrWhiteSpace())
                {
                    SystemTitle = Units11291.SystemTitleFromLDN(Value);
                }
                else
                {
                    SystemTitle = null;
                }
            }
            catch
            {
                SystemTitle = null;
            }
        }

        protected override void OnAcknowledgeReading(IDeviceValues valuesForReading)
        {
            valuesForReading.SerialNumber.SetValue(Value, ValueException);
        }

        public IEnumerable<byte> SystemTitle { get; private set; }
    }
}
