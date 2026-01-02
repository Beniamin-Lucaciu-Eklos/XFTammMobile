using System;
using System.Collections.Generic;

namespace Terranova.CrossPlatform.Core.Abstractions.Data
{
    public class TrnDataItemsOutcome<T>
    {
        public virtual void Append(TrnDataItemsOutcome<T> itemsResults)
        {
            _successfulItems.AddRange(itemsResults.SuccessfulItems);
            _failedItems.AddRange(itemsResults.FailedItems);
        }

        public virtual void AddSuccessful(T item)
        {
            _successfulItems.Add(new TrnDataItemOutcome<T> { DataItem = item });
        }

        public virtual void AddRangeSuccessful(IEnumerable<T> items)
        {
            items.Each(item => AddSuccessful(item));
        }

        public virtual void AddFailed(T item, Exception exception)
        {
            _failedItems.Add(new TrnDataItemOutcome<T> { DataItem = item, Error = new TrnErrorOutcome(exception) });
        }

        public virtual void AddRangeFailed(IEnumerable<T> items, Exception exception)
        {
            items.Each(item => AddFailed(item, exception));
        }

        public virtual void SetException(Exception exception)
        {
            Exception = exception;
        }

        public virtual bool IsEmpty => SuccessfulItems.Count == 0 && FailedItems.Count == 0;

        public virtual Exception Exception { get; protected set; }

        public TrnDataOutcomeStatus Status
        {
            get
            {
                if (Exception is not null)
                    return TrnDataOutcomeStatus.Error;

                if (SuccessfulItems.Count == 0 && FailedItems.Count > 0)
                    return TrnDataOutcomeStatus.Error;

                if (SuccessfulItems.Count > 0 && FailedItems.Count > 0)
                    return TrnDataOutcomeStatus.PartialSuccess;

                return TrnDataOutcomeStatus.Success;
            }
        }

        private readonly List<TrnDataItemOutcome<T>> _successfulItems = new List<TrnDataItemOutcome<T>>();
        public List<TrnDataItemOutcome<T>> SuccessfulItems => _successfulItems;

        private readonly List<TrnDataItemOutcome<T>> _failedItems = new List<TrnDataItemOutcome<T>>();
        public List<TrnDataItemOutcome<T>> FailedItems => _failedItems;
    }
}
