using System;
using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.EIP.Model.WebPage;
using Terranova.EIP.Plugin.MDM.App;
using static Terranova.EIP.Plugin.MDM.Abstractions.VirtualServicesKeys;

namespace Terranova.EIP.Plugin.MDM.Modules
{
    [ExcludeFromCodeCoverage]
    public partial class mConfigTab2_HESMGTVS_TerranovaHesSACIntegration : UserControlBase, UserControlVirtualService
    {
        public string VirtualServiceName { get => TerranovaHesIntegrationVirtualServiceConfiguration.ServiceName; }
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
                var configuration = new TerranovaHesIntegrationVirtualServiceConfiguration();
                configuration.MasterfilesCreateAndUpdate = BaseHESMGTMasterfilesCreateAndUpdate.GetValues();
                configuration.SendCommands = BaseHESMGTSendCommands.GetValues();
                configuration.FirmwareAlignment = BaseHESMGTFirmwareAlignOnHes.GetValues();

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
                BaseHESMGTMasterfilesCreateAndUpdate.Reset();
                BaseHESMGTSendCommands.Reset();
                BaseHESMGTFirmwareAlignOnHes.Reset();

                var parsed = ParentControl.ParseConfigurationOrDefault<TerranovaHesIntegrationVirtualServiceConfiguration>(configurationAsJson);
                var configuration = parsed.Item1;
                var isDefault = parsed.Item2;
                if (!isDefault)
                {
                    var defaultConf = (TerranovaHesIntegrationVirtualServiceConfiguration)configuration.GetDefault();
                    BaseHESMGTMasterfilesCreateAndUpdate.SetConfigureDefault(defaultConf.MasterfilesCreateAndUpdate);
                    BaseHESMGTSendCommands.SetConfigureDefault(defaultConf.SendCommands);
                    BaseHESMGTFirmwareAlignOnHes.SetConfigureDefault(defaultConf.FirmwareAlignment);
                }
                if (configuration != null)
                {
                    var defaultConfiguration = configuration.GetDefault();
                    BaseHESMGTMasterfilesCreateAndUpdate.SetValues(configuration.MasterfilesCreateAndUpdate);
                    BaseHESMGTSendCommands.SetValues(configuration.SendCommands);
                    BaseHESMGTFirmwareAlignOnHes.SetValues(configuration.FirmwareAlignment);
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

