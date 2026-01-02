using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Text;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.EIP.Model.WebPage;

namespace Terranova.EIP.Plugin.MDM.Modules
{
    [ExcludeFromCodeCoverage]
    public partial class mConfig : UserControlBase
    {
        public override void Inizialize()
        {
            try
            {
                ucService.Inizialize();
                ucPlugins.Inizialize();
                ucEipAuth.Inizialize();
                try
                {
                    ucDiagnosticsTraces.Inizialize();
                }
                catch
                {
                    tabAnagrafica.ActiveTabIndex = 3;
                }
                ucDiagnosticsMetrics.Inizialize();
            }
            catch (Exception ex)
            {
                TrnLogger.Instance.WriteError(ex);
                throw;
            }
            //finally
            //{
            //    SafeLogPageInitInfo();
            //}
        }

        protected void Page_Load(object sender, EventArgs e)
        {
        }

        // Used to analyse an error in EIP console found only in Edyna Prod when loading the MDM settings page
        //private void SafeLogPageInitInfo()
        //{
        //    try
        //    {
        //        Dictionary<string, Type> DelegateTypes =
        //        typeof(Func<>)
        //        .Assembly
        //        .GetTypes()
        //        .Concat(
        //            typeof(Func<,,,,,,,,,,,,,,,,>)
        //            .Assembly
        //            .GetTypes()
        //        )
        //        .Where(t => t.Name.StartsWith("Func`") || t.Name.StartsWith("Action`"))
        //        .Distinct()
        //        .ToDictionary(t => t.Name);

        //        //var json = DelegateTypes.SerializeAsJson(TrnJsonSettings.Legacy);
        //        //TrnLogger.Instance.WriteInfo($"DelegateTypes: {json}");

        //        var sb = new StringBuilder();
        //        foreach (var key in DelegateTypes.Keys)
        //        {
        //            sb.Append($"{key}: {DelegateTypes[key].Name}\n");
        //        }
        //        TrnLogger.Instance.WriteInfo($"DelegateTypes: {sb.ToString()}");
        //    }
        //    catch (Exception ex)
        //    {
        //        TrnLogger.Instance.WriteError(ex, "Cannot write page initialization info");
        //    }
        //}
    }
}