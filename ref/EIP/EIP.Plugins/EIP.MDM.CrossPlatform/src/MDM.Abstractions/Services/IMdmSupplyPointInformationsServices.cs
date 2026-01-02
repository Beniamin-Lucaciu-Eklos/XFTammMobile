using System.Collections.Generic;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Commands;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Interruptions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.SupplyPointData;

namespace Terranova.EIP.Plugin.MDM.Abstractions.Services
{
    public interface IMdmSupplyPointInformationsServices : ITrnDIDependent<IMdmUnitOfWork>
    {
        InternalSupplyPointDataV1 Create(InternalSupplyPointRawDataV1 dto);

        List<InternalElectricInterruptionV1> CreateForDataSet(List<InternalElectricInterruptionV1> items);

        SupplyPointTariffConfigurationV1 Load(MdmServiceKind service, string supplyPointCode, SupplyPointTariffConfigurationPeriod period, bool useDefaultConfigurationIfNeeded, bool? bidirectionalSupply);
    }
}
