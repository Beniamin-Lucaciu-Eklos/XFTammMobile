using System;
using Terranova.EIP.Model.WebPage;
using Terranova.EIP.Multiprocess.DependencyInjection;
using Unity;

namespace Terranova.EIP.Plugin.MDM.Test
{
    /// <summary>
    /// Dummy class for publishing, don't use it
    /// </summary>
    [System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
    public partial class Index : PageBase
    {
        public override bool IsTest { get { return true; } }
        public override OperatorTest OperatorTestInfo { get { return new OperatorTest(1, "Example", 1, "Amministratore", "tws", "tws99999"); } }

        protected override void Page_Init(object sender, EventArgs e)
        {
            SetPathAttachHandler("~/Test/Attachment.ashx");
            base.Page_Init(sender, e);
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                Configs1.Inizialize();
            }
        }
    }
}