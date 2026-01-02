using System;
using Terranova.CrossPlatform.Core.Diagnostics;

namespace Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.EndDeviceConfiguration
{
    public static class EndDeviceConfigurationWriteMeterRegistersV1HesHelper
    {
        public static void LogForCompletedRequest(string address, string rawRequest, string rawResponse, bool hasWritten, ITrnLogger logger, params string[] tag)
        {
            string messagePrefix = hasWritten ? $"Completed write meter registers request to HES address {address}" : $"Meter registers could not be written to HES address {address}";

            if (hasWritten)
                logger.WriteDebug($"{messagePrefix}{Environment.NewLine}Request:{Environment.NewLine}{rawRequest}{Environment.NewLine}Response:{Environment.NewLine}{rawResponse}{Environment.NewLine}", tag);
            else
                logger.WriteError($"{messagePrefix}{Environment.NewLine}Request:{Environment.NewLine}{rawRequest}{Environment.NewLine}Response:{Environment.NewLine}{rawResponse}{Environment.NewLine}", tag);
        }

        public static void LogForFailureRequest(string address, string rawRequest, string rawResponse, Exception ex, ITrnLogger logger, params string[] tag)
        {
            string messagePrefix = $"Cannot complete a write meter registers to HES address {address}";
            logger.WriteError(ex, $"{messagePrefix}{Environment.NewLine}Request:{Environment.NewLine}{rawRequest}{Environment.NewLine}Response:{Environment.NewLine}{rawResponse}{Environment.NewLine}", tag);
        }
    }
}
