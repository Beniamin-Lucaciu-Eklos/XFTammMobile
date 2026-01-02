using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions.Services;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using Terranova.WebApi.Query.V1;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.AlarmSettings
{
    public interface IAlarmSettingsV1Service : IMdmService<IMdmUnitOfWork>
    {
        TrnDataOutcome<TrnDto> LoadDeviceAlarmElectricSettingsForApi(string companyId, TrnSearchSettingsV1 settings);
        DeviceAlarmElectricSettingsV1 LoadDeviceAlarmElectricSettings(string companyId);

        TrnDataOutcome<TrnDto> LoadDeviceEventAlarmElectricSettingsForApi(string companyId, TrnSearchSettingsV1 settings);
        DeviceEventAlarmElectricSettingsV1 LoadDeviceEventAlarmElectricSettings(string companyId);

        MeasurementAlarmElectricSettingsV1 LoadMeasurementAlarmElectricSettings(string companyId);
        TrnDataOutcome<TrnDto> LoadMeasurementAlarmElectricSettingsForApi(string companyId, TrnSearchSettingsV1 settings);

        TrnDataOutcome<DeviceAlarmElectricSettingsV1> UpdateDeviceAlarmElectricSettingsForApi(string companyId, DeviceAlarmElectricSettingsV1 dto);
        TrnDataOutcome<DeviceEventAlarmElectricSettingsV1> UpdateDeviceEventAlarmElectricSettingsForApi(string companyId, DeviceEventAlarmElectricSettingsV1 dto);


        TrnDataOutcome<MeasurementAlarmElectricSettingsV1> UpdateMeasurementAlarmElectricSettingsForApi(string companyId, MeasurementAlarmElectricSettingsV1 dto);

    }
}

