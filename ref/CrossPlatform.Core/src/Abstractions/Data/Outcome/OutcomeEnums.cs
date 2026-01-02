namespace Terranova.CrossPlatform.Core.Abstractions.Data
{
    public enum TrnDataOutcomeStatus
    {
        Error,
        Success,
        PartialSuccess,
    }

    public enum TrnDataItemOutcomeResultKind
    {
        All,
        Failed,
        Successful,
        Nothing,
    }
}