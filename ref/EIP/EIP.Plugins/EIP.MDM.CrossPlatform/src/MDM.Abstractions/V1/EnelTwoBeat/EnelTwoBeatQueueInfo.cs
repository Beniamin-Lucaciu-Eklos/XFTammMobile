using System.Diagnostics.CodeAnalysis;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.EnelTwoBeat
{
    [ExcludeFromCodeCoverage]
    public class EnelTwoBeatQueueInfo
    {
        public EnelTwoBeatQueueKind Kind { get; set; }
        public string XsdFile { get; set; }
        public string Namespace { get; set; }

        public EnelTwoBeatQueueInfo(EnelTwoBeatQueueKind kind, string xsdFile, string nameSpace)
        {
            Kind = kind;
            XsdFile = xsdFile;
            Namespace = nameSpace;
        }
    }
}
