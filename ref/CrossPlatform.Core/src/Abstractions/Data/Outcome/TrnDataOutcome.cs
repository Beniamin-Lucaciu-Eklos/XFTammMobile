namespace Terranova.CrossPlatform.Core.Abstractions.Data
{
    public class TrnDataOutcome<T>
    {
        public TrnDataOutcome()
            : this(default(T), 0, 0, false, TrnDataOutcomeStatus.Error)
        {
        }

        public TrnDataOutcome(T data, int dataCount, int maxItems, bool completed, TrnDataOutcomeStatus status)
        {
            Data = data;
            Info = new TrnDataOutcomeInfo() { Count = dataCount, MaxItems = maxItems, Completed = completed, Status = status };
        }

        public TrnDataOutcomeInfo Info { get; set; }
        public T Data { get; set; }
    }
}