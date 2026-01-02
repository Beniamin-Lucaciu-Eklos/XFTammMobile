namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.Commands
{
    public static class TammHesCommandResponseHelper
    {
        public static string MapHesErrorCodeToMdmCommandErrorCode(int errorCode)
        {
            switch (errorCode)
            {
                case 1: 
                    return MdmCommandErrorCode.UnknownDevice;

                case 2: 
                    return MdmCommandErrorCode.SecurityViolation;

                case 3: 
                    return MdmCommandErrorCode.InvalidCommand;

                case 4: 
                    return MdmCommandErrorCode.MissingData;

                case 9: 
                    return MdmCommandErrorCode.InvalidParameter; 
                case 10: 
                    return MdmCommandErrorCode.CommandAlreadyExistOnHes;
                case 11:
                    return MdmCommandErrorCode.TemporaryHesFailure; 

                case 8: 
                case 5: 
                case 6: 
                case 7: 
                default:
                    return MdmCommandErrorCode.GenericError;  
            }
        }

        public static bool IsAccepted(this TammHesCommandResponseV1 response)
        {
            return response != null && (response.ErrorCode == 0 || response.ErrorCode == 10);
        }

        public static bool IsUndelivered(this TammHesCommandResponseV1 response)
        {
            return response == null || response.ErrorCode == 11;
        }

        public static bool IsRejected(this TammHesCommandResponseV1 response)
        {
            return response != null && response.ErrorCode != 0 && response.ErrorCode != 10 && response.ErrorCode != 11;
        }
    }
}
