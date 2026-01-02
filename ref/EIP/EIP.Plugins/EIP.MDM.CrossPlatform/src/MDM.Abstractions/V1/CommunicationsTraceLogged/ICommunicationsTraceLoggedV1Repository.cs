using System.Collections.Generic;
using Terranova.EIP.Plugin.MDM.Abstractions.Repositories;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using Terranova.WebApi.Query.V1;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.CommunicationsTraceLogged
{
    public interface ICommunicationsTraceLoggedV1Repository : IMdmRepository<IMdmUnitOfWork>
    {
        InternalCommunicationsTraceBufferedV1 Create(InternalCommunicationsTraceBufferedV1 dto);
        List<InternalCommunicationsTraceBufferedV1> CreateForDataSet(List<InternalCommunicationsTraceBufferedV1> dtoItems);
        int Cleanup(uint thresholdDays, int maxItems);
        InternalCommunicationsTraceLoggedV1 Load(string id);
        List<InternalCommunicationsTraceLoggedV1> Search(CommunicationsTraceLoggedV1Filters filters);
        InternalCommunicationsTraceLoggedExtendedV1 LoadForExtended(string id);
        List<InternalCommunicationsTraceLoggedExtendedV1> SearchForExtended(CommunicationsTraceLoggedV1Constraints constraints, CommunicationsTraceLoggedV1Filters filters, TrnSearchSettingsV1 settings, bool rawValueIsPreview = false);
    }
}
