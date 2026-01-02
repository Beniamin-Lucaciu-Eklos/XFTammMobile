using System;
using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.EIP.Model.WebPage;
using Terranova.EIP.Plugin.MDM.App;
using static Terranova.EIP.Plugin.MDM.Abstractions.VirtualServicesKeys;

namespace Terranova.EIP.Plugin.MDM.Modules
{
    [ExcludeFromCodeCoverage]
    public partial class mConfigTab2_TMOBVS_TAMMMobile : UserControlBase, UserControlVirtualService
    {
        public string VirtualServiceName { get => TammMobileVirtualServiceConfiguration.ServiceName; }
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
                var configuration = new TammMobileVirtualServiceConfiguration();
                configuration.LicenseManagement = BaseTMOBLicenseManagement.GetValues();
                configuration.WorkForceOrderWorkflowManagement = BaseTMOBWorkForceOrderWorkflowManagement.GetValues();
                configuration.WorkForceDataReadingOrderWorkflowManagement = BaseWorkForceDataReadingOrderWorkflowManagement.GetValues();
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
                BaseTMOBLicenseManagement.Reset();
                BaseTMOBWorkForceOrderWorkflowManagement.Reset();
                BaseWorkForceDataReadingOrderWorkflowManagement.Reset();

                var parsed = ParentControl.ParseConfigurationOrDefault<TammMobileVirtualServiceConfiguration>(configurationAsJson);
                var configuration = parsed.Item1;
                var isDefault = parsed.Item2;
                if (!isDefault)
                {
                    var defaultConf = (TammMobileVirtualServiceConfiguration)configuration.GetDefault();
                    BaseTMOBLicenseManagement.SetConfigureDefault(defaultConf.LicenseManagement);
                    BaseTMOBWorkForceOrderWorkflowManagement.SetConfigureDefault(defaultConf.WorkForceOrderWorkflowManagement);
                    BaseWorkForceDataReadingOrderWorkflowManagement.SetConfigureDefault(defaultConf.WorkForceDataReadingOrderWorkflowManagement);
                }

                if (configuration != null)
                {
                    BaseTMOBLicenseManagement.SetValues(configuration.LicenseManagement);
                    BaseTMOBWorkForceOrderWorkflowManagement.SetValues(configuration.WorkForceOrderWorkflowManagement);
                    BaseWorkForceDataReadingOrderWorkflowManagement.SetValues(configuration.WorkForceDataReadingOrderWorkflowManagement);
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