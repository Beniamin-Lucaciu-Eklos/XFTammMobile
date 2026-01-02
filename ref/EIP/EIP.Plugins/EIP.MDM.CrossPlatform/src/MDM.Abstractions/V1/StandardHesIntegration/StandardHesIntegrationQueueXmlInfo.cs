using System.Diagnostics.CodeAnalysis;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.StandardHesIntegration
{
    [ExcludeFromCodeCoverage]
    public class StandardHesIntegrationQueueXmlInfo
    {
        public StandardHesIntegrationQueueKind Kind { get; set; }
        public string XsdFile { get; set; }
        public string Namespace { get; set; }

        public StandardHesIntegrationQueueXmlInfo(StandardHesIntegrationQueueKind kind, string xsdFile, string nameSpace)
        {
            Kind = kind;
            XsdFile = xsdFile;
            Namespace = nameSpace;
        }
    }
}
