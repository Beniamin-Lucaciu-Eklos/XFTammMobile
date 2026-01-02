using System.Collections.Generic;
using Terranova.CrossPlatform.Core.Abstractions;

namespace Terranova.EIP.Plugin.MDM.Abstractions.ClientApplications
{
    public interface IMdmClientEnvironmentParams : ITrnAcquireService<IMdmClientEnvironmentParams>
    {
        MdmEnvironmentKind Environment { get; set; }
        List<MdmServiceKind> Services { get; }
    }

    public class MdmClientEnvironmentParams : IMdmClientEnvironmentParams
    {
        public MdmClientEnvironmentParams()
        {
            Services = new List<MdmServiceKind>();
        }

        public virtual IMdmClientEnvironmentParams Acquire(IMdmClientEnvironmentParams other)
        {
            if (other != null && other != this)
            {
                Environment = other.Environment;
                Services.Clear();
                Services.AddRange(other.Services);
            }

            return this;
        }

        /// <summary>
        ///Ambiente in uso nel client <see cref="MdmEnvironmentKind"/>
        /// </summary>
        public MdmEnvironmentKind Environment { get; set; }

        /// <summary>
        /// Servizi in uso nel client <see cref="MdmServiceKind"/> 
        /// </summary>
        public List<MdmServiceKind> Services { get; private set; }
    }
}