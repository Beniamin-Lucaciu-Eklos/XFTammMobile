using System.Collections.Generic;
using Terranova.CrossPlatform.Core.Abstractions;

namespace Terranova.EIP.Plugin.MDM.Abstractions.Services
{
    public class MarkedData<T>
    {
        public IEnumerable<T> Items { get; set; }
        public string Marker { get; set; }
        public long NumericMarker { get { return _numericMarker.HasValue ? _numericMarker.Value : 0; } set { _numericMarker = value; } }

        public bool IsNumericMarker => _numericMarker.HasValue;

        public int MarkedCount { get { return _markedCount.HasValue ? _markedCount.Value : (Items?.Count() ?? 0); } set { _markedCount = value; } }

        private long? _numericMarker;
        private int? _markedCount;
    }

    public class MarkedInfo
    {
        public int ItemsCount { get; set; }
        public string Marker { get; set; }
    }
}
