using System;
using System.Collections.Generic;
using System.Linq;
using TammMobile.Core.Devices.Values.Historical;
using Terranova.CrossPlatform.Core.Abstractions;

namespace TammMobile.Core.Devices.Values
{
    public interface IDeviceSearchResult<TIndex>
        where TIndex : struct
    {
        DeviceSearchCriteria<TIndex> SearchCriteria { get; }

        bool Exported { get; set; }
    }

    public interface IDeviceSearchResult<TDto, TIndex> : IDeviceSearchResult<TIndex>,
                                                            ITrnAcquireService<IDeviceSearchResult<TDto, TIndex>>,
                                                            ITrnClearService<IDeviceSearchResult<TDto, TIndex>>
        where TIndex : struct
    {
        List<TDto> Data { get; }
    }

    public abstract class DeviceSearchResult<TDto, TIndex> : IDeviceSearchResult<TDto, TIndex>
        where TDto : DeviceHistorical
        where TIndex : struct
    {
        protected DeviceSearchResult()
        {
            Clear();
        }

        public IDeviceSearchResult<TDto, TIndex> Acquire(IDeviceSearchResult<TDto, TIndex> other)
        {
            if (other is not null && other != this)
            {
                Clear();
                SearchCriteria.Acquire(other.SearchCriteria);
                other.Data.Each(x => Data.Add(x));
                Exported = other.Exported;
            }

            return this;
        }

        public IDeviceSearchResult<TDto, TIndex> Clear()
        {
            SearchDate = DateTime.Now;
            SearchCriteria = new DeviceSearchCriteria<TIndex>();
            Data = new List<TDto>();
            Exported = false;

            return this;
        }

        public void ApplyDescendingOrderByTimestamp()
        {
            if (Data.IsNullOrEmpty())
                return;

            var orderedItems = Data.OrderByDescending(x => x.Timestamp).ToList();
            Data = new List<TDto>(orderedItems.ToList());
        }

        public void FilterData(DateTime from, DateTime to)
        {
            ApplyDescendingOrderByTimestamp();

            var filteredItems = Data.Where(x => x.Timestamp >= from && x.Timestamp <= to).ToList();
            Data = filteredItems;
        }

        public DateTime SearchDate { get; private set; }

        public DeviceSearchCriteria<TIndex> SearchCriteria { get; private set; }

        public List<TDto> Data { get; private set; }

        public bool Exported { get; set; }
    }
}
