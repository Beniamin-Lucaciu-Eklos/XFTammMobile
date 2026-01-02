using System;
using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.EIP.Model.WebPage;
using Terranova.EIP.Plugin.MDM.App;
using static Terranova.EIP.Plugin.MDM.Abstractions.VirtualServicesKeys;

namespace Terranova.EIP.Plugin.MDM.Modules
{
    [ExcludeFromCodeCoverage]
    public partial class mConfigTab2_ATLMFCVS_MasterfilesCommands : UserControlBase, UserControlVirtualService
    {
        public string VirtualServiceName { get => AtlMasterfilesCommandsVirtualServiceConfiguration.ServiceName; }
        public mConfigTab2 ParentControl { get; set; }

        public AtlMasterfilesCommandsVirtualServiceConfiguration CreateServiceConfiguration()
        {
            return new AtlMasterfilesCommandsVirtualServiceConfiguration();
        }

        public string Get()
        {
            try
            {
                var context = MdmApplication.Current.ContextFactory.Create(Terranova.EIP.Model.Common.EIPEnvironment.IDNs[0]);
                var configuration = new AtlMasterfilesCommandsVirtualServiceConfiguration();
                configuration.AtlMasterfileCommands = BaseATLMFCAtlanticaMastefilesCommands.GetValues();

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
                dvATLMFC.Visible = true;
                BaseATLMFCAtlanticaMastefilesCommands.Reset();

                var parsed = ParentControl.ParseConfigurationOrDefault<AtlMasterfilesCommandsVirtualServiceConfiguration>(configurationAsJson);
                var configuration = parsed.Item1;
                var isDefault = parsed.Item2;
                if (!isDefault)
                {
                    var defaultConf = (AtlMasterfilesCommandsVirtualServiceConfiguration)configuration.GetDefault();
                    BaseATLMFCAtlanticaMastefilesCommands.SetConfigureDefault(defaultConf.AtlMasterfileCommands);
                }
                if (configuration != null)
                {
                    BaseATLMFCAtlanticaMastefilesCommands.SetValues(configuration.AtlMasterfileCommands);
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

