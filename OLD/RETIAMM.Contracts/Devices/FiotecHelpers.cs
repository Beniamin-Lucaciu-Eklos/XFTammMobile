using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace TammMobile.Contracts.Devices
{
    public static class FiotecHelpers
    {
        public static GsmStatus GetGsmStatus(int result)
        {
            GsmStatus status=GsmStatus.Undefined;

            switch (result)
            {
                case 0:
                case 4:
                    status = GsmStatus.CallSuccessful;
                    break;
                case 1:
                    status = GsmStatus.ErrorOfAccessCommunicationModule;
                    break;
                case 2:
                    status = GsmStatus.ErrorCommunicationModuleConfiguration;
                    break;
                case 3:
                    status = GsmStatus.InsufficientField;
                    break;
                case 5:
                    status = GsmStatus.NoNetworkConnection;
                    break;
                case 6:
                    status = GsmStatus.NoConnectionWithClient;
                    break;
                case 7:
                    status = GsmStatus.CallUnsuccessful;
                    break;
                case 128:
                    status = GsmStatus.ConfigurationError;
                    break;
                case 129:
                    status = GsmStatus.SIMNotPresent;
                    break;
                case 130:
                    status = GsmStatus.WrongSIMPIN;
                    break;
                case 131:
                    status = GsmStatus.WrongCCID;
                    break;
                case 132:
                case 133:
                    status = GsmStatus.CallInProgress;
                    break;
                default:
                    status = GsmStatus.CallUnsuccessful;
                    break;
            }

            return status;
        }

    }
}
