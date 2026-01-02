using System;
using System.Configuration;
using Terranova.CrossPlatform.Core.Abstractions;

namespace Terranova.EIP.Plugin.MDM.Helpers
{
    public static class ConfigurationHelper
    {
        public static string GetEipIstanceMode()
        {
            try
            {
                var eipInstanceMode = ConfigurationManager.AppSettings["MODE"].ToString();

                if (eipInstanceMode.IsNullOrWhiteSpace())
                    throw new Exception();

                return eipInstanceMode.TrimEnd();
            }
            catch (Exception ex)
            {
                TUFramework.Logging.LoggerManager.Error(ex);
                throw;
            }
        }
    }
}