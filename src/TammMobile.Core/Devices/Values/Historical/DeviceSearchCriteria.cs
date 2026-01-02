using Terranova.CrossPlatform.Core.Abstractions;

namespace TammMobile.Core.Devices
{
    public class DeviceSearchCriteria<TIndex> : ITrnAcquireService<DeviceSearchCriteria<TIndex>>, ITrnClearService<DeviceSearchCriteria<TIndex>>
        where TIndex : struct
    {
        public TIndex? From { get; set; }
        public TIndex? To { get; set; }

        public virtual DeviceSearchCriteria<TIndex> Acquire(DeviceSearchCriteria<TIndex> other)
        {
            if (other is not null && other != this)
            {
                From = other.From;
                To = other.To;
            }

            return this;
        }

        public DeviceSearchCriteria<TIndex> Clear()
        {
            From = default;
            To = default;

            return this;
        }

        public override string ToString()
        {
            return new TrnStringBuilder(nameof(From), From).Add(nameof(To), To);
        }
    }
}