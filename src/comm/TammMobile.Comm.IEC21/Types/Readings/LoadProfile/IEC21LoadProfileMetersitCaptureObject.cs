using System.Linq;
using TammMobile.Comm.IEC21.Helpers;
using TammMobile.Comm.Shared.Historical;
using Terranova.CrossPlatform.Core.Abstractions;

namespace TammMobile.Comm.IEC21.Types.Readings.LoadProfile
{
    public class IEC21LoadProfileMetersitCaptureObject : DailyLoadProfileCaptureObjects
    {
        protected override bool OnAcquireRawValues()
        {
            var data = RawValues?.FirstOrDefault() as string;

            if (data.IsNullOrWhiteSpace())
            {
                return false;
            }

            if (IsDaily)
            {
                var timestamp = data.Substring(0, 8).ToInvertedHexString();

                LocalDateTime = IEC21MetersitHelper.ConvertHexStringToDateTime(timestamp);
            }
            else
            {
                LocalDateTime = IEC21MetersitHelper.ConvertHexStringToDateTime(data.Substring(0, 8));
            }

            string rawVb = data.Substring(8, 8);
            string rawVe = data.Substring(16, 8);

            VB = IEC21MetersitHelper.ConvertToVolumeFromLittleEndianHexString(rawVb) * 0.001d;
            VE = IEC21MetersitHelper.ConvertToVolumeFromLittleEndianHexString(rawVe) * 0.001d;

            return true;
        }
    }
}
