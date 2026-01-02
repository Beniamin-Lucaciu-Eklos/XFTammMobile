using System.Collections.Generic;
using System.Linq;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.CoreTablesExtension;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkForceOperationalUnit;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkForceOperator;
using Terranova.EIP.Plugin.MDM.DAL.ORM.FORN;
using Terranova.EIP.Plugin.MDM.DAL.ORM.M_FORNEX;
using Terranova.EIP.Plugin.MDM.DAL.ORM.SINFO;
using Terranova.EIP.Plugin.MDM.DAL.ORM.W8UO;

namespace Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.WorkForceOperator
{
    public class OperatorV1MappingHelper
    {
        public static WorkForceOperatorV1 MapTo(FORN orm, List<WorkForceOperationalUnitV1> operationalUnits, ITrnContext context)
        {
            var item = new WorkForceOperatorV1()
            {
                 Description= orm.RAG,
                 Email = orm.EMC,
                 ExternalId = orm.IDN + orm.KFO,
                 Id = orm.GetId(context.Encryptor),
                 OperationalUnits = operationalUnits
            };

            return item;
        }
        public static InternalCoreTablesExtension<InternalOperatorForTammSynchronizationV1> MapForTammExtendedSynchronization(M_FORNEX_FORN orm, List<W8UOKEY> operationalUnits, ITrnContext context)
        {
            var item = new InternalCoreTablesExtension<InternalOperatorForTammSynchronizationV1>()
            {
                ActualFields = GetActualFields(orm, operationalUnits, context),
                Id = orm.GetId(context.Encryptor),
                CompanyId = (new SINFOKEY() { IDN = orm.IDN }).GetId(context.Encryptor),                
                LastUpdate = orm.UPD.ToString().TryUnPackDateTimeyyyyMMddHHmmss(),
                StoredFields = orm.VCHECK.DeserializeJson<InternalOperatorForTammSynchronizationV1>(context)
            };

            return item;
        }

        private static InternalOperatorForTammSynchronizationV1 GetActualFields(M_FORNEX_FORN orm, List<W8UOKEY> opUnits, ITrnContext context)
        {
            InternalOperatorForTammSynchronizationV1 actualFields = null;

            if (!orm.FORNIDN.IsNullOrEmpty())
            {
                actualFields = new InternalOperatorForTammSynchronizationV1()
                {
                    Description = orm.RAG,
                    Email = orm.EMC,
                    OperationalUnits = opUnits?.Select(item => new WorkForceOperationalUnitMainInfoV1() { Id = item.GetId(context.Encryptor), ExternalId = $"{item.IDN}{item.KUO}" }).ToList()
                };
            }

            return actualFields;
        }
    }
}
