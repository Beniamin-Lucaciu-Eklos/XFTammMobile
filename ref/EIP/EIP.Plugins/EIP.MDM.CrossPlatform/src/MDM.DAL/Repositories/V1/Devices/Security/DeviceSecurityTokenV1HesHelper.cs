using System;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Diagnostics;

namespace Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.Devices.Security
{
    public static class DeviceSecurityTokenV1HesHelper
    {
        public static void LogForCompletedRequest(string address, string rawRequest, string rawResponse, ITrnLogger logger, params string[] tag)
        {
            string messagePrefix = $"Completed security token request to HES address {address}";

            logger.WriteDebug($"{messagePrefix}{Environment.NewLine}Request:{Environment.NewLine}{rawRequest}{Environment.NewLine}Response:{Environment.NewLine}{rawResponse}{Environment.NewLine}", tag);
        }

        public static void LogForFailureRequest(string address, string rawRequest, string rawResponse, Exception ex, ITrnLogger logger, params string[] tag)
        {
            string messagePrefix = $"Unable to retrieve security token from HES address {address}";
            logger.WriteError(ex, $"{messagePrefix}{Environment.NewLine}Request:{Environment.NewLine}{rawRequest}{Environment.NewLine}Response:{Environment.NewLine}{rawResponse}{Environment.NewLine}", tag);
        }
    }
}
