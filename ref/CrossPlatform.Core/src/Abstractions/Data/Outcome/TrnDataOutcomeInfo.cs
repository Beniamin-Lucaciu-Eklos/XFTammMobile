namespace Terranova.CrossPlatform.Core.Abstractions.Data
{
    public class TrnDataOutcomeInfo
    {
        public int Count { get; set; }
        public int MaxItems { get; set; }
        public bool Completed { get; set; }
        public TrnDataOutcomeStatus Status { get; set; }

        public override string ToString()
        {
            return new TrnStringBuilder()
                .Add(nameof(Count), Count)
                .Add(nameof(MaxItems), MaxItems)
                .Add(nameof(Completed), Completed)
                .Add(nameof(Status), Status);
        }
    }
}