using System;
using System.Collections;
using Terranova.CrossPlatform.Core.Diagnostics;

namespace Terranova.CrossPlatform.Core.Abstractions.Data
{
    public static class TrnDataOutcomeExtensions
    {
        public static TrnDataOutcome<TrnErrorOutcome> AsOutcome(this Exception ex, ITrnLogger logger)
        {
            var info = new TrnDataOutcomeInfo() { Status = TrnDataOutcomeStatus.Error };
            var data = new TrnErrorOutcome(ex, logger?.GetExceptionDetailsMessage(ex));

            var outcome = new TrnDataOutcome<TrnErrorOutcome>() { Info = info, Data = data };
            return outcome;
        }

        public static TrnDataOutcome<T> AsOutcome<T>(this T data, int dataCount, int maxItems, bool completed)
        {
            return new TrnDataOutcome<T>(data, dataCount, maxItems, completed, TrnDataOutcomeStatus.Success);
        }

        public static TrnDataOutcome<T> AsCompleted<T>(this T data)
        {
            return new TrnDataOutcome<T>(data, CountItems(data), maxItems: 0, completed: true, status: TrnDataOutcomeStatus.Success);
        }

        public static TrnDataOutcome<T> AsUncompleted<T>(this T data)
        {
            return new TrnDataOutcome<T>(data, CountItems(data), maxItems: 0, completed: false, status: TrnDataOutcomeStatus.Success);
        }

        public static TrnDataOutcome<TrnErrorOutcome> AsError(this Exception ex, string detailsMessage, params TrnPropertyKvp[] properties)
        {
            return new TrnDataOutcome<TrnErrorOutcome>(new TrnErrorOutcome(ex, detailsMessage, properties),
                                                                dataCount: 0, maxItems: 0, completed: false,
                                                                status: TrnDataOutcomeStatus.Error);
        }

        private static int CountItems<TData>(TData data)
        {
            int count;

            if (data is string || data is TrnDto)
            {
                count = 1;
            }
            else
            {
                IEnumerable items = data as IEnumerable;
                count = items is not null ? items.Count() : ((data is not null) ? 1 : 0);
            }

            return count;
        }

        public static TrnDataOutcome<TrnDtoCollection> AdjustOutcomeWithCompletedResults(this TrnDtoCollection source, int maxItemsForComputingCompletedResults)
        {
            bool completed = true;
            int effectiveMaxItems = 0;
            int sourceCount = source.Count();

            if (maxItemsForComputingCompletedResults > 0)
            {
                int desiredMaxItems = maxItemsForComputingCompletedResults - 1;

                if (sourceCount > 0 && sourceCount >= maxItemsForComputingCompletedResults)
                {
                    int extraItems = sourceCount - desiredMaxItems;
                    source.RemoveLastItems(extraItems);
                    completed = false;
                }

                effectiveMaxItems = desiredMaxItems;
            }

            int effectiveSourceCount = source.Count();

            var outcome = source.AsOutcome(effectiveSourceCount, effectiveMaxItems, completed);
            return outcome;
        }
    }
}
