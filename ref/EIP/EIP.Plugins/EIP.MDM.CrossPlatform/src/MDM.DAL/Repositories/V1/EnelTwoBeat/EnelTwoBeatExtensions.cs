using System;
using System.Collections.Generic;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.EnelTwoBeat.Processes;

namespace Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.EnelTwoBeat
{
    public static class EnelTwoBeatExtensions
    {
        public const double WrongPower = -1;

        public static double ConvertWattTokWattOrDefault(this uint? power)
        {
            return (double?)power / 1000 ?? WrongPower;
        }

        public static float GetWattOrDefaultForForSecondGenerationExecutionStrategy(this uint? power)
        {
            return power.HasValue ? Convert.ToSingle(power.Value) : Convert.ToSingle(WrongPower);
        }

        public static void AddDisplayMessageItem(this List<DisplayMessage> items, DisplayMessage itemToAdd)
        {
            if (items == null)
                items = new List<DisplayMessage>();

            items.Add(itemToAdd);
        }
    }
}
