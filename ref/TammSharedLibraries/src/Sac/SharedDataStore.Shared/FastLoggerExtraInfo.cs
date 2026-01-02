using System.Text;

namespace SharedDataStore
{
    public class FastLoggerExtraInfo : ExtraInfo
    {
        public byte[] HrCommArea;
        public byte[] HrCommRiftelTable;
        public byte[] HrCommWakeUpWindows;
        public byte[] HrHistorical;
        public ushort NumbOfHrHistoricalConfigVariables;
        public HrHistVariableConfiguration[] HrHistVariableConfigurations;
    }

    public class HrHistVariableConfiguration
    {
        public ushort IndexInIoTable;
        public uint NumbOfSamples;
        public uint SamplingPeriod;
        public ushort FileNumber;
        public byte SampleType;
        public byte HistoryType;
        public uint HfSamplingPeriod;
        public uint Address;

        public override string ToString()
        {
            StringBuilder sb = new StringBuilder();
            sb.AppendLine($"IndexInIoTable: {IndexInIoTable}");
            sb.AppendLine($"NumbOfSamples: {NumbOfSamples}");
            sb.AppendLine($"SamplingPeriod: {SamplingPeriod}");
            sb.AppendLine($"FileNumber: {FileNumber}");
            sb.AppendLine($"SampleType: {SampleType}");
            sb.AppendLine($"HistoryType: {HistoryType}");
            sb.AppendLine($"HfSamplingPeriod: {HfSamplingPeriod}");
            sb.AppendLine($"Address: {Address}");

            return sb.ToString();
        }
    }
}
