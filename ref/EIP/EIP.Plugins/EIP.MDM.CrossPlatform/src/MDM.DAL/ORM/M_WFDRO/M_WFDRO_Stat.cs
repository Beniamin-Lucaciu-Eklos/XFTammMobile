using System.Diagnostics.CodeAnalysis;

namespace Terranova.EIP.Plugin.MDM.DAL.ORM.M_WFDRCAM
{
    /// <summary>
    /// Work Force Data Reading Order statistic
    /// </summary>
    [ExcludeFromCodeCoverage]
    public class M_WFDRO_Stat
    {

        /// <summary>
        /// Company ID
        /// </summary>
        public string IDN { get; set; }
        /// <summary>
        /// Data reading Campaign Key M_WFDRCAM
        /// </summary>
        public string KWFDR { get; set; }

        /// <summary>
        /// Number of Measurement Points
        /// </summary>
        public int NPI { get; set; }

        /// <summary>
        /// Number of Measurement Points acquired with Success (M_WFDRO.FST='O')
        /// </summary>
        public int NFSTO { get; set; }

        /// <summary>
        /// Number of Measurement Points acquired with Error (M_WFDRO.FST='K')
        /// </summary>
        public int NFSTK { get; set; }

        /// <summary>
        /// Number of Measurement Points acquired with Error (M_WFDRO.FST='P')
        /// </summary>
        public int NFSTP { get; set; }

        /// <summary>
        /// Number of Measurement Points Not elaborated (M_WFDRO.FST='N')
        /// </summary>
        public int NFSTN { get; set; }
    }
}