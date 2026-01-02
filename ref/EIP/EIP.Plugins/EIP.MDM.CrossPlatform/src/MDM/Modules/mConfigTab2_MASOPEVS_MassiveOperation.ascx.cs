using System;
using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.EIP.Model.WebPage;
using Terranova.EIP.Plugin.MDM.App;
using static Terranova.EIP.Plugin.MDM.Abstractions.VirtualServicesKeys;

namespace Terranova.EIP.Plugin.MDM.Modules
{
    [ExcludeFromCodeCoverage]
    public partial class mConfigTab2_MASOPEVS_MassiveOperation : UserControlBase, UserControlVirtualService
    {
        public string VirtualServiceName { get => SwMassiveOperationVirtualServiceConfiguration.ServiceName; }
        public mConfigTab2 ParentControl { get; set; }

        public string Get()
        {
            try
            {
                var context = MdmApplication.Current.ContextFactory.Create(Terranova.EIP.Model.Common.EIPEnvironment.IDNs[0]);
                var configuration = new SwMassiveOperationVirtualServiceConfiguration();
                configuration.ManagePendingRequests = BaseMASOPEManagePendingRequests.GetValues();
                configuration.ProcessDataRequests = BaseMASOPEProcessDataRequests.GetValues();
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
                BaseMASOPEManagePendingRequests.Reset();
                BaseMASOPEProcessDataRequests.Reset();

                var context = MdmApplication.Current.ContextFactory.Create(Terranova.EIP.Model.Common.EIPEnvironment.IDNs[0]);

                var parsed = ParentControl.ParseConfigurationOrDefault<SwMassiveOperationVirtualServiceConfiguration>(configurationAsJson);
                var configuration = parsed.Item1;
                var isDefault = parsed.Item2;
                if (!isDefault)
                {
                    var defaultConf = (SwMassiveOperationVirtualServiceConfiguration)configuration.GetDefault();
                    BaseMASOPEManagePendingRequests.SetConfigureDefault(defaultConf.ManagePendingRequests);
                    BaseMASOPEProcessDataRequests.SetConfigureDefault(defaultConf.ProcessDataRequests);
                }
                if (configuration != null)
                {
                    BaseMASOPEManagePendingRequests.SetValues(configuration.ManagePendingRequests);
                    BaseMASOPEProcessDataRequests.SetValues(configuration.ProcessDataRequests);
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

