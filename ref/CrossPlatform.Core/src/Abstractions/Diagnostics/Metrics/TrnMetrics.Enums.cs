namespace Terranova.CrossPlatform.Core.Diagnostics
{
    public enum TrnMetricsProtocol
    {
        Unknown = 0,
        Grpc = 1,
        ProtocolBuffer = 2,
    }

    public enum TrnMetricsType
    {
        Unknown = 0,
        Counter = 1,
        Histogram = 2,
    }
}
