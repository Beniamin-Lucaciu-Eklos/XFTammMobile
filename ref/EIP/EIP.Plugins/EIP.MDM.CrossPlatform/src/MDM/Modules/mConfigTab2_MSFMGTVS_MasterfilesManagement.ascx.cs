using System;
using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.EIP.Model.WebPage;
using Terranova.EIP.Plugin.MDM.App;
using static Terranova.EIP.Plugin.MDM.Abstractions.VirtualServicesKeys;

namespace Terranova.EIP.Plugin.MDM.Modules
{
    [ExcludeFromCodeCoverage]
    public partial class mConfigTab2_MSFMGTVS_MasterfilesManagement : UserControlBase, UserControlVirtualService
    {
        public string VirtualServiceName { get => MasterfilesManagementVirtualServiceConfiguration.ServiceName; }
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
                var configuration = new MasterfilesManagementVirtualServiceConfiguration();
                configuration.TriggerHesConfiguration = BaseMSFMGTTriggerHesConfiguration.GetValues();

                int tempVal;
                configuration.MasterfileSynchronization = BaseMasterfileSynchronization.GetValues();
                
                configuration.WarehouseDevicesSynchronization_UpdateTresholdInHours = int.TryParse(txtWarehouseDevicesSynchronizationUpdateTresholdInHours.Text, out tempVal) ? tempVal : (int?)null;
                configuration.SupplyPointMeterSynchronization_UpdateTresholdInHours = int.TryParse(txtSupplyPointMeterSynchronizationUpdateTresholdInHours.Text, out tempVal) ? tempVal : (int?)null;
                configuration.SupplyPointSynchronization_UpdateTresholdInHours = int.TryParse(txtSupplyPointSynchronizationUpdateTresholdInHours.Text, out tempVal) ? tempVal : (int?)null;

                configuration.WorkforceSynchronization = BaseMSFMGTWorkforceSynchronization.GetValues();
                configuration.WorkforceSynchronization_UpdateTresholdInHours = int.TryParse(txtWorkforceSynchronizationUpdateTresholdInHours.Text, out tempVal) ? tempVal : (int?)null;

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
                dvMSFMGT.Visible = true;
                BaseMSFMGTTriggerHesConfiguration.Reset();
                BaseMasterfileSynchronization.Reset();
                BaseMSFMGTWorkforceSynchronization.Reset();
                txtWarehouseDevicesSynchronizationUpdateTresholdInHours.Text = lblWarehouseDevicesSynchronizationUpdateTresholdInHours.Text = string.Empty;
                txtSupplyPointMeterSynchronizationUpdateTresholdInHours.Text = lblSupplyPointMeterSynchronizationUpdateTresholdInHours.Text = string.Empty;
                txtSupplyPointSynchronizationUpdateTresholdInHours.Text = lblSupplyPointSynchronizationUpdateTresholdInHours.Text = string.Empty;

                var parsed = ParentControl.ParseConfigurationOrDefault<MasterfilesManagementVirtualServiceConfiguration>(configurationAsJson);
                var configuration = parsed.Item1;
                var isDefault = parsed.Item2;
                if (!isDefault)
                {
                    var defaultConf = (MasterfilesManagementVirtualServiceConfiguration)configuration.GetDefault();
                    BaseMSFMGTTriggerHesConfiguration.SetConfigureDefault(defaultConf.TriggerHesConfiguration);
                    BaseMasterfileSynchronization.SetConfigureDefault(defaultConf.MasterfileSynchronization);                    
                    BaseMSFMGTWorkforceSynchronization.SetConfigureDefault(defaultConf.WorkforceSynchronization);

                    lblSupplyPointSynchronizationUpdateTresholdInHours.Text = " (default: " + defaultConf.SupplyPointSynchronization_UpdateTresholdInHours.ToString() + ")"; ;
                    lblSupplyPointMeterSynchronizationUpdateTresholdInHours.Text = " (default: " + defaultConf.SupplyPointMeterSynchronization_UpdateTresholdInHours.ToString() + ")"; ;
                    lblWarehouseDevicesSynchronizationUpdateTresholdInHours.Text = " (default: " + defaultConf.WarehouseDevicesSynchronization_UpdateTresholdInHours.ToString() + ")"; ;
                    lblWorkforceSynchronizationUpdateTresholdInHours.Text = " (default: " + defaultConf.WorkforceSynchronization_UpdateTresholdInHours.ToString() + ")";
                }
                if (configuration != null)
                {

                    BaseMSFMGTTriggerHesConfiguration.SetValues(configuration.TriggerHesConfiguration);
                    BaseMasterfileSynchronization.SetValues(configuration.MasterfileSynchronization);
                    txtWarehouseDevicesSynchronizationUpdateTresholdInHours.Text = configuration.WarehouseDevicesSynchronization_UpdateTresholdInHours.ToString();                    
                    txtSupplyPointMeterSynchronizationUpdateTresholdInHours.Text = configuration.SupplyPointMeterSynchronization_UpdateTresholdInHours.ToString();
                    txtSupplyPointSynchronizationUpdateTresholdInHours.Text = configuration.SupplyPointSynchronization_UpdateTresholdInHours.ToString();
                    BaseMSFMGTWorkforceSynchronization.SetValues(configuration.WorkforceSynchronization);
                    txtWorkforceSynchronizationUpdateTresholdInHours.Text = configuration.WorkforceSynchronization_UpdateTresholdInHours.ToString();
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

