using TammMobile.Core.Devices.Values.Historical.Enrolling;
using Terranova.CrossPlatform.Core.Abstractions;

namespace TammMobile.Core.Devices
{
    public interface IDeviceHistoricalValues : ITrnAcquireService<IDeviceHistoricalValues>, ITrnClearService<IDeviceHistoricalValues>
    {
        DeviceMeasuresSearchResult QuarterHourlyTracesSearchResult { get; }

        DeviceMeasuresSearchResult DailyTotalizersSearchResult { get; }

        DeviceMeasuresSearchResult LastDailyTotalizersSearchResult { get; }

        DeviceMeasuresSearchResult BillingPeriodTotalizersSearchResult { get; }

        DeviceEventsSearchResult NonMetrologicalEventsSearchResult { get; }

        DeviceEventsSearchResult MetrologicalEventsSearchResult { get; }

        DeviceEventsSearchResult AlarmEventsSearchResult { get; }

        DeviceEventsSearchResult EarthquakeEventsSearchResult { get; }

        DeviceMeasuresSearchResult HourlyPressureTracesSearchResult { get; }

        DeviceMeasuresSearchResult HourlyTemperatureTracesSearchResult { get; }

        DeviceMeasuresSearchResult HourlyQbTracesSearchResult { get; }

        DeviceMeasuresSearchResult HourlyQmTracesSearchResult { get; }

        DeviceDetectionSearchResult NotEnrolledDetectedSearchResult { get; }

        DeviceDetectionSearchResult EnrolledDetectedSearchResult { get; }

        DeviceDetectionSearchResult WhiteListDetectedSearchResult { get; }

        DeviceDetectionSearchResult BlackListDetectedSearchResult { get; }
    }

    public class DeviceHistoricalValues : IDeviceHistoricalValues
    {
        public DeviceHistoricalValues()
        {
            QuarterHourlyTracesSearchResult = new DeviceMeasuresSearchResult();
            BillingPeriodTotalizersSearchResult = new DeviceMeasuresSearchResult();

            DailyTotalizersSearchResult = new DeviceMeasuresSearchResult();
            LastDailyTotalizersSearchResult = new DeviceMeasuresSearchResult();

            NonMetrologicalEventsSearchResult = new DeviceEventsSearchResult();
            MetrologicalEventsSearchResult = new DeviceEventsSearchResult();
            AlarmEventsSearchResult = new DeviceEventsSearchResult();
            EarthquakeEventsSearchResult = new DeviceEventsSearchResult();

            HourlyPressureTracesSearchResult = new DeviceMeasuresSearchResult();
            HourlyTemperatureTracesSearchResult = new DeviceMeasuresSearchResult();
            HourlyQbTracesSearchResult = new DeviceMeasuresSearchResult();
            HourlyQmTracesSearchResult = new DeviceMeasuresSearchResult();

            NotEnrolledDetectedSearchResult = new DeviceDetectionSearchResult();
            EnrolledDetectedSearchResult = new DeviceDetectionSearchResult();
            WhiteListDetectedSearchResult = new DeviceDetectionSearchResult();
            BlackListDetectedSearchResult = new DeviceDetectionSearchResult();
        }

        public IDeviceHistoricalValues Acquire(IDeviceHistoricalValues other)
        {
            if (other is not null && other != this)
            {
                QuarterHourlyTracesSearchResult.Acquire(other.QuarterHourlyTracesSearchResult);

                DailyTotalizersSearchResult.Acquire(other.DailyTotalizersSearchResult);

                LastDailyTotalizersSearchResult.Acquire(other.LastDailyTotalizersSearchResult);

                BillingPeriodTotalizersSearchResult.Acquire(other.BillingPeriodTotalizersSearchResult);

                NonMetrologicalEventsSearchResult.Acquire(other.NonMetrologicalEventsSearchResult);
                MetrologicalEventsSearchResult.Acquire(other.MetrologicalEventsSearchResult);
                AlarmEventsSearchResult.Acquire(other.AlarmEventsSearchResult);
                EarthquakeEventsSearchResult.Acquire(other.EarthquakeEventsSearchResult);

                HourlyPressureTracesSearchResult.Acquire(other.HourlyPressureTracesSearchResult);
                HourlyTemperatureTracesSearchResult.Acquire(other.HourlyTemperatureTracesSearchResult);
                HourlyQbTracesSearchResult.Acquire(other.HourlyQbTracesSearchResult);
                HourlyQmTracesSearchResult.Acquire(other.HourlyQmTracesSearchResult);

            }

            return this;
        }

        /// <inheritdoc/>
        public IDeviceHistoricalValues Clear()
        {
            QuarterHourlyTracesSearchResult.Clear();
            DailyTotalizersSearchResult.Clear();

            LastDailyTotalizersSearchResult.Clear();

            BillingPeriodTotalizersSearchResult.Clear();

            NonMetrologicalEventsSearchResult.Clear();
            MetrologicalEventsSearchResult.Clear();
            AlarmEventsSearchResult.Clear();
            EarthquakeEventsSearchResult.Clear();

            HourlyPressureTracesSearchResult.Clear();
            HourlyTemperatureTracesSearchResult.Clear();
            HourlyQbTracesSearchResult.Clear();
            HourlyQmTracesSearchResult.Clear();


            return this;
        }

        /// <inheritdoc/>
        public DeviceMeasuresSearchResult QuarterHourlyTracesSearchResult { get; }

        /// <inheritdoc/>
        public DeviceMeasuresSearchResult DailyTotalizersSearchResult { get; }

        /// <inheritdoc/>
        public DeviceMeasuresSearchResult LastDailyTotalizersSearchResult { get; }

        /// <inheritdoc/>
        public DeviceMeasuresSearchResult BillingPeriodTotalizersSearchResult { get; }

        /// <inheritdoc/>
        public DeviceEventsSearchResult NonMetrologicalEventsSearchResult { get; }

        /// <inheritdoc/>
        public DeviceEventsSearchResult MetrologicalEventsSearchResult { get; }

        /// <inheritdoc/>
        public DeviceEventsSearchResult AlarmEventsSearchResult { get; }

        /// <inheritdoc/>
        public DeviceEventsSearchResult EarthquakeEventsSearchResult { get; }

        /// <inheritdoc/>
        public DeviceMeasuresSearchResult HourlyPressureTracesSearchResult { get; }

        /// <inheritdoc/>
        public DeviceMeasuresSearchResult HourlyTemperatureTracesSearchResult { get; }

        /// <inheritdoc/>
        public DeviceMeasuresSearchResult HourlyQbTracesSearchResult { get; }

        /// <inheritdoc/>
        public DeviceMeasuresSearchResult HourlyQmTracesSearchResult { get; }

        public DeviceDetectionSearchResult NotEnrolledDetectedSearchResult { get; }

        /// <inheritdoc/>
        public DeviceDetectionSearchResult EnrolledDetectedSearchResult { get; }

        /// <inheritdoc/>
        public DeviceDetectionSearchResult WhiteListDetectedSearchResult { get; }

        /// <inheritdoc/>
        public DeviceDetectionSearchResult BlackListDetectedSearchResult { get; }
    }
}