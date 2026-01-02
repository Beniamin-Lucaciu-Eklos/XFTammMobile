using System;
using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.EIP.Model.WebPage;
using Terranova.EIP.Plugin.MDM.App;
using static Terranova.EIP.Plugin.MDM.Abstractions.VirtualServicesKeys;

namespace Terranova.EIP.Plugin.MDM.Modules
{
    [ExcludeFromCodeCoverage]
    public partial class mConfigTab2_RETIEVS_RetiEnergia : UserControlBase, UserControlVirtualService
    {
        public string VirtualServiceName { get => RetiEnergiaVirtualServiceConfiguration.ServiceName; }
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
                var configuration = new RetiEnergiaVirtualServiceConfiguration();
                configuration.NotifyStandAloneCommandsOutcomeToErp = BaseRETIENotifyStandAloneCommandsOutcomeToErp.GetValues();
                configuration.WorkOrdersNotifyOutcomeToErp = BaseRETIEWorkOrdersNotifyOutcomeToErp.GetValues();
                configuration.SupplyPointMetersCommissioningAndNotifyToErp = BaseRETIESupplyPointMetersApplyCommissioningAlghorithmAndNotifyToErp.GetValues();
                configuration.SupplyPointMeters2GEnablingAndNotifyToErp = BaseRETIESupplyPointMetersApply2GEnablingAlghorithmAndNotifyToErp.GetValues();
                configuration.DataExportSendQuarterHourLoadProfileToErp = BaseRETIEDataExportSendQuarterHourLoadProfileToErp.GetValues();
                configuration.WorkOrdersComputePerformanceAndNotifyForRetiEnergia = BaseRETIEWorkOrdersComputePerformanceAndNotifyForRetiEnergia.GetValues();
                configuration.SendDeviceDataToRetiEnergia = BaseRETIESendDeviceDataToRetiEnergia.GetValues();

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
                dvRETIE.Visible = true;
                BaseRETIENotifyStandAloneCommandsOutcomeToErp.Reset();
                BaseRETIEWorkOrdersNotifyOutcomeToErp.Reset();
                BaseRETIESupplyPointMetersApplyCommissioningAlghorithmAndNotifyToErp.Reset();
                BaseRETIESupplyPointMetersApply2GEnablingAlghorithmAndNotifyToErp.Reset();
                BaseRETIEDataExportSendQuarterHourLoadProfileToErp.Reset();
                BaseRETIEWorkOrdersComputePerformanceAndNotifyForRetiEnergia.Reset();
                BaseRETIESendDeviceDataToRetiEnergia.Reset();

                var parsed = ParentControl.ParseConfigurationOrDefault<RetiEnergiaVirtualServiceConfiguration>(configurationAsJson);
                var configuration = parsed.Item1;
                var isDefault = parsed.Item2;
                if (!isDefault)
                {
                    var defaultConf = (RetiEnergiaVirtualServiceConfiguration)configuration.GetDefault();
                    BaseRETIENotifyStandAloneCommandsOutcomeToErp.SetConfigureDefault(defaultConf.NotifyStandAloneCommandsOutcomeToErp);
                    BaseRETIEWorkOrdersNotifyOutcomeToErp.SetConfigureDefault(defaultConf.WorkOrdersNotifyOutcomeToErp);
                    BaseRETIESupplyPointMetersApplyCommissioningAlghorithmAndNotifyToErp.SetConfigureDefault(defaultConf.SupplyPointMetersCommissioningAndNotifyToErp);
                    BaseRETIESupplyPointMetersApply2GEnablingAlghorithmAndNotifyToErp.SetConfigureDefault(defaultConf.SupplyPointMeters2GEnablingAndNotifyToErp);
                    BaseRETIEDataExportSendQuarterHourLoadProfileToErp.SetConfigureDefault(defaultConf.DataExportSendQuarterHourLoadProfileToErp);
                    BaseRETIEWorkOrdersComputePerformanceAndNotifyForRetiEnergia.SetConfigureDefault(defaultConf.WorkOrdersComputePerformanceAndNotifyForRetiEnergia);
                    BaseRETIESendDeviceDataToRetiEnergia.SetConfigureDefault(defaultConf.SendDeviceDataToRetiEnergia);
                }
                if (configuration != null)
                {
                    BaseRETIENotifyStandAloneCommandsOutcomeToErp.SetValues(configuration.NotifyStandAloneCommandsOutcomeToErp);
                    BaseRETIEWorkOrdersNotifyOutcomeToErp.SetValues(configuration.WorkOrdersNotifyOutcomeToErp);
                    BaseRETIESupplyPointMetersApplyCommissioningAlghorithmAndNotifyToErp.SetValues(configuration.SupplyPointMetersCommissioningAndNotifyToErp);
                    BaseRETIESupplyPointMetersApply2GEnablingAlghorithmAndNotifyToErp.SetValues(configuration.SupplyPointMeters2GEnablingAndNotifyToErp);
                    BaseRETIEDataExportSendQuarterHourLoadProfileToErp.SetValues(configuration.DataExportSendQuarterHourLoadProfileToErp);
                    BaseRETIEWorkOrdersComputePerformanceAndNotifyForRetiEnergia.SetValues(configuration.WorkOrdersComputePerformanceAndNotifyForRetiEnergia);
                    BaseRETIESendDeviceDataToRetiEnergia.SetValues(configuration.SendDeviceDataToRetiEnergia);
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

