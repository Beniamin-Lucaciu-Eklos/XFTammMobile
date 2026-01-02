using System;
using System.Collections.Generic;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.ErpNotifications;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.ErpNotifications.Content;
using Terranova.EIP.Plugin.MDM.DAL.ORM.M_NTFE;
using Terranova.EIP.Plugin.MDMM.Domain.V1;

namespace Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.SupplyPointMeterCommissioning
{
    public static class SupplyPointMeterCommissioningV1MappingHelper
    {
        public static List<UpdateDateOfService> MapCommissioningInfoForMdmm(IEnumerable<ErpNotificationSupplyPointMeterCommissioningContentV1> commissioningInfos)
        {
            List<UpdateDateOfService> items = new List<UpdateDateOfService>();

            foreach (ErpNotificationSupplyPointMeterCommissioningContentV1 commissioningInfo in commissioningInfos)
            {
                items.Add(new UpdateDateOfService()
                {
                    CodePDR = commissioningInfo.SupplyPointCode,
                    MeterSerialNumber = commissioningInfo.DeviceSerialNumber,
                    DateOfService = commissioningInfo.CommissioningDate.HasValue ? commissioningInfo.CommissioningDate.Value : DateTime.MinValue
                });
            }

            return items;
        }

        public static InternalProcessedErpNotificationV1 MapForProcessedErpNotification(M_NTFE_PROCESSED_INFO mntfeProcessed, ITrnContext context)
        {
            return new InternalProcessedErpNotificationV1()
            {
                Id = new M_NTFEKEY() { IDN = mntfeProcessed.IDN, TYPN = mntfeProcessed.TYPN, KNTFE = mntfeProcessed.KNTFE }.GetId(context.Encryptor),
                Raw = mntfeProcessed.DATS
            };
        }
    }
}
