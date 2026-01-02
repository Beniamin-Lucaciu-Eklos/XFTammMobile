using System;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.CoreTablesExtension;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkForceOperationalUnit;
using Terranova.EIP.Plugin.MDM.DAL.ORM.M_W8UOEX;
using Terranova.EIP.Plugin.MDM.DAL.ORM.SINFO;
using Terranova.EIP.Plugin.MDM.DAL.ORM.W8UO;

namespace Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.WorkForceOperationalUnit
{
    public static class OperationalUnitV1MappingHelper
    {
        public static WorkForceOperationalUnitV1 MapTo(W8UO orm, ITrnContext context)
        {
            var item = new WorkForceOperationalUnitV1()
            {
                Description = orm.RAG,
                ExternalId = orm.IDN + orm.KUO,
                Id = orm.GetId(context.Encryptor),
                Kind = orm.KFO == null ? WorkForceOperationalUnitKind.Internal : WorkForceOperationalUnitKind.External
            };

            return item;
        }
        public static InternalCoreTablesExtension<InternalOperationalUnitForTammSynchronizationV1> MapForTammExtendedSynchronization(M_W8UOEX_W8UO orm, ITrnContext context)
        {
            var item = new InternalCoreTablesExtension<InternalOperationalUnitForTammSynchronizationV1>()
            {
                ActualFields = GetActualFields(orm),
                Id = orm.GetId(context.Encryptor),
                CompanyId = (new SINFOKEY() { IDN = orm.IDN }).GetId(context.Encryptor),
                LastUpdate = orm.UPD.ToString().TryUnPackDateTimeyyyyMMddHHmmss(),
                StoredFields = orm.VCHECK.DeserializeJson<InternalOperationalUnitForTammSynchronizationV1>(context)
            };

            return item;
        }

        private static InternalOperationalUnitForTammSynchronizationV1 GetActualFields(M_W8UOEX_W8UO orm)
        {
            InternalOperationalUnitForTammSynchronizationV1 actualFields = null;

            if (!orm.W8IDN.IsNullOrEmpty()) {
                actualFields = new InternalOperationalUnitForTammSynchronizationV1()
                {
                    Description = orm.RAG,
                    Kind = orm.KFO.IsNullOrWhiteSpace() ? WorkForceOperationalUnitKind.Internal : WorkForceOperationalUnitKind.External
                };
            }

            return actualFields;
        }
    }
}
