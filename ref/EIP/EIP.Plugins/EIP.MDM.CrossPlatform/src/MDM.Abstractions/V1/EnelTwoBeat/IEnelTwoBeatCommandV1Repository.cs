using System.Collections.Generic;
using Terranova.EIP.Plugin.MDM.Abstractions.Repositories;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Commands;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.DeviceData;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.VoltageVariations;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Interruptions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.QuarterHour;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Readings;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.EnelTwoBeat
{
    public interface IEnelTwoBeatCommandV1Repository : IMdmRepository<IMdmUnitOfWork>
    {
        List<InternalCommandV1> ParseEnterResponse(string queueName, string xmlMessage);
        List<InternalQuarterHourLoadProfileRawDataV1> ParsePublishLoadProfile(string xmlMessage);
        List<InternalReadingRawDataV1> ParsePublishRroForReadings(string xmlMessage);
        List<InternalCommandV1> ParsePublishRroForInternalCommands(string xmlMessage);
        List<InternalCommandRawDataV1> ParsePublishRroForInternalCommandsRawData(string xmlMessage);
        List<InternalReadingRawDataV1> ParsePublishCmoForReadings(string xmlMessage, bool isCommandForBillingReadings);
        List<InternalCommandV1> ParsePublishCmoForInternalCommands(string xmlMessage);
        List<InternalCommandV1> ParsePublishCommissioningForInternalCommands(string xmlMessage);
        List<DeviceRawDataV1> ParsePublishCommissioningForDeviceData(string xmlMessage);
        List<InternalReadingRawDataV1> ParsePublishDailyClosureForReadings(string xmlMessage);
        List<InternalCommandV1> ParseEnterMeterResponse(string xmlMessage);
        List<InternalCommandV1> ParseEnterLpResponse(string xmlMessage);
        List<InternalCommandV1> ParseEnterLvnResponse(string xmlMessage);
        List<InternalCommandV1> ParsePublishViroForInternalCommands(string xmlMessage);
        List<InternalCommandV1> ParsePublishVvroForInternalCommands(string xmlMessage);
        List<ElectricInterruptionRawDataV1> ParsePublishViroForInterruptions(string xmlMessage);
		List<ElectricVoltageVariationRawDataV1> ParsePublishVvroForVoltageVariations(string xmlMessage);
        List<InternalCommandV1> ParseCancellationCmoResponseForInternalCommands(string xmlMessage);
        List<InternalCommandV1> ParseWriteMeterRegistersResponse(string xmlMessage);
    }
}
