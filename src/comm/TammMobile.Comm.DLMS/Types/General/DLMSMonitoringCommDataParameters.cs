using System;
using System.Globalization;
using Tsm.Dlms.Type;

namespace TammMobile.Comm.Dlms.Types.General
{
    /// <summary>
    /// Based on UNI/TSMonitoring Communication Data structure.
    /// </summary>
    public class DLMSMonitoringCommDataParameters
    {
        public uint NumberOfActivations { get; set; }
        public uint TotalTimeOfActivity { get; set; }
        public uint NumberOfNetworkRegistrations { get; set; }
        public uint TotalTimeSpentInNetworkRegistration { get; set; }
        public uint NumberOfSentByte { get; set; }
        public uint NumberOfReceivedByte { get; set; }
        public uint TotalTimeSpentInDeepSleep { get; set; }
        public uint TotalTimeSpentInPaging { get; set; }
        public uint NumberOfReceivedFirmwarePacket { get; set; }

        public DLMSMonitoringCommDataParameters()
        {
            NumberOfActivations = 0;
            TotalTimeOfActivity = 0;
            NumberOfNetworkRegistrations = 0;
            TotalTimeSpentInNetworkRegistration = 0;
            NumberOfSentByte = 0;
            NumberOfReceivedByte = 0;
            TotalTimeSpentInDeepSleep = 0;
            TotalTimeSpentInPaging = 0;
            NumberOfReceivedFirmwarePacket = 0;
        }

        public void SetMonitoringCommDataParameters(object val)
        {
            object[] monitoingCommDataStructure = (object[])val;

            NumberOfActivations = Convert.ToUInt32(((DlmsDoubleLongUnsigned)monitoingCommDataStructure[0]).Value, CultureInfo.InvariantCulture);
            TotalTimeOfActivity = Convert.ToUInt32(((DlmsDoubleLongUnsigned)monitoingCommDataStructure[1]).Value, CultureInfo.InvariantCulture);
            NumberOfNetworkRegistrations = Convert.ToUInt32(((DlmsDoubleLongUnsigned)monitoingCommDataStructure[2]).Value, CultureInfo.InvariantCulture);
            TotalTimeSpentInNetworkRegistration = Convert.ToUInt32(((DlmsDoubleLongUnsigned)monitoingCommDataStructure[3]).Value, CultureInfo.InvariantCulture);
            NumberOfSentByte = Convert.ToUInt32(((DlmsDoubleLongUnsigned)monitoingCommDataStructure[4]).Value, CultureInfo.InvariantCulture);
            NumberOfReceivedByte = Convert.ToUInt32(((DlmsDoubleLongUnsigned)monitoingCommDataStructure[5]).Value, CultureInfo.InvariantCulture);
            TotalTimeSpentInDeepSleep = Convert.ToUInt32(((DlmsDoubleLongUnsigned)monitoingCommDataStructure[6]).Value, CultureInfo.InvariantCulture);
            TotalTimeSpentInPaging = Convert.ToUInt32(((DlmsDoubleLongUnsigned)monitoingCommDataStructure[7]).Value, CultureInfo.InvariantCulture);
            NumberOfReceivedFirmwarePacket = Convert.ToUInt32(((DlmsDoubleLongUnsigned)monitoingCommDataStructure[8]).Value, CultureInfo.InvariantCulture);
        }
    }
}
