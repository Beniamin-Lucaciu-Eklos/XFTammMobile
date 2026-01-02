using SimpleOrm;
using System.Diagnostics.CodeAnalysis;
using Terranova.EIP.Plugin.MDM.Abstractions;

namespace Terranova.EIP.Plugin.MDM.DAL.ORM.M_UTEEX
{
    [ExcludeFromCodeCoverage]
    public class M_UTEEX_UTE : M_UTEEX
    {

        /// <summary>
        /// removed Ute
        /// </summary>
        [StringBool]
        public bool IsDeleted { get; set; }

        /// <summary>
        /// Service Key
        /// </summary>
        public MdmServiceKind KS { get; set; }

        /// <summary>
        /// User code
        /// </summary>
        public string CODUTE { get; set; }

        /// <summary>
        /// Street 
        /// </summary>
        public string DST { get; set; }

        /// <summary>
        /// Street number
        /// </summary>
        public int? NCN { get; set; }

        /// <summary>
        /// Street number extension
        /// </summary>
        public string NCA { get; set; }        

        /// <summary>
        /// Municipality 
        /// </summary>
        public string DCOM { get; set; }

        /// <summary>
        /// (PPR) - Electric Flag Type Category
        /// </summary>
        public string PPR_FCAT { get; set; }

        /// <summary>
        /// (RUO) - Water Flag Type Category
        /// </summary>
        public string RUTH { get; set; }

        /// <summary>
        /// (RUO) - Gas Flag Type Category
        /// </summary>
        public string RUTG { get; set; }

        /// <summary>
        /// Supply Point Group 
        /// </summary>
        public string UTPAR_VAS { get; set; }

        /// <summary>
        /// Clear code from NTOBJ
        /// </summary>
        public string NTOBJ_CODOBJ { get; set; }
    }
}
