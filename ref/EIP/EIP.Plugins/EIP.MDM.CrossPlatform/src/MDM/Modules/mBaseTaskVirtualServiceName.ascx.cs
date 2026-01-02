using System.Diagnostics.CodeAnalysis;
using Terranova.EIP.Model.WebPage;

namespace Terranova.EIP.Plugin.MDM.Modules
{
    [ExcludeFromCodeCoverage]
    public partial class mBaseTaskVirtualServiceName : UserControlBase
    {
        public string TaskName { get { return lblTitle.Text; } set { lblTitle.Text = value; } }
    }
}