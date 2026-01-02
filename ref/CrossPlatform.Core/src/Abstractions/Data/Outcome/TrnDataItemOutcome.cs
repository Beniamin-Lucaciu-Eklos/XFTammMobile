namespace Terranova.CrossPlatform.Core.Abstractions.Data
{
    public class TrnDataItemOutcome<T>
    {
        public TrnDataItemOutcome()
        {
        }

        public TrnDataItemOutcome(string id, T dataItem, TrnDataOutcomeStatus status)
        {
            Id = id;
            DataItem = dataItem;
            Status = status;
        }

        public string Id { get; set; }

        public TrnDataOutcomeStatus Status { get; set; }

        public T DataItem { get; set; }

        public TrnErrorOutcome Error { get; set; }
    }
}
