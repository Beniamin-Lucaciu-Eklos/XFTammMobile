//using TammMobile.Core;
//using TammMobile.Core.Devices;

//namespace TammMobile.Comm.Dlms.Types.General
//{
//    public class DLMSJanzGPRSParameters
//    {
//        private const int FirewallIPIndex = 0;
//        private const int FirewallIPMaskIndex = 1;
//        private const int ResetPeriodIndex = 2;
//        private const int RemoteIPIndex = 3;
//        private const int RemotePortIndex = 4;
//        private const int KeepAliveIndex = 5;
//        private const int ConnectionStateIndex = 6;
//        private const int AuxField1Index = 7;
//        private const int AuxField2Index = 8;
//        private const int AuxField3Index = 9;
//        private const int SmsWhiteListIndex = 10;

//        private object _originalRawValue;

//        private DLMSJanzGPRSParameters(object rawValue)
//        {
//            _originalRawValue = rawValue;
//        }

//        public static DLMSJanzGPRSParameters FromRawValue(object rawValue)
//        {
//            DLMSJanzGPRSParameters value = new DLMSJanzGPRSParameters(rawValue);

//            object[] rawDataParts = (object[])value._originalRawValue;
//            uint remoteIP = (uint)rawDataParts[RemoteIPIndex];
//            ushort remotePort = (ushort)rawDataParts[RemotePortIndex];
//            ushort connectionState = (ushort)rawDataParts[ConnectionStateIndex];

//            value.IPAddress = remoteIP.ToIPAddress();
//            value.Port = remotePort;
//            value.ModemNetworkStatus = value.NetWorkStatusFromByte((byte)(connectionState & 0xFF));
//            value.CellInfo = new DLMSCellInfo();
//            value.CellInfo.SignalQuality = (byte)(connectionState >> 8);

//            return value;
//        }

//        public object ToRawValue()
//        {
//            object[] rawDataParts = (object[])_originalRawValue;

//            rawDataParts[RemoteIPIndex] = IPAddress.ToUintIPAddress();
//            rawDataParts[RemotePortIndex] = Port;

//            return _originalRawValue;
//        }

//        public Tsm.Dlms.Type.DlmsData ToDLMSStructure()
//        {
//            object rawValue = ToRawValue();
//            object[] rawDataParts = (object[])rawValue;

//            return new Tsm.Dlms.Type.DlmsStruct(
//                    new Tsm.Dlms.Type.DlmsDoubleLongUnsigned((uint)rawDataParts[FirewallIPIndex]),
//                    new Tsm.Dlms.Type.DlmsDoubleLongUnsigned((uint)rawDataParts[FirewallIPMaskIndex]),
//                    new Tsm.Dlms.Type.DlmsUnsigned((ushort)rawDataParts[ResetPeriodIndex]),
//                    new Tsm.Dlms.Type.DlmsDoubleLongUnsigned((uint)rawDataParts[RemoteIPIndex]),
//                    new Tsm.Dlms.Type.DlmsUnsigned((ushort)rawDataParts[RemotePortIndex]),
//                    new Tsm.Dlms.Type.DlmsUnsigned((ushort)rawDataParts[KeepAliveIndex]),
//                    new Tsm.Dlms.Type.DlmsUnsigned((ushort)rawDataParts[ConnectionStateIndex]),
//                    new Tsm.Dlms.Type.DlmsUnsigned((ushort)rawDataParts[AuxField1Index]),
//                    new Tsm.Dlms.Type.DlmsDoubleLongUnsigned((uint)rawDataParts[AuxField2Index]),
//                    new Tsm.Dlms.Type.DlmsDoubleLongUnsigned((uint)rawDataParts[AuxField3Index]),
//                    new Tsm.Dlms.Type.DlmsOctetString((byte[])rawDataParts[SmsWhiteListIndex]));
//        }

//        private ModemNetworkStatus NetWorkStatusFromByte(byte modemStatus)
//        {
//            switch (modemStatus)
//            {
//                case 1:
//                    return ModemNetworkStatus.InitialSetup;
//                case 2:
//                    return ModemNetworkStatus.WaitingForGSMNetwork;
//                case 3:
//                    return ModemNetworkStatus.WaitingForGPRSNetwork;
//                case 4:
//                    return ModemNetworkStatus.GPRSSetup;
//                case 5:
//                    return ModemNetworkStatus.AttachingToGPRSNetwork;
//                case 6:
//                    return ModemNetworkStatus.InitializingTCPServerListeningPort;
//                case 7:
//                    return ModemNetworkStatus.SetupCompleted;
//                case 8:
//                    return ModemNetworkStatus.WaitingForIncomingConnections;
//                default:
//                    return ModemNetworkStatus.NoModemDetected;
//            }
//        }

//        private byte NetWorkStatusToByte(ModemNetworkStatus modemNetworkStatus)
//        {
//            switch (modemNetworkStatus)
//            {
//                case ModemNetworkStatus.InitialSetup:
//                    return 1;
//                case ModemNetworkStatus.WaitingForGSMNetwork:
//                    return 2;
//                case ModemNetworkStatus.WaitingForGPRSNetwork:
//                    return 3;
//                case ModemNetworkStatus.GPRSSetup:
//                    return 4;
//                case ModemNetworkStatus.AttachingToGPRSNetwork:
//                    return 5;
//                case ModemNetworkStatus.InitializingTCPServerListeningPort:
//                    return 6;
//                case ModemNetworkStatus.SetupCompleted:
//                    return 7;
//                case ModemNetworkStatus.WaitingForIncomingConnections:
//                    return 8;
//                default:
//                    return 0;
//            }
//        }

//        public string IPAddress { get; set; }

//        public ushort Port { get; set; }

//        public ModemNetworkStatus ModemNetworkStatus { get; private set; }

//        public DLMSCellInfo CellInfo { get; private set; }

//        public ushort PushFrequency { get; set; }
//    }
//}