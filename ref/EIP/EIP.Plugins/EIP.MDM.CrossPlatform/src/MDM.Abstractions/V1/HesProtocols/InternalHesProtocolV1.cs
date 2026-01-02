using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.HesProtocols
{
    [ExcludeFromCodeCoverage]
    public class InternalHesProtocolV1 : ITrnDto
    {
        public InternalHesProtocolV1() { }

        public string ProtocolName { get; set; }

        public string ServiceList { get; set; }

        public override string ToString()
        {
            return new TrnStringBuilder(nameof(ProtocolName), ProtocolName).Add(nameof(ServiceList), ServiceList);
        }
    }
}