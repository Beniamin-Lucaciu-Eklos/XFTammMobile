using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Alarms;
using Terranova.EIP.Plugin.MDM.DAL.ORM;
using Terranova.EIP.Plugin.MDM.DAL.ORM.M_xCOMDx;
using Terranova.EIP.Plugin.MDM.DAL.ORM.SINFO;

namespace Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.DeviceCommunication
{
    public static class DeviceCommunicationExpectedV1MappingHelper
    {
        public static ExpectedMissingCommunicationsDevice MapExpectedMissing(M_XLYCOMD_MissingCommInfo expectedCommunication, uint alarmThresholdDays, IMdmContext context)
        {
            ExpectedMissingCommunicationsDevice result = new ExpectedMissingCommunicationsDevice()
            {
                CompanyId = (new SINFOKEY() { IDN = expectedCommunication.IDN }).GetId(context.Encryptor),
                DeviceId = (new MSEKEY() { IDN = expectedCommunication.IDN, KSE = expectedCommunication.KSE }).GetId(context.Encryptor),
                ExpectedMissingCommunications = expectedCommunication.MISSINGCOMMS,
                CurrentAlarmCounter = expectedCommunication.ALMN,
                CommunicationsAfterCurrentAlarm = expectedCommunication.COMMAFTERALARM,
                AlarmThresholdDays = alarmThresholdDays
            };

            return result;
        }
    }
}
