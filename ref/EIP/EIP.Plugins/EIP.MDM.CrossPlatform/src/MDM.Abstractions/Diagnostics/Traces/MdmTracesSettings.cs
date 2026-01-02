using System;
using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Diagnostics;

namespace Terranova.EIP.Plugin.MDM.Abstractions.Diagnostics
{
    [ExcludeFromCodeCoverage]
    public class MdmTracesSettings : TrnTracesSettings
    {
        public MdmTracesSettings()
        {
            InternalCommunications = new MdmTracesInternalCommunicationsSettings();
        }

        public MdmTracesInternalCommunicationsSettings InternalCommunications { get; }

        public DateTime StartValidityDate { get; set; }

        public bool IsValid => StartValidityDate != DateTime.MinValue && StartValidityDate != DateTime.MaxValue;
    }
}
