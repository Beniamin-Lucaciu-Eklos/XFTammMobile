using System;
using System.Collections.Generic;
using System.Globalization;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.Tamm.Abstractions;
using Terranova.Tamm.Abstractions.V1.Commands.Tariff;
using static System.FormattableString;
using static TammMobile.Comm.Enel.SMPR.SMPRConstants;

namespace TammMobile.Comm.Enel.SMPR
{
    public static class SMPRExtensions
    {
        public static string ToSMPRTariff(this IEnumerable<TariffConfigurationV1> tariffConfigurations)
        {
            List<TariffConfigurationV1> orderedItems = tariffConfigurations.GetOrderedConfigurations(DefaultTariffMidnight);

            string smprTariff = null;

            foreach (var conf in orderedItems)
            {
                if (smprTariff is not null)
                    smprTariff += ";";

                smprTariff += Invariant($"{conf.EndTime.Value.Hours};{conf.EndTime.Value.Minutes};{conf.Code}");
            }

            return smprTariff;
        }

        //TMBL 0 Tariff
        public static string ToSMPRAnnualTariff(this IEnumerable<DateTime> annualConfigurations)
        {
            string smprAnnualTariff = null;

            if (annualConfigurations.Count() > MaxAnnualTariffItems)
            {
                throw new ArgumentOutOfRangeException(nameof(annualConfigurations));
            }

            foreach (var conf in annualConfigurations)
            {
                if (smprAnnualTariff is not null)
                    smprAnnualTariff += ";";

                smprAnnualTariff += Invariant($"{conf.Day};{conf.Month}");
            }

            return smprAnnualTariff;
        }

        public static string ToSMPRUintAsString(this uint? value)
        {
            return value is not null ? value.Value.ToString("000000", CultureInfo.InvariantCulture) : null;
        }

        public static string ToSMPRddMMyyHHmmssIfNotNull(this DateTime? value)
        {
            return value.TryPackDate("ddMMyyHHmmss");
        }

        public static string ToSMPRddMMyyIfNotNull(this DateTime? value)
        {
            return value.TryPackDate("dd/MM/yy");
        }

        public static int? ToSMPRSocketSelection(this MdmNetworkConnectionKind? value)
        {
            if (value.HasValue)
            {
                switch (value.Value)
                {
                    case MdmNetworkConnectionKind.ThreePhase230VWithNeutralNetwork:
                        return 1;

                    case MdmNetworkConnectionKind.ThreePhase127VWithoutNeutralNetworkRPhaseBridged:
                        return 2;

                    case MdmNetworkConnectionKind.ThreePhase127VWithoutNeutralNetworkSPhaseBridged:
                        return 3;

                    case MdmNetworkConnectionKind.ThreePhase127VWithNeutralNetwork:
                        return 4;

                    default:
                        return null;
                }

            }
            else return null;
        }
    }
}
