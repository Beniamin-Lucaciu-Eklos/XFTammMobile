using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkOrders;

namespace Terranova.EIP.Plugin.MDM.BL.Services.V1.WorkOrders
{
    public partial class WorkOrderV1Service
    {
        private void ValidateSpecializedContentForAtlanticaStrategy(MdmWorkOrderExecutionMode executionMode, WorkOrderInstallationElectricContentV1 workOrderContent)
        {
            ValidateSpecializedContentForStandardElectricSecondGenerationHesStrategy(executionMode, workOrderContent);

            if (executionMode == MdmWorkOrderExecutionMode.WorkForce)
            {
                if (workOrderContent.ExpectedMeterCode.IsNullOrWhiteSpace())
                    throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.ExpectedMeterCode);
            }
        }


        private void ValidateSpecializedContentForAtlanticaStrategy(MdmWorkOrderExecutionMode executionMode, IWorkOrderSubstitutionElectricContentV1 workOrderContent)
        {
            ValidateSpecializedContentForStandardElectricSecondGenerationHesStrategyCore(executionMode, workOrderContent);

            if (executionMode == MdmWorkOrderExecutionMode.WorkForce)
            {
                if (workOrderContent.ExpectedMeterCode.IsNullOrWhiteSpace())
                    throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.ExpectedMeterCode);
            }
        }
    }
}
