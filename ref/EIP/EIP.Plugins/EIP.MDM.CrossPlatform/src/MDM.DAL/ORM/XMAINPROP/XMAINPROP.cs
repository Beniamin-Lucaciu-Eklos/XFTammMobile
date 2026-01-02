using System.Diagnostics.CodeAnalysis;

namespace Terranova.EIP.Plugin.MDM.DAL.ORM.XMAINPROP
{
    /// <summary>
    /// Software versioning
    /// </summary>
    [ExcludeFromCodeCoverage]
    public class XMAINPROP
    {
        /// <summary>
        /// Software Module
        /// </summary>
        public string PARAM { get; set; }

        /// <summary>
        /// Software Version
        /// </summary>
        public string VALPARAM { get; set; }

        /// <summary>
        /// Software Description
        /// </summary>
        public string DPARAM { get; set; }
    }
}