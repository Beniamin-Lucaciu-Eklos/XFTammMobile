using System;
using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.EIP.Model.WebPage;
using Terranova.EIP.Plugin.MDM.App;
using static Terranova.EIP.Plugin.MDM.Abstractions.VirtualServicesKeys;

namespace Terranova.EIP.Plugin.MDM.Modules
{
    [ExcludeFromCodeCoverage]
    public partial class mConfigTab2_IBMMFCVS_MasterfilesCommands : UserControlBase, UserControlVirtualService
    {
        public string VirtualServiceName { get => IBMMasterfilesCommandsVirtualServiceConfiguration.ServiceName; }
        public mConfigTab2 ParentControl { get; set; }

        public IBMMasterfilesCommandsVirtualServiceConfiguration CreateServiceConfiguration()
        {
            return new IBMMasterfilesCommandsVirtualServiceConfiguration();
        }

        public string Get()
        {
            try
            {
                var context = MdmApplication.Current.ContextFactory.Create(Terranova.EIP.Model.Common.EIPEnvironment.IDNs[0]);
                var configuration = new IBMMasterfilesCommandsVirtualServiceConfiguration();
                configuration.IBMMasterfileCommands = BaseIBMMFCIBMMasterfilesCommands.GetValues();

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
                dvIBMMFC.Visible = true;
                BaseIBMMFCIBMMasterfilesCommands.Reset();

                var parsed = ParentControl.ParseConfigurationOrDefault<IBMMasterfilesCommandsVirtualServiceConfiguration>(configurationAsJson);
                var configuration = parsed.Item1;
                var isDefault = parsed.Item2;
                if (!isDefault)
                {
                    var defaultConf = (IBMMasterfilesCommandsVirtualServiceConfiguration)configuration.GetDefault();
                    BaseIBMMFCIBMMasterfilesCommands.SetConfigureDefault(defaultConf.IBMMasterfileCommands);
                }
                if (configuration != null)
                {
                    BaseIBMMFCIBMMasterfilesCommands.SetValues(configuration.IBMMasterfileCommands);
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

