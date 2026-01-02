using System;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Companies;

namespace Terranova.EIP.Plugin.MDM.BL.Services.V1.Companies
{
    internal static class CompanyV1DefaultValuesHelper
    {
        public static void SetDefaultValues(CompanyV1 dto, ITrnContext context)
        {
            dto.EndOfGasDay = dto.EndOfGasDay ?? new TimeSpan(6, 0, 0);
            dto.EndOfElectricDay = dto.EndOfElectricDay ?? new TimeSpan(0, 0, 0);
            dto.EndOfWaterDay = dto.EndOfWaterDay ?? new TimeSpan(0, 0, 0);
            dto.DaylightSavingTime = dto.DaylightSavingTime.IfNull(() => TrnDaylightSavingTime.Disabled).Wrap(context);
            dto.TimeZone = dto.TimeZone.IfNull(() => TrnTimeZone.UTC).Wrap(context);
            dto.Language = dto.Language.IfNull(() => TrnLanguage.EN).Wrap(context);
        }
    }
}
