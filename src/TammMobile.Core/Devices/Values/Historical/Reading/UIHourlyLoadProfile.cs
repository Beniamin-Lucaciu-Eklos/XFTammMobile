using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using TammMobile.Resources;
using Terranova.CrossPlatform.Core.Abstractions;
using Xamarin.Forms.Internals;

namespace TammMobile.Core.Devices
{
    public class UIHourlyLoadProfile
    {
        public double Sample { get; set; }

        public DateTime LocalDateTime { get; set; }

        public DateTime LocalDate => LocalDateTime.Date;

        public bool Totalizer { get; set; }

        public int VolumeIntegerDigits { get; set; }

        public int VolumeFractionDigits { get; set; }

        public string SampleDescription { get; protected set; }

        public void SetSampleDescription(DeviceMeasure measures)
        {
            TrnStringBuilder sb = new TrnStringBuilder();
            string format = ResourcesHelper.GetResourceString("ValueWithUnitMeasureMask");
            if (Totalizer)
            {
                sb.AddLine();
                sb.AddLine();
            }
            measures.Data.ForEach(e =>
            {
                sb.AddIf(Totalizer, () => $"{ResourcesHelper.GetLocalizedDBDescription(e.Kind)}: ");
                if (e.Value is not null)
                {
                    sb.AddFormat(format, e.Value.Value.FormatAsUIVolume(VolumeIntegerDigits, VolumeFractionDigits), e.UnitMeasure);
                }
            });

            SampleDescription = sb;
        }

        public string LocalTimeDescription
        {
            get { return LocalDateTime.AsFormattedDateTimeString(CultureInfo.CurrentCulture.GetDateTimeWithoutSecondsFormat()); }
        }

        public DateTime GetDisplayDateTime()
        {
            return LocalDateTime;
        }
    }

    public class HourlyLoadProfileGroup
    {
        public DateTime Key { get; set; }

        public string SampleGroupDescription { get; protected set; }

        public HourlyLoadProfileGroup(DateTime key)
        {
            Key = key.Date;
        }

        public void SetSampleGroupDescription(IEnumerable<UIHourlyLoadProfile> group)
        {
            if (group is null)
                return;

            var sb = new StringBuilder();

            group.ForEach(e =>
            {
                sb.Append(e.SampleDescription);
                if (!e.Totalizer)
                    sb.Append(" | ");
            });

            SampleGroupDescription = sb.ToString();
        }
    }
}
