namespace TammMobile.Comm.Ctr.Types
{
    public enum ModemInitializationResultForCTRV2
    {
        ModemError = 0x00,
        ModemOff = 0x01,
        ModemOn = 0x02,
        Initializing = 0x03,
        GPRSInit = 0x04,
        SIMError = 0x05,
        PINRequired = 0x06,
        PUKRequired = 0x07,
        PINError = 0x08,
        PUKError = 0x09,
        NoResponse = 0x0A,
        NetworkRegistrationFailed = 0x0B,
        Undefined = 0x0C,
    }

    public enum ModemCallResultForCTRV2
    {
        Error = 0x00,
        GMSConnection = 0x01,
        GSMConnected = 0x02,
        GSMEOS = 0x03,
        GSMFailure = 0x04,
        StartingGPRSConnection = 0x05,
        GPRSConnectionActive = 0x06,
        GPRSEOS = 0x07,
        GPRSFailure = 0x08,
        SMSSent = 0x09,
        SMSFailure = 0x0A,
        NoDestination = 0x0B,
        GSMNoEOS = 0x0C,
        GPRSNoEOS = 0x0D,
        Undefined = 0x0E,
    }

    public class ModemStatusForCTRV2
    {
        public byte ModemStatusData { get; protected set; }
        public byte CallStatusData { get; protected set; }
        public byte SmsStatusData { get; protected set; }

        public ModemInitializationResultForCTRV2 ModemResult { get { return (ModemInitializationResultForCTRV2)ModemStatusData; } }
        public ModemCallResultForCTRV2 CallResult { get { return (ModemCallResultForCTRV2)CallStatusData; } }
        public ModemCallResultForCTRV2 SmsResult { get { return (ModemCallResultForCTRV2)SmsStatusData; } }

        public ModemStatusForCTRV2(byte modemStatusData, byte callStatusData, byte smsStatusData)
        {
            ModemStatusData = modemStatusData;
            CallStatusData = callStatusData;
            SmsStatusData = smsStatusData;
        }
    }
}