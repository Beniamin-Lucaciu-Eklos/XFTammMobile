using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.SupplyPointPlants;
using Terranova.EIP.Plugin.MDM.DAL.ORM.PIM;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.SupplyPoints;

namespace Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.SupplyPointPlants
{
    public static class SupplyPointPlantV1MappingHelper
    {
        public static SupplyPointPlantV1 MapSupplyPointPlantV1(PIMEx pimEx, ITrnContext context)
        {
            SupplyPointPlantV1 dto = new SupplyPointPlantV1();

            if (!pimEx.IsValid())
                return dto;

            dto.Id = pimEx.GetId(context.Encryptor);
            dto.Description = pimEx.DIA;
            dto.ActivationDate = pimEx.AMIN;
            dto.ClosureDate = pimEx.AMEN;

            dto.SupplyPoint = SupplyPointV1MappingHelper.MapSupplyPointMainInfoV1(pimEx, context);

            return dto;
        }
    }
}