using System.Threading.Tasks;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.SwMassiveOperations;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkForceOrders;

namespace Terranova.EIP.Plugin.MDM.VirtualServices.SwMassiveOperation
{
    public partial class SwMassiveOperationVirtualServiceUnitOfWork
    {
        public async Task FinalizeDataRequestsAsync(InternalSwMassiveOperationInfoV1 InternalSwMassiveOperation)
        {
            switch (InternalSwMassiveOperation.DataType)
            {
                case MdmOperationDataType.WorkForceDataReading:

                    var mdmContext = CreateMdmContext(InternalSwMassiveOperation.UserId);

                    using (IMassiveWorkForceDataReadingOrderV1UnitOfWork uow = DependencyResolverV1.GetMassiveWorkForceDataReadingOrderV1UnitOfWork(mdmContext))
                    {
                        uow.WorkForceDataReadingOrderV1Service.ChangeMassiveOperationState(InternalSwMassiveOperation);
                    }

                    break;

                default:
                    break;
            }

            await Task.CompletedTask.ConfigureAwait(false);
        }
    }
}