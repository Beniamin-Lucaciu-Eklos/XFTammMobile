using System;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Readings;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.Commands
{
    public static class CommandReadingExtensions
    {
        public static Tuple<MdmReadingType, MdmReadingOrigin> ComputeDefaultReadingsInfoByCommandCode(this string commandCode)
        {
            MdmReadingType readingType;
            MdmReadingOrigin origin;

            switch (commandCode)
            {
                case MdmCommandCode.SupplyActivation:
                    {
                        readingType = MdmReadingType.Instantaneous;
                        origin = MdmReadingOrigin.SupplyActivation;
                    }
                    break;

                case MdmCommandCode.SupplyActivationPostArrearage:
                    {
                        readingType = MdmReadingType.Instantaneous;
                        origin = MdmReadingOrigin.SupplyActivationPostArrearage;
                    }
                    break;

                case MdmCommandCode.SupplyDisconnection:
                case MdmCommandCode.SupplyDisconnectionForArrearage:
                    {
                        readingType = MdmReadingType.Instantaneous;
                        origin = MdmReadingOrigin.SupplyDisconnection;
                    }
                    break;

                case MdmCommandCode.SupplyReductionForArrearage:
                    {
                        readingType = MdmReadingType.Instantaneous;
                        origin = MdmReadingOrigin.SupplyReduction;
                    }
                    break;

                case MdmCommandCode.AccountTransfer:
                    {
                        readingType = MdmReadingType.Instantaneous;
                        origin = MdmReadingOrigin.AccountTransfer;
                    }
                    break;

                case MdmCommandCode.DeviceReprogramming:
                case MdmCommandCode.ContractDataVariations:
                case MdmCommandCode.DeviceDisplayLanguageReprogramming:
                case MdmCommandCode.DeviceDisplayReprogramming:
                case MdmCommandCode.DiagnosticsReset:
                case MdmCommandCode.TariffReprogramming:
                    {
                        readingType = MdmReadingType.Instantaneous;
                        origin = MdmReadingOrigin.DeviceReprogramming;
                    }
                    break;

                case MdmCommandCode.Installation:
                    {
                        readingType = MdmReadingType.Instantaneous;
                        origin = MdmReadingOrigin.Installation;
                    }
                    break;

                case MdmCommandCode.Removal:
                    {
                        readingType = MdmReadingType.Instantaneous;
                        origin = MdmReadingOrigin.Removal;
                    }
                    break;

                case MdmCommandCode.DataReadingLoadCurves:
                case MdmCommandCode.DataReadingTotalizers:
                case MdmCommandCode.LoadProfilesReading:
                case MdmCommandCode.TotalizersReading:
                case MdmCommandCode.CompleteMeasuresReading:
                    {
                        readingType = MdmReadingType.BillingPeriod;
                        origin = MdmReadingOrigin.DataReading;
                    }
                    break;

                default:
                    {
                        readingType = MdmReadingType.Instantaneous;
                        origin = MdmReadingOrigin.DeviceReprogramming;
                    }
                    break;
            }

            return new Tuple<MdmReadingType, MdmReadingOrigin>(readingType, origin);
        }
    }
}
