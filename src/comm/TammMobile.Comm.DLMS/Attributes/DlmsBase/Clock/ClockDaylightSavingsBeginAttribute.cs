using TammMobile.Core;
using TammMobile.Core.Activities;
using TammMobile.Core.Devices;

namespace TammMobile.Comm.Dlms.Attributes.DlmsBase.Clock
{
    public abstract class ClockDaylightSavingsBeginAttribute : ClockDaylightSavingsAttribute
    {
        public ClockDaylightSavingsBeginAttribute(byte[] obis, ushort classId, byte id, ITMDevice device, MicroOperationParam microOpeParam, params TammDeviceFieldModelParam[] modelParams)
            : base(obis, classId, id, device, microOpeParam, modelParams)
        {
        }

        public override void SetValue(IDeviceValues valuesForReading, IDeviceValues valuesForWriting)
        {
            byte[] byBegin;

            var tzi = valuesForWriting.TimeZone.Value.Value;

            if (tzi == KnownTimeZoneValue.WEuropeStandardTime || tzi == KnownTimeZoneValue.FLEStandardTime)
            {
                byBegin = new byte[] { 0xFF, 0xFF, 0x03, 0xFE, 0x07, 0x02, 0x00, 0x00, 0x00, 0x00, 0x78, 0x80 };
            }
            else if (tzi == KnownTimeZoneValue.GMTStandardTime)
            {
                byBegin = new byte[] { 0xFF, 0xFF, 0x03, 0xFE, 0x07, 0x01, 0x00, 0x00, 0x00, 0x00, 0x3C, 0x80 };
            }
            else if (tzi == KnownTimeZoneValue.HawaiianStandardTime
                    || tzi == KnownTimeZoneValue.AlaskanStandardTime
                    || tzi == KnownTimeZoneValue.PacificStandardTime
                    || tzi == KnownTimeZoneValue.MountainStandardTime
                    || tzi == KnownTimeZoneValue.CentralStandardTime
                    || tzi == KnownTimeZoneValue.EasternStandardTime
                    || tzi == KnownTimeZoneValue.AtlanticStandardTime)
            {
                byBegin = new byte[] { 0xFF, 0xFF, 0x03, 0x02, 0x07, 0x02, 0x00, 0x00, 0x00, 0xFE, 0x5C, 0x80 };
            }
            else
            {
                byBegin = new byte[] { 0xFF, 0xFF, 0xFF, 0xFF, 0xFF, 0xFF, 0xFF, 0xFF, 0xFF, 0xFF, 0xFF, 0xFF };
            }

            SetValue(byBegin);
        }

        protected override string BuildDescriptiveValue(IDeviceValues values)
        {
            return DLMSDescriptionsHelper.GetValueAsString(Value, false);
        }
    }
}