using System.Diagnostics.CodeAnalysis;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.Commands.FailureInfo
{
    [ExcludeFromCodeCoverage]
    public class CommandDeviceCommunicationSessionStatisticsHesFailureInfoV1 : ICommandFailureInfo
    {
        public string LastStep { get; set; }

        public string CompletedSteps { get; set; }

        public string Result { get; set; }

        public string FailReason { get; set; }

        public string Key => MdmCommandFailureInfoKey.DeviceCommunicationSessionStatistics;
    }
}
