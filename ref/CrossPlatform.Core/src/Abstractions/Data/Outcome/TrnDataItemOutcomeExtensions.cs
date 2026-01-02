using System;

namespace Terranova.CrossPlatform.Core.Abstractions.Data
{
    public static class TrnDataItemOutcomeExtensions
    {
        public static TrnDataItemOutcome<T> AsSuccess<T>(this T dataItem, string id)
        {
            return new TrnDataItemOutcome<T>(id, dataItem, TrnDataOutcomeStatus.Success);
        }

        public static TrnDataItemOutcome<T> AsError<T>(this Exception ex, string id)
        {
            return AsError<T>(ex, id, null);
        }

        public static TrnDataItemOutcome<T> AsError<T>(this Exception ex, string id, string detailsMessage, params TrnPropertyKvp[] properties)
        {
            return new TrnDataItemOutcome<T>()
            {
                Id = id,
                Error = new TrnErrorOutcome(ex, detailsMessage, properties),
                Status = TrnDataOutcomeStatus.Error
            };
        }
    }
}
