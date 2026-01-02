using System.Collections.Generic;
using System.Reflection;
using Terranova.CrossPlatform.Core.Abstractions;

namespace TypeScriptGenerator
{
    internal class Program
    {
        private static void Main(string[] args)
        {
            WebApiContracts parse = new WebApiContracts();

            List<PluginOperation> plugins = new List<PluginOperation>();

            plugins.Add(new PluginOperation()
            {
                Dependencies = new List<TrnDtoMarkerTarget>() { TrnDtoMarkerTarget.Core },
                ExternalName = "@trn/mdm",
                PluginName = TrnDtoMarkerTarget.MdmPlugin
            });

            plugins.Add(new PluginOperation()
            {
                Dependencies = new List<TrnDtoMarkerTarget>() { TrnDtoMarkerTarget.Core, TrnDtoMarkerTarget.MdmPlugin },
                ExternalName = "@trn/sf",
                PluginName = TrnDtoMarkerTarget.SfPlugin
            });

            string absolutePath = @"C:\Export\Typescriptgenerator";

            List<System.Reflection.Assembly> assemblies = new List<System.Reflection.Assembly>();

            assemblies.Add(Assembly.Load(typeof(Terranova.CrossPlatform.Core.Abstractions.IAssemblyMarker).Assembly.FullName));
            assemblies.Add(Assembly.Load(typeof(Terranova.Tamm.Abstractions.MdmTariffDay).Assembly.FullName));
            assemblies.Add(Assembly.Load(typeof(Terranova.CrossPlatform.Core.Data.IAssemblyMarker).Assembly.FullName));
            assemblies.Add(Assembly.Load(typeof(Terranova.CrossPlatform.Core.IAssemblyMarker).Assembly.FullName));
            assemblies.Add(Assembly.Load(typeof(Terranova.WebApi.IAssemblyMarker).Assembly.FullName));
            assemblies.Add(Assembly.Load(typeof(Terranova.EIP.Plugin.MDM.Integration.Common.Abstractions.IAssemblyMarker).Assembly.FullName));
            assemblies.Add(Assembly.Load(typeof(Terranova.EIP.Plugin.MDM.Integration.Erp.Abstractions.IAssemblyMarker).Assembly.FullName));
            assemblies.Add(Assembly.Load(typeof(Terranova.EIP.Plugin.MDM.Integration.TammMobile.Abstractions.IAssemblyMarker).Assembly.FullName));
            assemblies.Add(Assembly.Load(typeof(Terranova.EIP.Plugin.MDM.Abstractions.IAssemblyMarker).Assembly.FullName));


            parse.Start(absolutePath, assemblies, plugins);

            var yaml = new YamlConverter();
            yaml.ReadJaml(absolutePath);
        }
    }
}