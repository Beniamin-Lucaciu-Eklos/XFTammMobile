using System.Collections.Generic;
using Terranova.CrossPlatform.Core.Abstractions;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkOrders.Massive
{
    public class InternalStatisticsMassiveWorkOrderV1
    {
        public TrnEnum<OperationSign> OperationSign { get; set; }

        public int? Processes { get; set; }

        public int? Campaigns { get; set; }

        public int? Working { get; set; }

        public int? Failed { get; set; }

        public int? Completed { get; set; }
    }

    public static class InternalStatisticsMassiveWorkOrderExtensions
    {
        public static IEnumerable<AutomaticMassiveWorkOrderStatisticsV1> ToStatisticsMassiveWorkOderV1(this IEnumerable<InternalStatisticsMassiveWorkOrderV1> iwo)
        {
            List<AutomaticMassiveWorkOrderStatisticsV1> items = new List<AutomaticMassiveWorkOrderStatisticsV1>();

            if (iwo != null)
                iwo.Each(w =>
                {
                    items.Add(new AutomaticMassiveWorkOrderStatisticsV1
                    { 
                        OperationSign = w.OperationSign,
                        NumberOfCampaigns = w.Campaigns,
                        NumberOfProcesses = w.Processes,    
                        NumberOfProcessFailed = w.Failed,
                        NumberOfProcessCompleted = w.Completed,
                        NumberOfProcessInWorking = w.Working   
                    });
                });

            return items;
        }
    }
}