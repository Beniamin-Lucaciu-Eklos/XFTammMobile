using System;

namespace Terranova.CrossPlatform.Core.Abstractions.Data
{
    public class TrnBulkSettings<T> where T : class, new()
    {
        /// <summary>
        /// The number or records processed in each batch.
        /// The default value is zero which indicates that each operation is a single batch.
        /// </summary>
        public int BatchSize { get; set; }

        /// <summary>
        /// Batch timeout is the number of seconds for the operation to complete before it times out.
        /// </summary>
        public int BatchTimeout { get; set; } = 60;

        /// <summary>
        /// The target table
        /// </summary>
        public string Table { get; set; }

        public bool IsValid => !Table.IsNullOrWhiteSpace() && BatchSize >= 0;
    }

    public class TrnBulkSettingsBuilder<T> where T : class, new()
    {
        public TrnBulkSettingsBuilder()
        {
            Values = new TrnBulkSettings<T>();
        }

        public TrnBulkSettingsBuilder<T> TargetTable(string targetTable)
        {
            Values.Table = targetTable;
            return this;
        }

        public TrnBulkSettingsBuilder<T> BatchSize(int batchSize)
        {
            if (batchSize < 0)
                throw new ArgumentOutOfRangeException($"{nameof(batchSize)} must be >= 0.");

            Values.BatchSize = batchSize;
            return this;
        }

        public TrnBulkSettingsBuilder<T> BatchTimeout(int batchTimeout)
        {
            if (batchTimeout <= 0)
                throw new ArgumentOutOfRangeException($"{nameof(batchTimeout)} must be > 0 seconds.");

            Values.BatchTimeout = batchTimeout;
            return this;
        }

        public TrnBulkSettingsBuilder<T> BatchTimeout(TimeSpan batchTimeout)
        {
            var batchTimeoutSeconds = (int)batchTimeout.TotalSeconds;

            if (batchTimeoutSeconds <= 0)
                throw new ArgumentOutOfRangeException($"{nameof(batchTimeout)} must be greater than 0 seconds.");

            Values.BatchTimeout = batchTimeoutSeconds;
            return this;
        }

        public TrnBulkSettings<T> Values { get; private set; }
    }
}