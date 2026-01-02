using System.Collections.Generic;
using Terranova.EIP.Plugin.MDM.Abstractions.Repositories;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using Terranova.WebApi.Query.V1;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.Customers
{
    public interface ICustomerV1Repository : IMdmRepository<IMdmUnitOfWork>
    {
        CustomerV1 Load(string id);
        List<CustomerV1> Search(CustomerV1Filters filters, TrnSearchSettingsV1 settings);

        CustomerV1 Create(CustomerV1 dto);

        bool AllowedToUpdate(CustomerV1 dto);
        bool AllowedToDelete(string id);

        CustomerV1 Update(CustomerV1 dto);

        int Delete(string id);
        int DeleteForDataSet(List<string> idItems);
    }
}
