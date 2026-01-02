using System;
using System.Collections.Generic;

namespace TammMobile.Contracts.Devices.Readings.Events
{
    public class EventSearch
    {
        private List<MeterEvent> _results;
        public List<MeterEvent> Results
        {
            get { return _results ?? new List<MeterEvent>(); }
            set { _results = value; }
        }

        private DateTime? SearchDate;

        public EventSearch()
            :this(null)
        {
        }

        public EventSearch(DateTime? searchDate)
        {
            _results = new List<MeterEvent>();
            SearchDate = searchDate;
        }
    }
}
