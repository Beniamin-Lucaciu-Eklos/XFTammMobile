using System.Collections.Generic;
using System.Linq;
using TammMobile.Core.Activities;
using TammMobile.Core.Devices;
using Terranova.CrossPlatform.Core.Abstractions;

namespace TammMobile.Comm.Dlms.Attributes.UniTS.Communication
{
    public class AutoConnectDestinationListForUniTSAttribute : DLMSAttribute<List<string>>
    {
        protected static readonly MicroOperationParam SupportedMicroOpeParam = MicroOperationParam.Unassigned;
        protected static readonly TammDeviceFieldModelParam[] SupportedModelParams = new TammDeviceFieldModelParam[] { TammDeviceFieldModelParam.SAC_IP };

        private const int MaxAllowedDestinationsCount = 1;

        public AutoConnectDestinationListForUniTSAttribute(ITMDevice device)
            : base(new byte[] { 0, 0, 2, 1, 0, 255 }, 29, 6, device, SupportedMicroOpeParam, SupportedModelParams)
        {
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(AutoConnectDestinationListForUniTSAttribute), SupportedMicroOpeParam, SupportedModelParams);
        }

        public bool UseOctets { get; set; }

        public override Tsm.Dlms.Type.DlmsData TypedValue { get { return GetTypedValue(); } }

        protected Tsm.Dlms.Type.DlmsData GetTypedValue()
        {
            Tsm.Dlms.Type.DlmsData[] typedDestinations = null;

            if (Value is not null && Value.Count > 0)
            {
                typedDestinations = new Tsm.Dlms.Type.DlmsData[MaxAllowedDestinationsCount];

                for (int i = 0; i < MaxAllowedDestinationsCount; i++)
                {
                    typedDestinations[i] = GetTypedDestination(Value[i]);
                }
            }

            Tsm.Dlms.Type.DlmsData typedArray = typedDestinations is not null ? new Tsm.Dlms.Type.DlmsArray(typedDestinations) : new Tsm.Dlms.Type.DlmsArray();
            return typedArray;
        }

        protected virtual Tsm.Dlms.Type.DlmsData GetTypedDestination(string destination)
        {
            if (UseOctets)
            {
                return destination.ToOctetString();
            }
            else
            {
                return destination.ToVisibleString();
            }
        }

        protected override void OnAcquireValue(object value)
        {
            List<string> destinations = new List<string>();

            Tsm.Dlms.Type.DlmsData[] dlmsData = ((object)value) as Tsm.Dlms.Type.DlmsData[];

            foreach (object item in dlmsData)
            {
                string destination = ((Tsm.Dlms.Type.DlmsVisibleString)item).Value is string ? ((string)((Tsm.Dlms.Type.DlmsVisibleString)item).Value) :
                                     ((Tsm.Dlms.Type.DlmsVisibleString)item).Value.ValueToString();

                if (!destination.IsNullOrWhiteSpace())
                    destinations.Add(destination.RemoveNullTerminator());
            }

            Value = destinations;
        }

        public void SetValue(string hostAddress, string port)
        {
            List<string> destinations = new List<string>();

            if (!port.IsNullOrWhiteSpace())
                destinations.Add(string.Format("{0}:{1}", hostAddress, port));
            else
                destinations.Add(hostAddress);

            base.SetValue(destinations);
        }

        public override void SetValue(IDeviceValues valuesForReading, IDeviceValues valuesForWriting)
        {
            SetValue(valuesForWriting.IPAddress.Value, valuesForWriting.Port.Value);
        }

        protected override void OnAcknowledgeReading(IDeviceValues valuesForReading)
        {
            if (Value is not null && Value.Count > 0)
            {
                string[] destinationParts = Value[0].Split(':');
                valuesForReading.IPAddress.SetValue(destinationParts.Length > 0 ? destinationParts[0] : null);
                valuesForReading.Port.SetValue(destinationParts.Length > 1 ? destinationParts[1] : null);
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

        protected override string BuildDescriptiveValue(IDeviceValues values)
        {
            return Value is not null ? Value.FirstOrDefault() : null;
        }

        public override List<string> Value { get; protected set; }

        public override bool IsValid { get { return ValueException is null && Value is not null && Value.Count > 0 && Value.Count <= MaxAllowedDestinationsCount; } }
    }
}
