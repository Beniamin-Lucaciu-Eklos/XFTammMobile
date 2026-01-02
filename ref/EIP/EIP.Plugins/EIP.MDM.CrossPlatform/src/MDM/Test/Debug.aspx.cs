using System.Diagnostics.CodeAnalysis;

namespace Terranova.EIP.Plugin.MDM.Test
{
#if !DEBUG
    /// <summary>
    /// Dummy class for publishing, don't use it
    /// </summary>
    public partial class Debug : System.Web.UI.Page
    {
    }
#else
    [ExcludeFromCodeCoverage]
    public partial class Debug : System.Web.UI.Page
    {
        protected void Page_Load(object sender, System.EventArgs e)
        {
#if DEBUG_TEST_FEATURES 
            lblDebugMode.Text = "DEBUG with TEST database";
#else
            lblDebugMode.Text = "DEBUG with EIP connection";
#endif
            lbSwagger.Text = lbSwagger.PostBackUrl = $"{Model.WebApi.WebApiModule.Protocol}://{Model.WebApi.WebApiModule.HostName}:{Model.WebApi.WebApiModule.Port}/swagger";
        }
    }
#endif
}