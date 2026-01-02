using TammMobile.Core.Devices.Models;

namespace TammMobile.Comm.Dlms.Types.General
{
    public enum DLMSAutoConnectMode
    {
        NoAutoDialling = 0,
        AllowedAnytime = 1,
        AllowedCallingWindow = 2,
        RegularAutoDiallingAllowedCallingWindow = 3,
        SmsSendingPlmn = 4,
        SmsSendingPstn = 5,
        EmailSending = 6,
        PermanentlyConnected = 101,
        PermanentlyConnectedAllowedCallingWindow = 102,
        PermanentlyConnectedAllowedCallingWindowOrConnectMethod = 103,
        ConnectMethod = 104,
    }

    public static class DLMSAutoConnectModeExtensions
    {
        public static bool IsCommunicationEnabled(this DLMSAutoConnectMode mode, DeviceModelKind modelKind)
        {
            bool enabled;

            switch (modelKind)
            {
                case DeviceModelKind.SamgasRseGsm:
                case DeviceModelKind.SamgasRseNBIoT:
                //case DeviceModelKind.DigicomGateway:
                //case DeviceModelKind.TiesseGateway:
                //case DeviceModelKind.MenowattGateway:
                case DeviceModelKind.TexnoparkRseGsm:
                case DeviceModelKind.FiorentiniHmeGsm:
                case DeviceModelKind.FiorentiniSsmIcon250Lte:
                    enabled = mode == DLMSAutoConnectMode.PermanentlyConnectedAllowedCallingWindowOrConnectMethod || mode == DLMSAutoConnectMode.ConnectMethod;
                    break;

                default:
                    enabled = mode == DLMSAutoConnectMode.PermanentlyConnectedAllowedCallingWindowOrConnectMethod;
                    break;
            }

            return enabled;
        }
    }
}
