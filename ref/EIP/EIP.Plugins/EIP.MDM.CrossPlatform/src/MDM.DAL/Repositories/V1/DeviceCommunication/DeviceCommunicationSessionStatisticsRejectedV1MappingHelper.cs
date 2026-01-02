using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Companies;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Customers;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.DeviceCommunication;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.SupplyPoints;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.WarehouseDevices;
using Terranova.EIP.Plugin.MDM.DAL.ORM;
using Terranova.EIP.Plugin.MDM.DAL.ORM.M_xCOMDx;
using Terranova.EIP.Plugin.MDM.DAL.ORM.SINFO;
using Terranova.EIP.Plugin.MDM.DAL.ORM.UTE;
using Terranova.EIP.Plugin.MDM.DAL.ORM.UTU;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.Companies;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.SupplyPoints;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.WarehouseDevices;

namespace Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.DeviceCommunication
{
    public static class DeviceCommunicationSessionStatisticsRejectedV1MappingHelper
    {
        public static DeviceCommunicationSessionStatisticsRejectedExtendedV1 MapDeviceCommunicationSessionStatisticsRejectedExtendedV1(M_ICOMDREx micomdrEx, ITrnContext context)
        {
            var dto = new DeviceCommunicationSessionStatisticsRejectedExtendedV1();

            if (!micomdrEx.IsValid())
                return dto;

            dto.Id = micomdrEx.GetId(context.Encryptor);
            dto.Source = micomdrEx.SRC;
            dto.Date = micomdrEx.DTC;
            dto.DurationSecs = (uint?)micomdrEx.DUR;
            dto.ReceivedPacketsCount = (uint?)micomdrEx.PRX;
            dto.SentPacketsCount = (uint?)micomdrEx.PTX;
            dto.ReceivedBytesCount = (uint?)micomdrEx.BRX;
            dto.SentBytesCount = (uint?)micomdrEx.BTX;
            dto.AcquisitionDate = micomdrEx.DTE;
            dto.Mode = micomdrEx.MOD.Wrap(context);
            dto.LastHesStrategyStep = micomdrEx.BMK.Wrap(context);
            dto.Result = micomdrEx.FST.Wrap(context);
            dto.FailReason = micomdrEx.GRA.Wrap(context);
            dto.Company = MapCompanyMainInfoV1(micomdrEx, context);
            dto.Device = MapWarehouseDeviceV1(micomdrEx, context);
            dto.SupplyPoint = MapSupplyPointMainInfoV1(micomdrEx, context);
            dto.Customer = MapCustomerMainInfoV1(micomdrEx, context);

            return dto;
        }

        private static CompanyMainInfoV1 MapCompanyMainInfoV1(M_ICOMDREx micomdrEx, ITrnContext context)
        {
            var dto = new CompanyMainInfoV1();

            var sinfoKey = new SINFOKEY() { IDN = micomdrEx.IDN };

            if (!sinfoKey.IsValid())
                return dto;

            dto = CompanyV1MappingHelper.MapCompanyMainInfoV1(micomdrEx, context);

            return dto;
        }

        private static WarehouseDeviceV1 MapWarehouseDeviceV1(M_ICOMDREx micomdrEx, ITrnContext context)
        {
            var dto = new WarehouseDeviceV1();

            var mseKey = new MSEKEY() { IDN = micomdrEx.IDN, KSE = micomdrEx.KSE };

            if (!mseKey.IsValid())
                return dto;

            MSEEx mseEx = new MSEEx()
            {
                IDN = micomdrEx.IDN,
                KSE = micomdrEx.KSE,
                CODMSE = micomdrEx.CODMSE,
                MAM = micomdrEx.MAM,
                MOM = micomdrEx.MOM,
                BRAND_MODEL = micomdrEx.BRAND_MODEL,
                KS = micomdrEx.KS,
                TTM = micomdrEx.TTM,
                CODMTE = micomdrEx.CODMTE,
                CLM = micomdrEx.CLM,
                NCM = micomdrEx.NCM,
                POI = micomdrEx.POI,
                POM = micomdrEx.POM,
                FMS = micomdrEx.FMS,
                FTYM = micomdrEx.FTYM,
                TYP = micomdrEx.TYP,
                IDTLT = micomdrEx.IDTLT,
                PROTOCOL = micomdrEx.PROTOCOL,
                VF = micomdrEx.VF,
                DNE1 = micomdrEx.DNE1,
            };

            return WarehouseDeviceV1MappingHelper.MapWarehouseDeviceV1(mseEx, context);
        }

        private static SupplyPointMainInfoV1 MapSupplyPointMainInfoV1(M_ICOMDREx micomdrEx, ITrnContext context)
        {
            var dto = new SupplyPointMainInfoV1();

            var uteKey = new UTEKEY() { IDN = micomdrEx.IDN, KUT = micomdrEx.KUT };

            if (!uteKey.IsValid())
                return dto;

            dto = SupplyPointV1MappingHelper.MapSupplyPointMainInfoV1(micomdrEx, context);

            return dto;
        }

        private static CustomerMainInfoV1 MapCustomerMainInfoV1(M_ICOMDREx micomdrEx, ITrnContext context)
        {
            var dto = new CustomerMainInfoV1();

            var keyUfi = new UFIKEY() { IDN = micomdrEx.IDN, KUF = micomdrEx.KUF };
            var keyUtu = new UTUKEY() { IDN = micomdrEx.IDN, KUU = micomdrEx.KUU };

            if (!keyUfi.IsValid() && !keyUtu.IsValid())
                return dto;

            dto.Id = keyUfi.IsValid() ? keyUfi.GetId(context.Encryptor) : keyUtu.GetId(context.Encryptor);
            dto.Code = micomdrEx.CODUU;
            dto.Description = micomdrEx.DESCR;

            return dto;
        }
    }
}