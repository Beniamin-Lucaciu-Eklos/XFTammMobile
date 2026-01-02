using System;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.EIP.Model.WebPage;
using Terranova.EIP.Plugin.MDM.App;

namespace Terranova.EIP.Plugin.MDM.WebPages
{
    public partial class Configs : UserControlBase
    {
        protected override void OnInit(EventArgs e)
        {
            try
            {
                MdmApplication.EnsureWebPages(this);
                base.OnInit(e);
            }
            catch (Exception ex)
            {
                TrnLogger.Instance.WriteError(ex);
                throw;
            }
        }

        public override void Inizialize()
        {
            try
            {
                cConfig.Inizialize();
            }
            catch (Exception ex)
            {
                TrnLogger.Instance.WriteError(ex);
                throw;
            }
        }
    }
}