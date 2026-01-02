using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions.Data;

namespace Terranova.CrossPlatform.Core.Abstractions
{
    [ExcludeFromCodeCoverage]
    public class TrnContextOptions : ITrnAcquireService<TrnContextOptions>
    {
        public TrnDataSupportOptions Data { get; set; }

        public TrnContextOptions Acquire(TrnContextOptions other)
        {
            if (other is not null && other != this)
            {
                if (Data is null)
                    Data = new TrnDataSupportOptions();

                Data.Acquire(other.Data);
            }

            return this;
        }
    }
}
