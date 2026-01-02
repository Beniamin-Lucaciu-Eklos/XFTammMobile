using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkForceOrders
{
    /// <summary>
    /// An internal Work force order (main info)
    /// </summary>
    [ExcludeFromCodeCoverage]
    public class InternalWorkForceOrderMainV1 : ITrnAcquireService<InternalWorkForceOrderMainV1>
    {
        public string Id { get; set; }

        public string CleanId { get; set; }

        public string ExternalId { get; set; }

        public virtual InternalWorkForceOrderMainV1 Acquire(InternalWorkForceOrderMainV1 other)
        {
            if (other != null && other != this)
            {
                Id = other.Id;
                ExternalId = other.ExternalId;
                CleanId = other.CleanId;
            }

            return this;
        }

        public override string ToString()
        {
            return new TrnStringBuilder(nameof(Id), Id)
                                    .Add(nameof(ExternalId), ExternalId);
        }
    }
}
