using System;
using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.EIP.Model.WebPage;
using Terranova.EIP.Plugin.MDM.App;
using static Terranova.EIP.Plugin.MDM.Abstractions.VirtualServicesKeys;

namespace Terranova.EIP.Plugin.MDM.Modules
{
    [ExcludeFromCodeCoverage]
    public partial class mConfigTab2_ZECMFCVS_MasterfilesCommands : UserControlBase, UserControlVirtualService
    {
        public string VirtualServiceName { get => ZecMasterfilesCommandsVirtualServiceConfiguration.ServiceName; }
        public mConfigTab2 ParentControl { get; set; }

        public ZecMasterfilesCommandsVirtualServiceConfiguration CreateServiceConfiguration()
        {
            return new ZecMasterfilesCommandsVirtualServiceConfiguration();
        }

        public string Get()
        {
            try
            {
                var context = MdmApplication.Current.ContextFactory.Create(Terranova.EIP.Model.Common.EIPEnvironment.IDNs[0]);
                var configuration = new ZecMasterfilesCommandsVirtualServiceConfiguration();
                configuration.ZecMasterfileCommands = BaseZECMFCZeccaMastefilesCommands.GetValues();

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
                dvZECMFC.Visible = true;
                BaseZECMFCZeccaMastefilesCommands.Reset();

                var parsed = ParentControl.ParseConfigurationOrDefault<ZecMasterfilesCommandsVirtualServiceConfiguration>(configurationAsJson);
                var configuration = parsed.Item1;
                var isDefault = parsed.Item2;
                if (!isDefault)
                {
                    var defaultConf = (ZecMasterfilesCommandsVirtualServiceConfiguration)configuration.GetDefault();
                    BaseZECMFCZeccaMastefilesCommands.SetConfigureDefault(defaultConf.ZecMasterfileCommands);
                }
                if (configuration != null)
                {
                    BaseZECMFCZeccaMastefilesCommands.SetValues(configuration.ZecMasterfileCommands);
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

