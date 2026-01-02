using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Diagnostics;

namespace Terranova.EIP.Plugin.MDM.Abstractions.Diagnostics
{
    [ExcludeFromCodeCoverage]
    public class MdmTracesBuilder : TrnTracesBuilder<IMdmTraces, MdmTracesSettings, MdmTracesBuilder>
    {
        private readonly ITrnLogger _logger;

        public MdmTracesBuilder(MdmTracesSettings settings, ITrnLogger logger)
            : base(settings)
        {
            _logger = logger;
        }

        public override IMdmTraces Build()
        {
            MdmTracesInternalCommunications internalCommunications = BuildInternalCommunications();

            var sampleTraces = new MdmTraces(Settings, internalCommunications);

            return sampleTraces;
        }

        protected MdmTracesInternalCommunications BuildInternalCommunications()
        {
            var internalCommunications = new MdmTracesInternalCommunications(Settings.InternalCommunications, _logger);

            return internalCommunications;
        }
    }
}
