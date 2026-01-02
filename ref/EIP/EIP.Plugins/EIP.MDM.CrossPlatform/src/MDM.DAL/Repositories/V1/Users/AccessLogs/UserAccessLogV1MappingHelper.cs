using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.EIP.Invoke.WSAUTHFrontend;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Users.AccessLogs;

namespace Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.Users.AccessLogs
{
    public static class UserAccessLogV1MappingHelper
    {
        public static UserAccessLogV1 MapUserAccessLogs(vLog log)
        {
            var loginResult = MapTrnLoginResult(log.Operation);
            if (loginResult != null)
            {
                return new UserAccessLogV1()
                {
                    Id = log.UserCode,
                    IpAddress = log.IP,
                    LoginDate = log.Date,
                    LoginResult = (TrnLoginResult)loginResult,
                };
            }
            else
                return null;
        }

        public static EventType MapTrnLoginResult(TrnLoginResult loginResult)
        {
            switch (loginResult)
            {
                case TrnLoginResult.Success:
                    return EventType.AccessValid;
                case TrnLoginResult.Failed:
                    return EventType.AccessInvalid;
                case TrnLoginResult.PasswordExpired:
                    return EventType.PasswordExpired;
                default:
                    throw new TrnNotSupportedException($"TrnLoginResult {loginResult} not supported");
            }
        }

        public static TrnLoginResult? MapTrnLoginResult(EventType eventType)
        {
            switch (eventType)
            {
                case EventType.AccessValid:
                    return TrnLoginResult.Success;
                case EventType.AccessInvalid:
                    return TrnLoginResult.Failed;
                case EventType.PasswordExpired:
                    return TrnLoginResult.PasswordExpired;
                default:
                    return null;
            }
        }
    }
}
