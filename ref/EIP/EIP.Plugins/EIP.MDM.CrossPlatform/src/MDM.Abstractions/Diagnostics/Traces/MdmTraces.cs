using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Diagnostics;

namespace Terranova.EIP.Plugin.MDM.Abstractions.Diagnostics
{
    public interface IMdmTraces : ITrnTraces
    {
        IMdmTracesInternalCommunications InternalCommunications { get; }

        new MdmTracesSettings Settings { get; }
    }

    [ExcludeFromCodeCoverage]
    public class MdmTraces : TrnTraces, IMdmTraces
    {
        public MdmTraces(MdmTracesSettings settings, IMdmTracesInternalCommunications internalCommunications)
            : base(settings)
        {
            InternalCommunications = TrnGuard.ThrowIfNull(internalCommunications, nameof(internalCommunications));
        }

        public IMdmTracesInternalCommunications InternalCommunications { get; }

        public new MdmTracesSettings Settings => (MdmTracesSettings)base.Settings;

        public override string ToString()
        {
            return Settings.ToString();
        }
    }
}
