namespace Terranova.CrossPlatform.Core.Abstractions.Data
{
    /// <summary>
    /// TrnDataItemOutcome settings
    /// </summary>
    public class TrnDataItemOutcomeSettings
    {
        public TrnDataItemOutcomeSettings()
        {
            ResultKind = TrnDataItemOutcomeResultKind.All;
            DataItemIncluded = true;
        }

        /// <summary>
        /// Kind of returned data, see <see cref="TrnDataItemOutcomeResultKind"/>
        /// </summary>
        public TrnDataItemOutcomeResultKind ResultKind { get; set; }

        /// <summary>
        /// Include/exclude DataItem property
        /// </summary>
        public bool DataItemIncluded { get; set; }
    }
}
