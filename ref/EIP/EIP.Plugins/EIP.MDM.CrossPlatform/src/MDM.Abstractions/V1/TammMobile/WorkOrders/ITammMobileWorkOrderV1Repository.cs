using System;
using System.Collections.Generic;
using Terranova.EIP.Plugin.MDM.Abstractions.Repositories;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Commands;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Commands.ElectricContents;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Devices.Security;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.QuarterHour;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Readings;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkOrders;
using Terranova.Tamm.Abstractions.Devices.TammMobile;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.TammMobile.WorkOrders
{
    public interface ITammMobileWorkOrderV1Repository : IMdmRepository<IMdmUnitOfWork>
    {
        TammMobileWorkOrderV1 Build(string workOrderId, string companyId, WorkOrderRequestBaseInfoV1 request, WorkOrderSupplyActivationElectricContentExtendedV1 specializedContent, TammMobileDeviceV1 device, DeviceSecurityKeysV1 deviceKeys);

        TammMobileWorkOrderV1 Build(string workOrderId, string companyId, WorkOrderRequestBaseInfoV1 request, WorkOrderSupplyDisconnectionElectricContentExtendedV1 specializedContent, TammMobileDeviceV1 device, DeviceSecurityKeysV1 deviceKeys);

        TammMobileWorkOrderV1 Build(string workOrderId, string companyId, WorkOrderRequestBaseInfoV1 request, WorkOrderContractDataVariationsElectricContentExtendedV1 specializedContent, TammMobileDeviceV1 device, DeviceSecurityKeysV1 deviceKeys);

        TammMobileWorkOrderV1 Build(string workOrderId, string companyId, WorkOrderRequestBaseInfoV1 request, WorkOrderAccountTransferElectricContentExtendedV1 specializedContent, TammMobileDeviceV1 device, DeviceSecurityKeysV1 deviceKeys);

        TammMobileWorkOrderV1 Build(string workOrderId, string companyId, WorkOrderRequestBaseInfoV1 request, WorkOrderDeviceReprogrammingElectricContentExtendedV1 specializedContent, DeviceReprogrammingElectricCommandContentExtendedV1 specializedCommandContent, TammMobileDeviceV1 device, DeviceSecurityKeysV1 deviceKeys);

        TammMobileWorkOrderV1 Build(string workOrderId, string companyId, WorkOrderRequestBaseInfoV1 request, WorkOrderDeviceReprogrammingElectricContentExtendedV1 specializedContent, DiagnosticsResetElectricCommandContentExtendedV1 specializedCommandContent, TammMobileDeviceV1 device, DeviceSecurityKeysV1 deviceKeys);

        TammMobileWorkOrderV1 Build(string workOrderId, string companyId, WorkOrderRequestBaseInfoV1 request, WorkOrderDeviceReprogrammingElectricContentExtendedV1 specializedContent, DeviceDisplayReprogrammingElectricCommandContentExtendedV1 specializedCommandContent, TammMobileDeviceV1 device, DeviceSecurityKeysV1 deviceKeys);

        TammMobileWorkOrderV1 Build(string workOrderId, string companyId, WorkOrderRequestBaseInfoV1 request, WorkOrderDeviceReprogrammingElectricContentExtendedV1 specializedContent, DeviceDisplayLanguageReprogrammingElectricCommandContentExtendedV1 specializedCommandContent, TammMobileDeviceV1 device, DeviceSecurityKeysV1 deviceKeys);

        TammMobileWorkOrderV1 Build(string workOrderId, string companyId, WorkOrderRequestBaseInfoV1 request, WorkOrderDeviceReprogrammingElectricContentExtendedV1 specializedContent, TariffReprogrammingElectricCommandContentExtendedV1 specializedCommandContent, TammMobileDeviceV1 device, DeviceSecurityKeysV1 deviceKeys);

        TammMobileWorkOrderV1 Build(string workOrderId, string companyId, WorkOrderRequestBaseInfoV1 request, WorkOrderDataReadingElectricContentExtendedV1 specializedContent, TammMobileDeviceV1 device, DeviceSecurityKeysV1 deviceKeys);

        TammMobileWorkOrderV1 Build(string workOrderId, string companyId, WorkOrderRequestBaseInfoV1 request, WorkOrderDeviceDataReadingElectricContentExtendedV1 specializedContent, TammMobileDeviceV1 device, DeviceSecurityKeysV1 deviceKeys);

        TammMobileWorkOrderV1 Build(string workOrderId, string companyId, WorkOrderRequestBaseInfoV1 request, WorkOrderSupplyReductionForArrearageElectricContentExtendedV1 specializedContent, TammMobileDeviceV1 device, DeviceSecurityKeysV1 deviceKeys);

        TammMobileWorkOrderV1 Build(string workOrderId, string companyId, WorkOrderRequestBaseInfoV1 request, WorkOrderSupplyDisconnectionForArrearageElectricContentExtendedV1 specializedContent, TammMobileDeviceV1 device, DeviceSecurityKeysV1 deviceKeys);

        TammMobileWorkOrderV1 Build(string workOrderId, string companyId, WorkOrderRequestBaseInfoV1 request, WorkOrderSupplyActivationPostArrearageElectricContentExtendedV1 specializedContent, TammMobileDeviceV1 device, DeviceSecurityKeysV1 deviceKeys);

        TammMobileWorkOrderV1 Build(string workOrderId, string companyId, WorkOrderRequestBaseInfoV1 request, WorkOrderInstallationElectricContentExtendedV1 specializedContent, TammMobileDeviceV1 additionalDevice, DeviceSecurityKeysV1 additionalDeviceKeys);

        TammMobileWorkOrderV1 Build(string workOrderId, string companyId, WorkOrderRequestBaseInfoV1 request, WorkOrderRemovalElectricContentExtendedV1 specializedContent, TammMobileDeviceV1 device, DeviceSecurityKeysV1 deviceKeys);

        TammMobileWorkOrderV1 Build(string workOrderId, string companyId, WorkOrderRequestBaseInfoV1 request, WorkOrderShiftingElectricContentExtendedV1 specializedContent, TammMobileDeviceV1 device, DeviceSecurityKeysV1 deviceKeys);

        TammMobileWorkOrderV1 Build(string workOrderId, string companyId, WorkOrderRequestBaseInfoV1 request, IWorkOrderSubstitutionElectricContentExtendedV1 specializedContent, TammMobileDeviceV1 device, DeviceSecurityKeysV1 deviceKeys, TammMobileDeviceV1 additionalDevice, DeviceSecurityKeysV1 additionalDeviceKeys);

        TammMobileWorkOrderV1 Build(string workOrderId, string companyId, WorkOrderRequestBaseInfoV1 request, WorkOrderEmergencySubstitutionElectricContentExtendedV1 specializedContent, TammMobileDeviceV1 additionalDevice, DeviceSecurityKeysV1 additionalDeviceKeys);

        TammMobileWorkOrderV1 Build(string workOrderId, string companyId, WorkOrderRequestBaseInfoV1 request, WorkOrderValveClosingGasContentExtendedV1 specializedContent, TammMobileDeviceV1 device, DeviceSecurityKeysV1 deviceKeys);

        TammMobileWorkOrderV1 Build(string workOrderId, string companyId, WorkOrderRequestBaseInfoV1 request, WorkOrderValveOpeningAuthorizationGasContentExtendedV1 specializedContent, TammMobileDeviceV1 device, DeviceSecurityKeysV1 deviceKeys);

        TammMobileWorkOrderV1 Build(string workOrderId, string companyId, WorkOrderRequestBaseInfoV1 request, WorkOrderTotalizersReading269GasContentExtendedV1 specializedContent, TammMobileDeviceV1 device, DeviceSecurityKeysV1 deviceKeys);

        bool HasKeys(TammMobileWorkOrderV1 workOrder, TammMobileDeviceManufacturerKind manufacturer);

        CommandRequestContentV1 ExtractCommandRequestContent(TammMobileActivityOutcomeV1 activityOutcome);

        CommandOutcomeContentV1 ExtractCommandOutcomeContent(TammMobileActivityOutcomeV1 activityOutcome);

        List<ReadingV1> TryExtractReadings(TammMobileActivityOutcomeV1 activityOutcome, DateTime? receivingDate);

        List<InternalReadingRawDataV1> TryExtractRawReadings(TammMobileActivityOutcomeV1 activityOutcome);

        List<InternalQuarterHourLoadProfileRawDataV1> TryExtractRawQuarterHourLoadProfiles(TammMobileActivityOutcomeV1 activityOutcome);
    }
}