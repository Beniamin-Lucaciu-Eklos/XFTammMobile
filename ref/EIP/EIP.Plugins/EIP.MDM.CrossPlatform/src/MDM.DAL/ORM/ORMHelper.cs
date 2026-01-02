using System;
using System.Collections.Generic;
using System.Linq;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions;
using TUFramework.TerranovaORM.StringDateTimeModes;

namespace Terranova.EIP.Plugin.MDM.DAL.ORM
{
    public static class ORMHelper
    {
        public static TrnEnumCollection<MdmServiceKind> DbValuesToServices(string dbValues, ITrnContext context)
        {
            if (dbValues.IsNullOrWhiteSpace())
                return null;

            var outcome = new TrnEnumCollection<MdmServiceKind>(dbValues
                                                                .Split(new char[] { '$' })
                                                                .Select(ks => ks.ParseDbValue<MdmServiceKind>(context)));
            return outcome;
        }


        public static string ServicesToDbValues(TrnEnumCollection<MdmServiceKind> services, ITrnContext context)
        {
            if (services == null || services.Count == 0)
                return string.Empty;

            string outcome = string.Join("$", services.Select(x => x.GetDbValue()));
            return outcome;
        }

        public static List<string> ExtractDistinctModuleCodesFromLMOField(this string lmo)
        {
            var codes = new List<string>();

            if (!lmo.IsNullOrWhiteSpace())
            {
                codes = lmo.SafeSplit("|")?.ToList();
            }

            return codes?.Distinct().ToList() ?? new List<string>();
        }

        public static string NormalizeValue(string value, int maxLength)
        {
            if (!value.IsNullOrWhiteSpace() && value.Length > maxLength)
            {
                int valueLength = maxLength - 3;
                string fillText = "...";
                if (valueLength <= 0)
                {
                    valueLength = maxLength;
                    fillText = null;
                }

                value = value.Substring(0, valueLength) + fillText;
            }

            return value;
        }

        public static string BuildMaxItemsQuery(int maxItems)
        {
            string queryMaxItems = maxItems > 0 ? $"top ({maxItems})" : string.Empty;
            return queryMaxItems;
        }

        public static DateTime NormalizeUPD(this DateTime? upd)
        {
            return upd.HasValue ? upd.Value : DateTime.Now;
        }

        public static string NormalizeUPS(this string ups)
        {
            if (ups.IsNullOrWhiteSpace())
                ups = MdmConstants.MdmOperatorDescription;

            ups = NormalizeValue(ups, 16);

            return ups;
        }

        public static List<string> GetMeterCategoryForElectricService(TrnEnumArrayFilter<MdmMeterCategoryForElectricServiceKind> meterCategory)
        {
            List<string> partialConditionMetercategory = new List<string>();
            List<bool> kmte = new List<bool>();
            bool isGme = false;

            for (int i = 0; i < meterCategory.Value.Count(); i++)
            {
                switch (meterCategory.Value[i])
                {
                    case MdmMeterCategoryForElectricServiceKind.Enel2G:
                        kmte.Add(true);
                        break;
                    case MdmMeterCategoryForElectricServiceKind.Enel1G:
                        kmte.Add(false);
                        break;
                    case MdmMeterCategoryForElectricServiceKind.GME:
                        isGme = true;
                        break;
                }
            }

            if (kmte.Count > 0)
            {
                if (kmte.Count == 1)
                {
                    partialConditionMetercategory.Add($" ( KMTE.X2G {(kmte[0] ? " = 'X'" : " is null and KMTE.KTE is not null ")} )");
                }
                else
                {
                    partialConditionMetercategory.Add($" KMTE.KTE is not null ");
                }
            }

            if (isGme)
            {
                partialConditionMetercategory.Add(" MTM.TTM = 'C' ");
            }

            return partialConditionMetercategory;
        }
    }
}
