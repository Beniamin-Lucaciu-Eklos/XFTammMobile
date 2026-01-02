namespace Terranova.CrossPlatform.Core.Diagnostics
{
    public enum TrnMetricAggregationTemporality : byte
    {
        /// <summary>
        /// 
        /// </summary>
        Unspecified = 0,

        /// <summary>
        /// Cumulative.
        /// </summary>
        Cumulative = 0b1,

        /// <summary>
        /// Delta.
        /// </summary>
        Delta = 0b10,
    }
}
