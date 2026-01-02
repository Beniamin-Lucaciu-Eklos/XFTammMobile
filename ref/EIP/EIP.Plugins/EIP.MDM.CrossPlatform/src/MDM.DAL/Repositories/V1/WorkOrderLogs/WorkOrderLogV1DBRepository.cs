using System;
using System.Collections.Generic;
using System.Linq;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkOrderLogs;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkOrders;
using Terranova.EIP.Plugin.MDM.DAL.ORM.M_PROC;
using Terranova.EIP.Plugin.MDM.DAL.ORM.M_PROCLOG;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.WorkOrders;
using Terranova.WebApi.Query.V1;

namespace Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.WorkOrderLogs
{
    public class WorkOrderLogV1DbRepository : MdmV1DbRepository<IMdmUnitOfWork>, IWorkOrderLogV1Repository
    {
        public InternalWorkOrderLogV1 Create(InternalWorkOrderLogV1 dto)
        {
            try
            {
                M_PROCLOG procLog = WorkOrderLogV1MappingHelper.MapInternalWorkOrderLog(dto, UnitOfWork.Context);
                procLog = M_PROCLOGDB.Create(procLog, UnitOfWork);

                var dtoCreated = WorkOrderLogV1MappingHelper.MapInternalWorkOrderLog(procLog, UnitOfWork.Context);

                return dtoCreated;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public List<InternalWorkOrderLogV1> Search(WorkOrderLogV1Constraints constraints, WorkOrderLogV1Filters filters, TrnSearchSettingsV1 settings)
        {
            try
            {
                M_PROCKEY keyMproc = TrnModelKey.FromId<M_PROCKEY>(constraints.WorkOrderId, UnitOfWork.Encryptor);

                List<InternalWorkOrderLogV1> items = new List<InternalWorkOrderLogV1>();

                TrnStringArrayFilter phs = new TrnStringArrayFilter();

                if (filters.MacroPhase.IsApplicable())
                {
                    List<MdmWorkOrderPhaseKind> phases = filters.MacroPhase.Value.Value.GetMicroPhases();
                    phs.Mode = filters.MacroPhase.Mode;
                    phs.Value = phases.Select(x => x.GetDbValue()).ToList();
                }

                List<M_PROCLOG> logs = M_PROCLOGDB.Search(keyMproc, null, phs, null, null, null, null, filters.SourceCode, filters.TargetCode, settings.MaxItems, UnitOfWork);

                foreach (M_PROCLOG log in logs)
                {
                    items.Add(WorkOrderLogV1MappingHelper.MapInternalWorkOrderLog(log, UnitOfWork.Context));
                }

                return items;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }
    }
}