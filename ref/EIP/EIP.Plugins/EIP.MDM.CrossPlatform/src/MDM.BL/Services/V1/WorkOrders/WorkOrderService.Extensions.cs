using System.Collections.Generic;
using System.Linq;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Commands;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Readings;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkOrders;
using Terranova.EIP.Plugin.MDMM.Domain.V1;

namespace Terranova.EIP.Plugin.MDM.BL.Services.V1.WorkOrders
{
    public static class WorkOrderServiceExtensions
    {
        public static void SetCommunicationStatusIfApplicable(this InternalWorkOrderV1 wo, MdmWorkOrderMacroPhaseStatus communicationStatus)
        {
            if (communicationStatus == MdmWorkOrderMacroPhaseStatus.Disabled || wo.IsCommunicationMacroPhaseApplicable())
            {
                wo.SetCommunicationStatus(communicationStatus);
            }
        }

        public static bool IsCommunicationMacroPhaseApplicable(this InternalWorkOrderV1 wo)
        {
            switch (wo.Flow)
            {
                case MdmWorkOrderFlow.Reti:
                    return true;

                case MdmWorkOrderFlow.ExternalHes:
                    return wo.ErpCode != MdmErpCode.Tamm;

                case MdmWorkOrderFlow.Standard:
                default:
                    return wo.ExecutionMode == MdmWorkOrderExecutionMode.Remote && wo.ErpCode != MdmErpCode.Tamm;
            }
        }

        public static bool ContainsCommand(this IEnumerable<InternalCommandV1> existingCommands, InternalCommandV1 neededCommand)
        {
            var remainingCommands = GetRemainingCommands(existingCommands, neededCommand);
            return remainingCommands == null || remainingCommands.Count() == 0;
        }

        public static bool AreAllExecutedAndProcessed(this IEnumerable<InternalCommandV1> commands)
        {
            if (commands == null || commands.Count() == 0)
                return true;

            var notExecutedCommands = commands.Where(x => x.Status == MdmCommandStatus.New || x.Status == MdmCommandStatus.Pending || x.Status == MdmCommandStatus.Received);
            return notExecutedCommands.Count() == 0;
        }

        public static IEnumerable<InternalCommandV1> GetRemainingCommands(this IEnumerable<InternalCommandV1> existingCommands, InternalCommandV1 neededCommand)
        {
            return GetRemainingCommands(existingCommands, new InternalCommandV1[] { neededCommand });
        }

        public static IEnumerable<InternalCommandV1> GetRemainingCommands(this IEnumerable<InternalCommandV1> existingCommands, IEnumerable<InternalCommandV1> neededCommands)
        {
            var remainingCommands = new List<InternalCommandV1>();

            if (neededCommands != null && neededCommands.Count() > 0)
            {
                foreach (InternalCommandV1 neededCommand in neededCommands)
                {
                    if (existingCommands == null || !existingCommands.Any(c => c.Code == neededCommand.Code))
                        remainingCommands.Add(neededCommand);
                }
            }

            return remainingCommands;
        }

        public static double? ReadingValueFromWattToKilowatt(this double? readingValue)
        {
            if (readingValue.HasValue)
            {
                return readingValue.Value / 1000;
            }
            else
            {
                return null;
            }
        }

        public static ReadingData.FSMValue GetSignOfMeasure(this MdmElectricReadingSign readingSign)
        {
            return readingSign == MdmElectricReadingSign.Input
                                        ? ReadingData.FSMValue.Positive
                                        : ReadingData.FSMValue.Negative;
        }
    }
}
