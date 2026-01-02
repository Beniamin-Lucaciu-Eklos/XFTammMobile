using DBEnum;
using System;
using System.Linq;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.StandardHesIntegration;

namespace Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.StandardHesIntegration
{
    public static partial class StandardHesIntegrationV1MappingHelper
    {
        public static string MapJmsRequestQueueName(string commandCode, bool isMassiveRemoteWorkOrder, string linkedCommandCode)
        {
            if (isMassiveRemoteWorkOrder && (commandCode == MdmCommandCode.TotalizersReading || (commandCode == MdmCommandCode.Cancellation && linkedCommandCode == MdmCommandCode.TotalizersReading)))
            {
                return StandardHesIntegrationConstants.ReadingOrderRequestQueueName;
            }

            switch (commandCode)
            {
                case MdmCommandCode.DeviceReprogramming:
                case MdmCommandCode.AccountTransfer:
                case MdmCommandCode.ContractDataVariations:
                case MdmCommandCode.SupplyActivation:
                case MdmCommandCode.SupplyActivationPostArrearage:
                case MdmCommandCode.SupplyDisconnection:
                case MdmCommandCode.SupplyDisconnectionForArrearage:
                case MdmCommandCode.SupplyReductionForArrearage:
                case MdmCommandCode.DeviceDisplayLanguageReprogramming:
                case MdmCommandCode.DeviceDisplayReprogramming:
                case MdmCommandCode.TariffReprogramming:
                case MdmCommandCode.TotalizersReading:
                case MdmCommandCode.LoadProfilesReading:
                case MdmCommandCode.CompleteMeasuresReading:
                case MdmCommandCode.Shifting:
                case MdmCommandCode.Substitution:
                case MdmCommandCode.EmergencySubstitution:
                case MdmCommandCode.UnplannedSubstitution:
                case MdmCommandCode.EmergencyInstallation:
                case MdmCommandCode.SubstitutionWithoutReprogramming:
                case MdmCommandCode.Installation:
                case MdmCommandCode.Removal:
                case MdmCommandCode.EmergencyRemoval:
                case MdmCommandCode.DiagnosticsReset:
                case MdmCommandCode.Cancellation:
                    return StandardHesIntegrationConstants.CustomerManagementOrderRequestQueueName;

                case MdmCommandCode.AddDeviceToHes:
                case MdmCommandCode.UpdateDeviceToHes:
                case MdmCommandCode.RemoveDeviceFromHes:
                    return StandardHesIntegrationConstants.MeterRequestQueueName;

                case MdmCommandCode.AddSupplyPointToHes:
                case MdmCommandCode.UpdateSupplyPointToHes:
                case MdmCommandCode.RemoveSupplyPointFromHes:
                    return StandardHesIntegrationConstants.SupplyPointRequestQueueName;

                case MdmCommandCode.AddDeviceToSupplyPointLinkToHes:
                case MdmCommandCode.UpdateDeviceToSupplyPointLinkToHes:
                case MdmCommandCode.RemoveDeviceToSupplyPointLinkFromHes:
                    return StandardHesIntegrationConstants.SupplyPointMeterInventoryRequestQueueName;

                case MdmCommandCode.AddWorkForceOperatorToHes:
                case MdmCommandCode.UpdateWorkForceOperatorToHes:
                case MdmCommandCode.RemoveWorkForceOperatorFromHes:
                    return StandardHesIntegrationConstants.OperatorRequestQueueName;

                case MdmCommandCode.AddOperationalUnitToHes:
                case MdmCommandCode.UpdateOperationalUnitToHes:
                case MdmCommandCode.RemoveOperationalUnitFromHes:
                    return StandardHesIntegrationConstants.OperationalUnitRequestQueueName;

                case MdmCommandCode.AddSubstationToHes:
                case MdmCommandCode.UpdateSubstationToHes:
                case MdmCommandCode.RemoveSubstationFromHes:
                case MdmCommandCode.AddTransformerToHes:
                case MdmCommandCode.RemoveTransformerFromHes:
                case MdmCommandCode.AddSupplyPointToTransformerLinkToHes:
                case MdmCommandCode.RemoveSupplyPointToTransformerLinkFromHes:
                case MdmCommandCode.AddLineToTransformerLinkToHes:
                case MdmCommandCode.RemoveLineToTransformerLinkFromHes:
                    return StandardHesIntegrationConstants.LowVoltageNetworkInventoryRequestQueueName;

                default:
                    throw new TrnNotSupportedException($"MdmCommandCode {commandCode} not mapped to a REQUEST queue yet!");
            }
        }

        public static string MapJmsResponseQueueName(string commandResponseCode)
        {
            switch (commandResponseCode)
            {
                case MdmCommandResponseCode.UnplannedOrder:
                    return StandardHesIntegrationConstants.UnplannedOrderResponseQueueName;

                default:
                    throw new TrnNotSupportedException($"MdmCommandResponseCode {commandResponseCode} not mapped to a RESPONSE queue yet!");
            }
        }

        public static StandardHesIntegrationQueueKind GetXmlMessageVersionForCompanyOrDefault(string queueName, string serverFeaturesRaw)
        {
            var queueInfo = StandardHesIntegrationConstants.QueueInfos.Where(x => x.QueueName.ToLower().Contains(queueName.ToLower())).FirstOrDefault();
            var messageVersion = queueInfo.DefaultMessageVersion;

            if (serverFeaturesRaw.IsNullOrWhiteSpace())
                return messageVersion;

            var queueSettingsForCompany = serverFeaturesRaw.Split(new string[] { TrnSeparators.ValuesSeparator }, StringSplitOptions.None);

            foreach (var queueSetting in queueSettingsForCompany)
            {
                var queueSettingNameAndVersion = queueSetting.Split(new string[] { TrnSeparators.PropertiesSeparator }, StringSplitOptions.None);
                if (queueSettingNameAndVersion == null || queueSettingNameAndVersion.Length != 2)
                    continue;

                var queueSettingName = queueSettingNameAndVersion[0];
                var queueSettingVersion = queueSettingNameAndVersion[1];

                if (!queueSettingName.IsNullOrWhiteSpace() && !queueSettingVersion.IsNullOrWhiteSpace()
                    && queueInfo.QueueName.ToLower().Contains(queueSettingName.ToLower()) &&
                    DBEnum<StandardHesIntegrationQueueKind>.TryParseDBValue(queueSettingVersion, out messageVersion))
                {
                    return messageVersion;
                }
            }

            return messageVersion;
        }

        public static MdmCommandRequestTarget MapCommandRequestTarget(string queueName)
        {
            switch (queueName)
            {
                case StandardHesIntegrationConstants.MeterRequestQueueName:
                    return MdmCommandRequestTarget.StandardXmlHesIntegrationMeterRequest;
                case StandardHesIntegrationConstants.SupplyPointRequestQueueName:
                    return MdmCommandRequestTarget.StandardXmlHesIntegrationSupplyPointRequest;
                case StandardHesIntegrationConstants.SupplyPointMeterInventoryRequestQueueName:
                    return MdmCommandRequestTarget.StandardXmlHesIntegrationSupplyPointMeterInventoryRequest;
                case StandardHesIntegrationConstants.OperatorRequestQueueName:
                    return MdmCommandRequestTarget.StandardXmlHesIntegrationOperatorRequest;
                case StandardHesIntegrationConstants.OperationalUnitRequestQueueName:
                    return MdmCommandRequestTarget.StandardXmlHesIntegrationOperationalUnitRequest;
                case StandardHesIntegrationConstants.CustomerManagementOrderRequestQueueName:
                    return MdmCommandRequestTarget.StandardXmlHesIntegrationCustomerManagementOrderRequest;
                case StandardHesIntegrationConstants.ReadingOrderRequestQueueName:
                    return MdmCommandRequestTarget.StandardXmlHesIntegrationReadingOrderRequest;
                case StandardHesIntegrationConstants.LowVoltageNetworkInventoryRequestQueueName:
                    return MdmCommandRequestTarget.StandardXmlHesIntegrationLowVoltageNetworkInventoryRequest;
                case StandardHesIntegrationConstants.UnplannedOrderResponseQueueName:
                    return MdmCommandRequestTarget.StandardXmlHesIntegrationUnplannedOrderResponse;
                case StandardHesIntegrationConstants.UnplannedOrderRequestQueueName:
                    return MdmCommandRequestTarget.Tamm;
                default:
                    return MdmCommandRequestTarget.Unknown;
            }
        }

        public static MdmCommandAnswerSource MapCommandAnswerSource(string queueName)
        {
            switch (queueName)
            {
                case StandardHesIntegrationConstants.CustomerManagementOrderResponseQueueName:
                    return MdmCommandAnswerSource.StandardXmlHesIntegrationCustomerManagementOrderResponse;
                case StandardHesIntegrationConstants.LowVoltageNetworkInventoryResponseQueueName:
                    return MdmCommandAnswerSource.StandardXmlHesIntegrationLowVoltageNetworkInventoryResponse;
                case StandardHesIntegrationConstants.MeterResponseQueueName:
                    return MdmCommandAnswerSource.StandardXmlHesIntegrationMeterResponse;
                case StandardHesIntegrationConstants.OperationalUnitResponseQueueName:
                    return MdmCommandAnswerSource.StandardXmlHesIntegrationOperationalUnitResponse;
                case StandardHesIntegrationConstants.OperatorResponseQueueName:
                    return MdmCommandAnswerSource.StandardXmlHesIntegrationOperatorResponse;
                case StandardHesIntegrationConstants.ReadingOrderResponseQueueName:
                    return MdmCommandAnswerSource.StandardXmlHesIntegrationReadingOrderResponse;
                case StandardHesIntegrationConstants.SupplyPointMeterInventoryResponseQueueName:
                    return MdmCommandAnswerSource.StandardXmlHesIntegrationSupplyPointMeterInventoryResponse;
                case StandardHesIntegrationConstants.SupplyPointResponseQueueName:
                    return MdmCommandAnswerSource.StandardXmlHesIntegrationSupplyPointResponse;
                case StandardHesIntegrationConstants.UnplannedOrderResponseQueueName:
                    return MdmCommandAnswerSource.StandardXmlHesIntegrationUnplannedOrderResponse;

                default:
                    return MdmCommandAnswerSource.Unknown;
            }
        }
    }
}

