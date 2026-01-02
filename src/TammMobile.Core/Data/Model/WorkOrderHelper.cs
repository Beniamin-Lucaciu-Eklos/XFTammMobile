using TammMobile.Resources;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.TammMobile.WorkOrders;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkOrders;

namespace TammMobile.Core.Helpers
{
    public static class WorkOrderHelper
    {
        public static string GetWorkOrderDescription(TammMobileWorkOrderV1 workOrder, string activityCode)
        {
            string description;

            switch (workOrder.Code)
            {
                case MdmWorkOrderCode.Substitution:
                    description = "Devices_Enel_SMPR_Substitution".GetClientResource();
                    break;

                case MdmWorkOrderCode.SubstitutionWithoutReprogramming:
                    description = "Devices_Enel_SMPR_SubstitutionWithoutReprogramming".GetClientResource();
                    break;

                case MdmWorkOrderCode.Shifting:
                    description = "Devices_Enel_SMPR_Shifting".GetClientResource();
                    break;

                case MdmWorkOrderCode.Installation:
                    description = "Devices_Enel_SMPR_InstallationPageTitle".GetClientResource();
                    break;

                case MdmWorkOrderCode.EmergencySubstitution:
                    description = "Devices_Enel_SMPR_EmergencySubstitutionPageTitle".GetClientResource();
                    break;

                case MdmWorkOrderCode.EmergencyInstallation:
                    description = "Devices_Enel_SMPR_InstallationPageTitle".GetClientResource();
                    break;

                case MdmWorkOrderCode.SupplyActivation:
                    description = "Devices_Enel_SMPR_SupplyActivationPageTitle".GetClientResource();
                    break;

                case MdmWorkOrderCode.DeviceReprogramming:
                    {
                        if (activityCode == MdmCommandCode.DiagnosticsReset)
                            description = "Devices_Enel_SMPR_DiagnosticsResetPageTitle".GetClientResource();
                        else if (activityCode == MdmCommandCode.TariffReprogramming)
                            description = "Devices_Enel_SMPR_TariffReprogrammingPageTitle".GetClientResource();
                        else if (activityCode == MdmCommandCode.DeviceDisplayReprogramming)
                            description = "Devices_Enel_SMPR_DisplayReprogrammingPageTitle".GetClientResource();
                        else if (activityCode == MdmCommandCode.DeviceDisplayLanguageReprogramming)
                            description = "Devices_Enel_SMPR_LanguageReprogrammingPageTitle".GetClientResource();
                        else
                            description = "Devices_Enel_SMPR_ReprogrammingPageTitle".GetClientResource();
                    }
                    break;

                case MdmWorkOrderCode.SupplyActivationPostArrearage:
                    description = "Devices_Enel_SMPR_SupplyActivationPostArrearagePageTitle".GetClientResource();
                    break;

                case MdmWorkOrderCode.SupplyDisconnection:
                    description = "Devices_Enel_SMPR_SupplyDisconnectionPageTitle".GetClientResource();
                    break;

                case MdmWorkOrderCode.SupplyDisconnectionForArrearage:
                    description = "Devices_Enel_SMPR_SupplyDisconnectionForArrearagePageTitle".GetClientResource();
                    break;

                case MdmWorkOrderCode.ContractDataVariations:
                    description = "Devices_Enel_SMPR_ContractDataVariationsPageTitle".GetClientResource();
                    break;

                case MdmWorkOrderCode.SupplyReductionForArrearage:
                    description = "Devices_Enel_SMPR_SupplyReductionForArrearagePageTitle".GetClientResource();
                    break;

                case MdmWorkOrderCode.Removal:
                    description = "Devices_Enel_SMPR_RemovalPageTitle".GetClientResource();
                    break;

                case MdmWorkOrderCode.DataReading:
                    if (workOrder.IsCurrentReadings())
                    {
                        description = "Devices_Enel_SMPR_CurrentPeriodReadingsPageTitle".GetClientResource();
                    }
                    else
                    {
                        description = "Devices_Enel_SMPR_PreviousPeriodReadingsPageTitle".GetClientResource();
                    }
                    break;

                case MdmWorkOrderCode.AccountTransfer:
                    description = "Devices_Enel_SMPR_AccountTransferPageTitle".GetClientResource();
                    break;

                default:
                    description = null;
                    break;
            }

            return description;
        }
    }
}
