using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.HesProtocols;
using Terranova.EIP.Plugin.MDM.DAL.ORM.XLUT;

namespace Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.HesProtocols
{
    public static class HesProtocolV1MappingHelper
    {
        public static InternalHesProtocolV1 MapHesProtocolV1(XLUT xlut, ITrnContext context)
        {
            InternalHesProtocolV1 dto = new InternalHesProtocolV1();

            dto.ProtocolName = xlut.DL;
            dto.ServiceList = xlut.LKS;

            return dto;
        }
    }
}