using System;
using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.EIP.Model.WebPage;
using Terranova.EIP.Plugin.MDM.App;
using static Terranova.EIP.Plugin.MDM.Abstractions.VirtualServicesKeys;

namespace Terranova.EIP.Plugin.MDM.Modules
{
    [ExcludeFromCodeCoverage]
    public partial class mConfigTab2_TLMNGVS_Telemanagement : UserControlBase, UserControlVirtualService
    {
        public string VirtualServiceName { get => TelemanagementVirtualServiceConfiguration.ServiceName; }
        public mConfigTab2 ParentControl { get; set; }

        public MeasurementsVirtualServiceConfiguration CreateServiceConfiguration()
        {
            return new MeasurementsVirtualServiceConfiguration();
        }

        public string Get()
        {
            try
            {
                var context = MdmApplication.Current.ContextFactory.Create(Terranova.EIP.Model.Common.EIPEnvironment.IDNs[0]);
                var configuration = new TelemanagementVirtualServiceConfiguration();
                configuration.WorkOrdersValidateAndProcessIncomingRequests = BaseTLMNGWorkOrdersValidateAndProcessIncomingRequests.GetValues();
                configuration.WorkOrdersWorkFlowManager = BaseTLMNGWorkOrdersWorkFlowManager.GetValues();
                configuration.WorkOrdersProcessExpired = BaseTLMNGWorkOrdersProcessExpired.GetValues();
                configuration.WorkOrdersApplyMassiveWorkOrdersUpdateProcedures = BaseTLMNGWorkOrdersApplyMassiveWorkOrdersUpdateProcedures.GetValues();
                configuration.WorkOrdersImportCommandsRawData = BaseTLMNGWorkOrdersImportCommandsRawData.GetValues();
                configuration.CommandsProcessStandAloneCommands = BaseTLMNGCommandsProcessStandAloneCommands.GetValues();
                configuration.ProcessAutomaticMassiveWorkOrders = BaseTLMNGProcessAutomaticMassiveWorkOrders.GetValues();
                return configuration.SerializeAsJson(context);
            }
            catch (Exception ex)
            {
                TrnLogger.Instance.WriteError(ex);
                throw;
            }
        }

        public void Set(string configurationAsJson)
        {
            try
            {
                dvTLMNG.Visible = true;
                BaseTLMNGWorkOrdersValidateAndProcessIncomingRequests.Reset();
                BaseTLMNGWorkOrdersWorkFlowManager.Reset();
                BaseTLMNGWorkOrdersProcessExpired.Reset();
                BaseTLMNGWorkOrdersApplyMassiveWorkOrdersUpdateProcedures.Reset();
                BaseTLMNGWorkOrdersImportCommandsRawData.Reset();
                BaseTLMNGCommandsProcessStandAloneCommands.Reset();
                BaseTLMNGProcessAutomaticMassiveWorkOrders.Reset();

                var parsed = ParentControl.ParseConfigurationOrDefault<TelemanagementVirtualServiceConfiguration>(configurationAsJson);
                var configuration = parsed.Item1;
                var isDefault = parsed.Item2;
                if (!isDefault)
                {
                    var defaultConf = (TelemanagementVirtualServiceConfiguration)configuration.GetDefault();
                    BaseTLMNGWorkOrdersValidateAndProcessIncomingRequests.SetConfigureDefault(defaultConf.WorkOrdersValidateAndProcessIncomingRequests);
                    BaseTLMNGWorkOrdersWorkFlowManager.SetConfigureDefault(defaultConf.WorkOrdersWorkFlowManager);
                    BaseTLMNGWorkOrdersProcessExpired.SetConfigureDefault(defaultConf.WorkOrdersProcessExpired);
                    BaseTLMNGWorkOrdersApplyMassiveWorkOrdersUpdateProcedures.SetConfigureDefault(defaultConf.WorkOrdersApplyMassiveWorkOrdersUpdateProcedures);
                    BaseTLMNGWorkOrdersImportCommandsRawData.SetConfigureDefault(defaultConf.WorkOrdersImportCommandsRawData);
                    BaseTLMNGCommandsProcessStandAloneCommands.SetConfigureDefault(defaultConf.CommandsProcessStandAloneCommands);
                    BaseTLMNGProcessAutomaticMassiveWorkOrders.SetConfigureDefault(defaultConf.ProcessAutomaticMassiveWorkOrders);
                }
                if (configuration != null)
                {
                    BaseTLMNGWorkOrdersValidateAndProcessIncomingRequests.SetValues(configuration.WorkOrdersValidateAndProcessIncomingRequests);
                    BaseTLMNGWorkOrdersWorkFlowManager.SetValues(configuration.WorkOrdersWorkFlowManager);
                    BaseTLMNGWorkOrdersProcessExpired.SetValues(configuration.WorkOrdersProcessExpired);
                    BaseTLMNGWorkOrdersApplyMassiveWorkOrdersUpdateProcedures.SetValues(configuration.WorkOrdersApplyMassiveWorkOrdersUpdateProcedures);
                    BaseTLMNGWorkOrdersImportCommandsRawData.SetValues(configuration.WorkOrdersImportCommandsRawData);
                    BaseTLMNGCommandsProcessStandAloneCommands.SetValues(configuration.CommandsProcessStandAloneCommands);
                    BaseTLMNGProcessAutomaticMassiveWorkOrders.SetValues(configuration.ProcessAutomaticMassiveWorkOrders);
                }
            }
            catch (Exception ex)
            {
                TrnLogger.Instance.WriteError(ex);
                throw;
            }
        }

        public string GetTaskResourceName(string taskName)
        {
                return GetLocalResourceObject(taskName).ToString();
        }
    }
}

