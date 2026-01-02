using DBEnum;
using System;
using System.Diagnostics.CodeAnalysis;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.Erp.Reti.ReachabilityStates
{
    public enum CommissioningValueEnum
    {
        [DBValue("INS")]
        INS,

        [DBValue("RIM")]
        RIM,

        [DBValue("RAG")]
        RAG,

        [DBValue("IRR")]
        IRR

    }

    public enum SourceOfCommunicationEnum
    {
        [DBValue("PLC")]
        PLC,

        [DBValue("RF")]
        RF
    }

    [ExcludeFromCodeCoverage]
    public class Commissioning
    {
        public DateTime DetectionDate;

        public CommissioningValueEnum Status;
    }

    [ExcludeFromCodeCoverage]
    public class LineOfCommunication
    {
        public DateTime DetectionDate;

        public string Line;
    }

    [ExcludeFromCodeCoverage]
    public class AdditionalDataArgs
    {
        public string RequestID { get; set; }

        public string CodicePOD;

        public DateTime ValidityDate;

        public Commissioning Commissioning;

        public SourceOfCommunicationEnum? SourceOfCommunication;

        public LineOfCommunication LineOfCommunication;
    }
}
