using System;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Security;

namespace Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.Devices.Security
{
    public static class DeviceSecurityKeysV1HesHelper
    {
        public static SecurityKeyV1 MapSecurityKeyV1(string meterKey, MdmSecurityKeyKind kind)
        {
            return new SecurityKeyV1()
            {
                Kind = kind,
                Value = meterKey,
            };
        }

        public static void LogForCompletedRequest(string address, string rawRequest, string rawResponse, bool hasKeys, ITrnLogger logger, params string[] tag)
        {
            string messagePrefix = hasKeys ? $"Completed device keys request to HES address {address}" : $"No device keys retrieved from HES address {address}";

            if (hasKeys)
                logger.WriteDebug($"{messagePrefix}{Environment.NewLine}Request:{Environment.NewLine}{rawRequest}{Environment.NewLine}Response:{Environment.NewLine}{rawResponse}{Environment.NewLine}", tag);
            else
                logger.WriteError($"{messagePrefix}{Environment.NewLine}Request:{Environment.NewLine}{rawRequest}{Environment.NewLine}Response:{Environment.NewLine}{rawResponse}{Environment.NewLine}", tag);
        }

        public static void LogForFailureRequest(string address, string rawRequest, string rawResponse, Exception ex, ITrnLogger logger, params string[] tag)
        {
            string messagePrefix = $"Unable to retrieve device keys from HES address {address}";
            logger.WriteError(ex, $"{messagePrefix}{Environment.NewLine}Request:{Environment.NewLine}{rawRequest}{Environment.NewLine}Response:{Environment.NewLine}{rawResponse}{Environment.NewLine}", tag);
        }
    }
}
