using System.Collections.Generic;
using Terranova.CrossPlatform.Core.Abstractions;

namespace Terranova.EIP.Plugin.MDM.DAL.Repositories.V1
{
    public static class MdmRepositoryV1Helper
    {
        public static string BuildMissingPluginParametersMessage(string pluginUrl, string eipMode, string token)
        {
            string message = "Missing parameter: ";
            var parameters = new List<string>();

            if (pluginUrl.IsNullOrEmpty())
                parameters.Add("API Url");

            if (eipMode.IsNullOrEmpty())
                parameters.Add("EIP Mode");

            if (token.IsNullOrEmpty())
                parameters.Add("Token");

            message = $"{message}{parameters.SafeJoin(TrnSeparators.ValuesSeparator)}";

            return message;
        }
    }
}
