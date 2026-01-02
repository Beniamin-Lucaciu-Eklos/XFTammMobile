using DBEnum;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Erp.Reti.WorkOrders.PerformanceNotification;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.ErpNotifications;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkOrders.PerformanceNotification;
using Terranova.EIP.Plugin.MDM.DAL.ORM.M_NTFE;
using Terranova.EIP.Plugin.MDM.DAL.ORM.M_PROC;

namespace Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.WorkOrders.PerformanceNotification
{
    public static class WorkOrdersPerfomanceNotificationV1MappingHelper
    {
        public static Performance MapWorkOrderPerformanceForReti(WorkOrderPerformanceV1 workOrderPerformance)
        {
            Performance item = new Performance()
            {
                IDMDM = workOrderPerformance.WorkOrderId,
                CodicePOD = workOrderPerformance.SupplyPointCode,
                MatricolaMisuratore = workOrderPerformance.DeviceSerialNumber,
                Causale = workOrderPerformance.ExternalActivityCode,
                Esito = MapMdmWorkOrderStatusForReti(workOrderPerformance.Outcome),
                DataInizioValiditaComando = workOrderPerformance.StartDate,
                DataEsecuzione = workOrderPerformance.ExecutionDate
            };

            return item;
        }

        public static InternalProcessedErpNotificationV1 MapForProcessedErpNotification(M_NTFE_PROCESSED_INFO mntfeProcessed, ITrnContext context)
        {
            return new InternalProcessedErpNotificationV1()
            {
                Id = new M_NTFEKEY() { IDN = mntfeProcessed.IDN, TYPN = mntfeProcessed.TYPN, KNTFE = mntfeProcessed.KNTFE }.GetId(context.Encryptor),
                Raw = mntfeProcessed.DATS
            };
        }

        public static WorkOrderPerformanceV1 MapMntfeProcessedInfo(M_NTFE_PROCESSED_INFO mntfeProcessed, ITrnContext context)
        {
            var workOrderPerformance = new WorkOrderPerformanceV1()
            {
                SupplyPointCode = mntfeProcessed.CODUTE,
                DeviceSerialNumber = mntfeProcessed.CODMSE
            };

            // VAL is a composed string! 
            // IDN;KPROC;ExternalActivityCode;Outcome;StartDate;ExecutionDate;

            List<string> valItems = mntfeProcessed.VAL.Split(new char[] { ';' }).ToList();

            if (valItems.Count != 7)
            {
                throw new TrnCriticalException($"Error while parsing M_NTFE_PROCESSED_INFO: {mntfeProcessed.TrySerializeAsJson(TrnJsonSettings.ForLog, context.Logger)}. Field VAL has {valItems.Count} items. Skipping it...");
            }

            workOrderPerformance.WorkOrderId = new M_PROCKEY() { IDN = valItems[0], KPROC = valItems[1] }.GetId(context.Encryptor);
            workOrderPerformance.ExternalActivityCode = valItems[2];
            workOrderPerformance.Outcome = DBEnum<MdmWorkOrderStatus>.ParseDBValue(valItems[3]);
            workOrderPerformance.StartDate = DateTime.ParseExact(valItems[4], "yyyyMMddHHmmss", CultureInfo.InvariantCulture);
            if (!string.IsNullOrWhiteSpace(valItems[5]))
            {
                workOrderPerformance.ExecutionDate = DateTime.ParseExact(valItems[5], "yyyyMMddHHmmss", CultureInfo.InvariantCulture);
            }

            return workOrderPerformance;
        }

        private static Esito MapMdmWorkOrderStatusForReti(MdmWorkOrderStatus status)
        {
            switch (status)
            {
                case MdmWorkOrderStatus.Completed:
                    return Esito.Positivo;
                case MdmWorkOrderStatus.Failed:
                    return Esito.Negativo;
                default:
                    throw new NotImplementedException($"MapMdmWorkOrderStatusForReti: wrong MdmWorkOrderStatus {status} not implemented on RETI!");
            }

        }
    }
}
