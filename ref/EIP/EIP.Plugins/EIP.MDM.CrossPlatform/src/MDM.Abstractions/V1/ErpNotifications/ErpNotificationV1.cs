using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.ErpNotifications
{
    [ExcludeFromCodeCoverage]
    public class ErpNotificationMainInfoV1 : ITrnDto
    {
        public string Id { get; set; }

        public string Kind { get; set; }

        public override string ToString()
        {
            return new TrnStringBuilder()
                .Add(nameof(Id), Id)
                .Add(nameof(Kind), Kind);
        }
    }
}
