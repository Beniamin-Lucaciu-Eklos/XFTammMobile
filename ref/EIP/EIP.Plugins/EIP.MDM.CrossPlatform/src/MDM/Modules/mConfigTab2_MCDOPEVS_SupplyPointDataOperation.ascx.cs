using System;
using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.EIP.Model.WebPage;
using Terranova.EIP.Plugin.MDM.App;
using static Terranova.EIP.Plugin.MDM.Abstractions.VirtualServicesKeys;

namespace Terranova.EIP.Plugin.MDM.Modules
{
    [ExcludeFromCodeCoverage]
    public partial class mConfigTab2_MCDOPEVS_SupplyPointDataOperation : UserControlBase, UserControlVirtualService
    {
        public string VirtualServiceName { get => McdmIntegrationVirtualServiceConfiguration.ServiceName; }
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
                var configuration = new McdmIntegrationVirtualServiceConfiguration();
                configuration.SendQuarterlyHourLoadProfiles = BaseMCDOPESendQuarterlyHourLoadProfiles.GetValues();
                configuration.SendSupplyPointChange = BaseMCDOPESendSupplyPointChange.GetValues();
                configuration.SendToValidationAndReconstructionModule = BaseMCDOPESendReadings.GetValues();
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
                BaseMCDOPESendQuarterlyHourLoadProfiles.Reset();
                BaseMCDOPESendSupplyPointChange.Reset();
                BaseMCDOPESendReadings.Reset();

                var parsed = ParentControl.ParseConfigurationOrDefault<McdmIntegrationVirtualServiceConfiguration>(configurationAsJson);
                var configuration = parsed.Item1;
                var isDefault = parsed.Item2;
                if (!isDefault)
                {
                    var defaultConf = (McdmIntegrationVirtualServiceConfiguration)configuration.GetDefault();
                    BaseMCDOPESendQuarterlyHourLoadProfiles.SetConfigureDefault(defaultConf.SendQuarterlyHourLoadProfiles);
                    BaseMCDOPESendSupplyPointChange.SetConfigureDefault(defaultConf.SendSupplyPointChange);
                    BaseMCDOPESendReadings.SetConfigureDefault(defaultConf.SendToValidationAndReconstructionModule);
                }
                if (configuration != null)
                {
                    BaseMCDOPESendQuarterlyHourLoadProfiles.SetValues(configuration.SendQuarterlyHourLoadProfiles);
                    BaseMCDOPESendSupplyPointChange.SetValues(configuration.SendSupplyPointChange);
                    BaseMCDOPESendReadings.SetValues(configuration.SendToValidationAndReconstructionModule);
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

