using System;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.PrepaymentThresholds;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.SupplyPoints;
using Terranova.EIP.Plugin.MDM.DAL.ORM.UTE;
using Terranova.EIP.Plugin.MDM.DAL.ORM.UTPAR;
using TUFramework.TerranovaORM;

namespace Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.PrepaymentThresholds
{
    public static class PrepaymentThresholdV1MappingHelper
    {
        public static PrepaymentThresholdV1 MapPrepaymentThresholdV1(UTPAR item, ITrnContext context)
        {
            string[] items = item.VAS.Split(';');
            float? prepayThreshold = string.IsNullOrEmpty(items[0]) ? (float?)null : float.Parse(items[0]);
            float? prepayAlarmThreshold = string.IsNullOrEmpty(items[2]) ? (float?)null : float.Parse(items[2]);
            DateTime? prepayDate = ParseDateTime(items[1]);
            DateTime? prepayAlarmDate = ParseDateTime(items[3]);
            UTEKEY keyUte = new UTEKEY() { IDN = item.IDN, KUT = item.KUT };

            SupplyPointMainInfoV1 supplyPoint = new SupplyPointMainInfoV1()
            {
                Id = keyUte.GetId(context.Encryptor),
            };

            return new PrepaymentThresholdV1()
            {
                Id = item.GetId(context.Encryptor),
                SupplyPoint = supplyPoint,
                PrepaymentThreshold = prepayThreshold,
                PrepaymentAlarmThreshold = prepayAlarmThreshold,
                PrepaymentThresholdExpirationDate = prepayDate,
                PrepaymentAlarmThresholdExpirationDate = prepayAlarmDate
            };
        }

        private static DateTime? ParseDateTime(string toParse)
        {
            try
            {
                if (string.IsNullOrEmpty(toParse))
                    return null;

                return toParse.ParseDbValue(StringDateMode.yyyyMMdd);
            }
            catch (Exception ex)
            {
                throw new Exception($"PrepaymentThresholdV1MappingHelper.ParseDateTime + {ex.Message}");
            }
        }

        public static UTPAR MapPrepaymentThresholdV1(PrepaymentThresholdV1 item, string ups, ITrnContext context)
        {
            UTPARKEY keySinfo = TrnModelKey.FromId<UTPARKEY>(item.Id, context.Encryptor);

            string val = (item.PrepaymentThreshold.HasValue ? item.PrepaymentThreshold.Value.ToString() : string.Empty) + ";";
            val += (item.PrepaymentThresholdExpirationDate.HasValue ? item.PrepaymentThresholdExpirationDate.Value.GetDbValue(StringDateMode.yyyyMMdd) : string.Empty) + ";";
            val += (item.PrepaymentAlarmThreshold.HasValue ? item.PrepaymentAlarmThreshold.Value.ToString() : string.Empty) + ";";
            val += item.PrepaymentAlarmThresholdExpirationDate.HasValue ? item.PrepaymentAlarmThresholdExpirationDate.Value.GetDbValue(StringDateMode.yyyyMMdd) : string.Empty;

            return new UTPAR()
            {
                IDN = keySinfo.IDN,
                KUT = keySinfo.KUT,
                PAR = UTPARConstants.PrepaymentThresholds,
                DTIN = DateTime.MinValue,
                DTEN = DateTime.MaxValue,
                VAS = val,
                UPS = ups,
                UPD = DateTime.Now
            };
        }
    }
}