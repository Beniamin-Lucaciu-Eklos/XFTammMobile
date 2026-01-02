using System.Linq;
using TammMobile.Core;
using TammMobile.Core.App;
using TammMobile.Core.Services.Devices;
using TammMobile.Views.Devices.Electric.SMPR;
using Terranova.CrossPlatform.Mobile.Core.Navigation;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.TammMobile.WorkOrders;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkOrders;

namespace TammMobile
{
    public static class ActivityPagesHelper
    {
        public static TrnViewParameters BuildActivityPageParameters(AppToAppIncomingData incoming,
                                                                            AppToAppOutcomingData outcoming,
                                                                            IDeviceUnitOfWork uow)
        {
            var opeParameters = new TrnViewParameters();

            opeParameters.Add(nameof(AppToAppIncomingData), incoming);
            opeParameters.Add(nameof(AppToAppOutcomingData), outcoming);

            return opeParameters;
        }

        //TMBL Navigation WorkForce Activity Page
        public static string GetWorkOrderActivityPage(string activityCode, TammMobileWorkOrderV1 workOrder)
        {
            if (workOrder.Code == MdmWorkOrderCode.Substitution
                || workOrder.Code == MdmWorkOrderCode.SubstitutionWithoutReprogramming
                || workOrder.Code == MdmWorkOrderCode.Shifting)
            {
                if (activityCode == MdmCommandCode.Installation)
                {
                    return nameof(SMPRInstallationPage);
                }
                else
                {
                    return nameof(SMPRRemovalPage);
                }
            }
            else if (workOrder.Code == MdmWorkOrderCode.Installation)
            {
                return nameof(SMPRInstallationPage);
            }
            else if (workOrder.Code == MdmWorkOrderCode.EmergencySubstitution || workOrder.Code == MdmWorkOrderCode.EmergencyInstallation)
            {
                return nameof(SMPREmergencySubstitutionPage);
            }
            else if (workOrder.Code == MdmWorkOrderCode.Removal)
            {
                return nameof(SMPRRemovalPage);
            }
            else if (workOrder.Code == MdmWorkOrderCode.SupplyActivation)
            {
                return nameof(SMPRSupplyActivationPage);
            }
            else if (workOrder.Code == MdmWorkOrderCode.DeviceReprogramming)
            {
                if (activityCode == MdmCommandCode.DiagnosticsReset || workOrder.ActivityCodes?.FirstOrDefault() == MdmCommandCode.DiagnosticsReset)
                    return nameof(SMPRDiagnosticsResetPage);
                else if (workOrder.ActivityCodes?.FirstOrDefault() == MdmCommandCode.TariffReprogramming)
                    return nameof(SMPRTariffReprogrammingPage);
                else if (workOrder.ActivityCodes?.FirstOrDefault() == MdmCommandCode.DeviceDisplayReprogramming)
                    return nameof(SMPRDisplayReprogrammingPage);
                else if (workOrder.ActivityCodes?.FirstOrDefault() == MdmCommandCode.DeviceDisplayLanguageReprogramming)
                    return nameof(SMPRLanguageReprogrammingPage);
                else
                    return nameof(SMPRReprogrammingPage);
            }
            else if (workOrder.Code == MdmWorkOrderCode.SupplyActivationPostArrearage)
            {
                return nameof(SMPRSupplyActivationPostArrearagePage);
            }
            else if (workOrder.Code == MdmWorkOrderCode.SupplyDisconnection)
            {
                return nameof(SMPRSupplyDisconnectionPage);
            }
            else if (workOrder.Code == MdmWorkOrderCode.SupplyDisconnectionForArrearage)
            {
                return nameof(SMPRSupplyDisconnectionForArrearagePage);
            }
            else if (workOrder.Code == MdmWorkOrderCode.ContractDataVariations)
            {
                return nameof(SMPRContractDataVariationsPage);
            }
            else if (workOrder.Code == MdmWorkOrderCode.SupplyReductionForArrearage)
            {
                return nameof(SMPRSupplyReductionForArrearagePage);
            }
            else if (workOrder.Code == MdmWorkOrderCode.DataReading)
            {
                if (workOrder.IsCurrentReadings())
                {
                    return nameof(SMPRCurrentPeriodReadingsPage);
                }
                else
                {
                    return nameof(SMPRPreviousPeriodReadingsPage);
                }
            }
            else if (workOrder.Code == MdmWorkOrderCode.AccountTransfer)
            {
                return nameof(SMPRAccountTransferPage);
            }
            else
            {
                return null;
            }
        }
    }
}
