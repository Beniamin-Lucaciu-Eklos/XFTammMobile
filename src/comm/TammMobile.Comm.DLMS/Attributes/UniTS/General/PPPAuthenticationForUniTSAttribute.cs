using TammMobile.Comm.Dlms.Types.General;
using TammMobile.Core.Activities;
using TammMobile.Core.Devices;
using Terranova.CrossPlatform.Core.Abstractions;
using ClientResources = TammMobile.Resources.ResourcesHelper;

namespace TammMobile.Comm.Dlms.Attributes.UniTS.General
{
    public class PPPAuthenticationForUniTSAttribute : DLMSAttribute<DLMSPAPLogin>
    {
        protected static readonly MicroOperationParam SupportedMicroOpeParam = MicroOperationParam.Unassigned;
        protected static readonly TammDeviceFieldModelParam[] SupportedModelParams = new TammDeviceFieldModelParam[] { TammDeviceFieldModelParam.APN_USN_PWD };

        public PPPAuthenticationForUniTSAttribute(ITMDevice device)
            : this(new byte[] { 0, 0, 25, 3, 0, 255 }, 44, 5, device, SupportedMicroOpeParam, SupportedModelParams)
        {
        }

        public PPPAuthenticationForUniTSAttribute(byte[] obis, ushort classId, byte id, ITMDevice device)
           : this(obis, classId, id, device, SupportedMicroOpeParam, SupportedModelParams)
        {
        }

        public PPPAuthenticationForUniTSAttribute(byte[] obis, ushort classId, byte id, ITMDevice device, MicroOperationParam microOpeParam, params TammDeviceFieldModelParam[] modelParams)
            : base(obis, classId, id, device, SupportedMicroOpeParam, SupportedModelParams)
        {
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(PPPAuthenticationForUniTSAttribute), SupportedMicroOpeParam, SupportedModelParams);
        }


        public override Tsm.Dlms.Type.DlmsData TypedValue
        {
            get
            {
                if (!Value.Username.IsNullOrEmpty())
                {
                    return new Tsm.Dlms.Type.DlmsStruct(new Tsm.Dlms.Type.DlmsData[] {
                                                        Value.Username.ToOctetString(),
                                                        Value.Password.ToOctetString()
                    });
                }
                else
                {
                    string nullString = null;
                    return new Tsm.Dlms.Type.DlmsStruct(new Tsm.Dlms.Type.DlmsData[] {
                                                         nullString.ToOctetString(),
                                                         nullString.ToOctetString()
                    });
                }
            }
        }

        protected override void OnAcquireValue(object value)
        {
            DLMSPAPLogin pap = new DLMSPAPLogin();

            if ((value as object[]) is not null)
            {
                object[] PAPStructure = (object[])value;
                Tsm.Dlms.Type.DlmsOctetString octets;

                octets = (Tsm.Dlms.Type.DlmsOctetString)PAPStructure[0];
                pap.Username = octets.Value.ToASCIIDecodedStringEmptyIfNull();

                octets = (Tsm.Dlms.Type.DlmsOctetString)PAPStructure[1];
                pap.Password = octets.Value.ToASCIIDecodedStringEmptyIfNull();
            }

            Value = pap;
        }

        public override void SetValue(IDeviceValues valuesForReading, IDeviceValues valuesForWriting)
        {
            DLMSPAPLogin login = new DLMSPAPLogin(valuesForWriting.Username.Value, valuesForWriting.Password.Value);
            SetValue(login);
        }

        protected override void OnAcknowledgeReading(IDeviceValues valuesForReading)
        {
            if (IsValid && Value is not null)
            {
                valuesForReading.Username.SetValue(Value.Username);
                valuesForReading.Password.SetValue(Value.Password);
            }
            else
            {
                valuesForReading.Username.SetValue(null, null);
                valuesForReading.Password.SetValue(null, null);
            }
        }

        protected override void OnAcknowledgeWriting(IDeviceValues valuesForReading, IDeviceValues valuesForWriting)
        {
            valuesForReading.Username.SetValue(valuesForWriting.Username.Value, valuesForWriting.Username.ValueException);
            valuesForReading.Password.SetValue(valuesForWriting.Password.Value, valuesForWriting.Password.ValueException);
        }

        public override void InvalidateReading(TammDeviceValueException exInvalidate, IDeviceValues valuesForReading)
        {
            valuesForReading.Username.Invalidate(exInvalidate);
            valuesForReading.Password.Invalidate(exInvalidate);
        }

        protected override string BuildDescriptiveValue(IDeviceValues values)
        {
            return string.Format("{0}:{1}, {2}:{3}", ClientResources.GetResourceString("Username"), values.Username.Value,
                                                        ClientResources.GetResourceString("Password"), values.Password.Value);
        }

        public override DLMSPAPLogin Value { get; protected set; }

        public override bool IsValid
        {
            get
            {
                return ValueException is null && Value is not null && !Value.Username.IsNullOrWhiteSpace() && !Value.Password.IsNullOrWhiteSpace();
            }
        }
    }
}