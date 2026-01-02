using System;

namespace Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.StandardHesIntegration
{
    public static class StandardHesIntegrationV1XmlExtensions
    {
        public const double WrongPower = -1;

        public static double ConvertWattTokWattOrDefault(this uint? power)
        {
            if (!power.HasValue)
                return WrongPower;

            return (double?)power / 1000 ?? WrongPower;
        }

        public static float GetWattOrDefaultForForSecondGenerationExecutionStrategy(this uint? power)
        {
            return power.HasValue ? Convert.ToSingle(power.Value) : Convert.ToSingle(WrongPower);
        }
    }
}
