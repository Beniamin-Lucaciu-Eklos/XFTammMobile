using System;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Devices;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.PrepaidSupplyPoints;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.SupplyPoints;
using Terranova.EIP.Plugin.MDM.DAL.ORM;
using Terranova.EIP.Plugin.MDM.DAL.ORM.UTE;
using Terranova.EIP.Plugin.MDM.DAL.ORM.UTPAR;

namespace Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.PrepaidSupplyPoints
{
    public static class PrepaidSupplyPointV1MappingHelper
    {
        public static PrepaidSupplyPointV1 MapPrepaidSupplyPointV1(UTPARPrepaidSupplyPoint item, ITrnContext context)
        {
            MSEKEY keyMse = new MSEKEY() { IDN = item.IDN, KSE = item.KSE };
            UTEKEY keyUte = new UTEKEY() { IDN = item.IDN, KUT = item.KUT };

            SupplyPointMainInfoV1 supplyPoint = new SupplyPointMainInfoV1()
            {
                Id = keyUte.GetId(context.Encryptor),
                Code = item.CODUTE
            };

            DeviceMainInfoV1 device = new DeviceMainInfoV1()
            {
                Id = keyMse.GetId(context.Encryptor),
                SerialNumber = item.CODMSE
            };

            return new PrepaidSupplyPointV1()
            {
                Id = item.GetId(context.Encryptor),
                SupplyPoint = supplyPoint,
                ServiceKind = item.KS.Wrap(context),
                Device = device,
                Reachability = item.Reachability.Wrap(context),
                TariffKind = item.VAS.ParseDbValue<MdmBillingSystemKind>(context)
            };
        }

        public static UTPARPrepaidSupplyPoint MapPrepaidSupplyPointV1(PrepaidSupplyPointV1 item, string ups, ITrnContext context)
        {
            UTPARKEY keySinfo = TrnModelKey.FromId<UTPARKEY>(item.Id, context.Encryptor);

            return new UTPARPrepaidSupplyPoint()
            {
                IDN = keySinfo.IDN,
                KUT = keySinfo.KUT,
                PAR = UTPARConstants.PrepaymentMode,
                DTIN = DateTime.MinValue,
                DTEN = DateTime.MaxValue,
                VAS = item.TariffKind.GetDbValue(),
                UPS = ups,
                UPD = DateTime.Now
            };
        }
    }
}