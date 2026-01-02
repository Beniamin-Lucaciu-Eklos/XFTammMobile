using System.Collections.Generic;

namespace Terranova.EIP.Plugin.MDM.Abstractions
{
    public static class MdmEnumExtensions
    {
        /// <summary>
        /// Map Services among Environments
        /// </summary>
        /// <param name="environment"></param>
        /// <remarks>TODO: make it automatic when available DEnum's DBTag attribute</remarks>
        /// <returns></returns>
        public static List<MdmServiceKind> GetAvailableServices(this MdmEnvironmentKind environment)
        {
            List<MdmServiceKind> services = new List<MdmServiceKind>();

            switch (environment)
            {
                case MdmEnvironmentKind.SmartMetering:
                    services.AddRange(new MdmServiceKind[] { MdmServiceKind.Gas, MdmServiceKind.Electric, MdmServiceKind.Water });
                    break;
            }

            return services;
        }
    }
}