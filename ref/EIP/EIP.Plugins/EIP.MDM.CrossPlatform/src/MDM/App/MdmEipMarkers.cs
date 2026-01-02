using System;
using System.Collections.Generic;
using Terranova.EIP.Multiprocess.Configuration;
using Terranova.EIP.Plugin.MDM.Controllers;

namespace Terranova.EIP.Plugin.MDM.App
{
    public class MdmEipMarkers : DependencyMakers
    {
        public override IEnumerable<Type> Swagger()
        {
            return new List<Type>
            {
                typeof(MdmAuthorizedController<>),
            };
        }

        public override IEnumerable<Type> DependencyInjection()
        {
            return new List<Type>
            {
                typeof(MdmAuthorizedController<>),
            };
        }
    }
}