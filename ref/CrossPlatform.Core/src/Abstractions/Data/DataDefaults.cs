namespace Terranova.CrossPlatform.Core.Abstractions.Data
{
    /// <summary>
    /// Data Constants
    /// </summary>
    public static class DataDefaults
    {
        /// <summary>
        /// Max search items
        /// </summary>
        public const int MaxSearchItemsCount = 10000;

        /// <summary>
        /// Default search items value
        /// </summary>
        public const int DefaultSearchItemsCount = 1000;

        /// <summary>
        /// Default timeout for fast queries in seconds
        /// </summary>
        public const int DefaultFastQueryTimeout = 60;

        /// <summary>
        /// Default timeout for slow queries in seconds
        /// </summary>
        public const int DefaultSlowQueryTimeout = 600;
    }
}
