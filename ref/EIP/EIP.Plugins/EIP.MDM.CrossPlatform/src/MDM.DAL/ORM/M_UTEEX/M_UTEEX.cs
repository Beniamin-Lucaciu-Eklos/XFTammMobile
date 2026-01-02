using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;

namespace Terranova.EIP.Plugin.MDM.DAL.ORM.M_UTEEX
{
    [ExcludeFromCodeCoverage]
    public class M_UTEEX : Terranova.EIP.Plugin.MDM.DAL.ORM.UTE.UTEKEY, ITrnModel
    {
        /// <summary>
        /// Check values: 
        /// * Supply point code(UTE.CODUTE)
        /// * Street(STE.DST)
        /// * Street number(UTE.NCN) 
        /// * Street number extension(UTE.NCA)
        /// * Municipality(CSE.DCOM)
        /// * PhysicalDeliveryPointsCategory(it depends on the service, PPR.FCAT for electric service)
        /// * Supply Point Group(last open period of UTPAR.VAS where UTPAR.PAR = “GRP”)
        /// </summary>
        public string VCHECK { get; set; }

        /// <summary>
        /// Marker for scheduler processes
        /// </summary>
        public long? PTAG { get; set; }

        /// <summary>
        /// Date last edit (yyyyMMddHHmmss)
        /// </summary>
        public long UPD { get; set; }

        public override string ToString()
        {
            return new TrnStringBuilder(base.ToString())
                .Add(nameof(VCHECK), VCHECK)
                .Add(nameof(PTAG), PTAG)
                .Add(nameof(UPD), UPD);
        }
    }
}