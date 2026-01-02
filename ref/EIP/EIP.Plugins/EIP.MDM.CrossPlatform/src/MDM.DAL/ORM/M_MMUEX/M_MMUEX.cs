using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.DAL.ORM.MMU;

namespace Terranova.EIP.Plugin.MDM.DAL.ORM.M_MMUEX
{
    [ExcludeFromCodeCoverage]
    public class M_MMUEX : MMUKEY, ITrnModel
    {
        /// <summary>
        /// Check values: 
        /// * Installation date(DMON)
        /// * Removal date(DMOF)
        /// * Ip Address(for point-to-point) (IPA)
        /// * Ip Port(for EE devices) (IPP)
        /// * Phone(primary) (TEL)
        /// * Phone(fax / other) (TELD)
        /// * Communication Mode(FCM)
        /// * Physical address (INDFIS)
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