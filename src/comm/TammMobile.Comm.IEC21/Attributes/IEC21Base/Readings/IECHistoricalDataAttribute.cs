using System;
using TammMobile.Comm.Shared.Sac;
using TammMobile.Core.Devices;

namespace TammMobile.Comm.IEC21.Attributes.IEC21Base.Readings
{
    public abstract class IECHistoricalDataAttribute : IEC21StringAttribute
    {
        protected IECHistoricalDataAttribute(string register, string registerArgument, char commandTypeId, DeviceSearchCriteria<DateTime> searchCriteria, ITMDevice device, params TammDeviceFieldModelParam[] modelParams)
            : base(register, registerArgument, commandTypeId, DefaultRegistersCount, device, modelParams)
        {
            SearchCriteria = searchCriteria;
            StrategyResult = new TMSacStrategyResult();
        }

        protected DeviceSearchCriteria<DateTime> SearchCriteria { get; }

        protected TMSacStrategyResult StrategyResult { get; }

        public abstract DeviceMeasuresSearchResult GetSearchResult();
    }
}
