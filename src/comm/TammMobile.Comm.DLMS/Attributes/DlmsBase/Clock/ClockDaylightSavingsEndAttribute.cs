using TammMobile.Core;
using TammMobile.Core.Activities;
using TammMobile.Core.Devices;

namespace TammMobile.Comm.Dlms.Attributes.DlmsBase.Clock
{
    public abstract class ClockDaylightSavingsEndAttribute : ClockDaylightSavingsAttribute
    {
        public ClockDaylightSavingsEndAttribute(byte[] obis, ushort classId, byte id, ITMDevice device, MicroOperationParam microOpeParam, params TammDeviceFieldModelParam[] modelParams)
            : base(obis, classId, id, device, microOpeParam, modelParams)
        {
        }

        public override void SetValue(IDeviceValues valuesForReading, IDeviceValues valuesForWriting)
        {
            byte[] byEnd;

            var tzi = valuesForWriting.TimeZone.Value.Value;

            if (tzi == KnownTimeZoneValue.WEuropeStandardTime || tzi == KnownTimeZoneValue.FLEStandardTime)
            {
                byEnd = new byte[] { 0xFF, 0xFF, 0x0A, 0xFE, 0x07, 0x03, 0x00, 0x00, 0x00, 0x00, 0x3C, 0x00 };
            }
            else if (tzi == KnownTimeZoneValue.GMTStandardTime)
            {
                byEnd = new byte[] { 0xFF, 0xFF, 0x0A, 0xFE, 0x07, 0x02, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00 };
            }
            else if (tzi == KnownTimeZoneValue.HawaiianStandardTime
                    || tzi == KnownTimeZoneValue.AlaskanStandardTime
                    || tzi == KnownTimeZoneValue.PacificStandardTime
                    || tzi == KnownTimeZoneValue.MountainStandardTime
                    || tzi == KnownTimeZoneValue.CentralStandardTime
                    || tzi == KnownTimeZoneValue.EasternStandardTime
                    || tzi == KnownTimeZoneValue.AtlanticStandardTime)
            {
                byEnd = new byte[] { 0xFF, 0xFF, 0x0B, 0x01, 0x07, 0x02, 0x00, 0x00, 0x00, 0xFE, 0x20, 0x80 };
            }
            else
            {
                byEnd = new byte[] { 0xFF, 0xFF, 0xFF, 0xFF, 0xFF, 0xFF, 0xFF, 0xFF, 0xFF, 0xFF, 0xFF, 0xFF };
            }

            SetValue(byEnd);
        }

        protected override string BuildDescriptiveValue(IDeviceValues values)
        {
            return DLMSDescriptionsHelper.GetValueAsString(Value, false);
        }
    }
}
