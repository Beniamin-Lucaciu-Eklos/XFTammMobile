using System;
using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions;
using TUFramework.TerranovaORM;

namespace Terranova.EIP.Plugin.MDM.DAL.ORM.M_PROCLOG
{
    [ExcludeFromCodeCoverage]
    public class M_PROCLOGKEY : TrnModelKey
    {
        public const string Code = "M_PROCLOGKEY";

        protected override string GetCode() { return Code; }

        /// <summary>
        /// Company ID
        /// </summary>
        public string IDN { get; set; }

        /// <summary>
        /// Process Key
        /// </summary>
        public string KPROC { get; set; }

        /// <summary>
        /// Micro Phase
        /// </summary>
        public MdmWorkOrderPhaseKind PHS { get; set; }

        /// <summary>
        /// Activity Key (refer to M_PROCD)
        /// </summary>
        public string DKEY { get; set; }

        /// <summary>
        /// Activity Start (format yyyyMMddHHmmss)
        /// </summary>
        [StringDate(StringDateMode.yyyyMMddHHmmss)]
        public DateTime DTS { get; set; }

        protected override string[] GetKeys()
        {
            return new string[]
            {
                KeyToString(IDN), KeyToString(KPROC), KeyEnumToString(PHS), KeyToString(DKEY), KeyToString(DTS, StringDateMode.yyyyMMddHHmmss)
            };
        }

        public override void MapKeys(string[] keys)
        {
            IDN = ToStringKey(keys[0]);
            KPROC = ToStringKey(keys[1]);
            PHS = ToEnumKey<MdmWorkOrderPhaseKind>(keys[2]).Value;
            DKEY = ToStringKey(keys[3]);
            DTS = ToDateTimeKey(keys[4], StringDateMode.yyyyMMddHHmmss);
        }

        public override bool IsValid()
        {
            return IsKeyValid(IDN) && IsKeyValid(KPROC) && IsKeyValid(PHS) && IsKeyValid(DKEY) && IsKeyValid(DTS);
        }
    }

    /// <summary>
    /// Processes: activity log
    /// </summary>
    [ExcludeFromCodeCoverage]
    public class M_PROCLOG : M_PROCLOGKEY, ITrnModel
    {
        /// <summary>
        /// Activity End date (format yyyyMMddHHmmss)
        /// </summary>
        [StringDate(StringDateMode.yyyyMMddHHmmss)]
        public DateTime? DTR { get; set; }

        /// <summary>
        /// Source: R = Reti, E = Generic Erp, M = MDM, W = MDMW, D = MDMM (see <see cref="MdmWorkOrderSoftwareCode>)"/> 
        /// </summary>
        public string SRC { get; set; }

        /// <summary>
        /// Target: R = Reti, E = Generic Erp, M = MDM, H = Hes, W = MDMW, D = MDMM (see <see cref="MdmWorkOrderSoftwareCode>)"/> 
        /// </summary>
        public string TRG { get; set; }

        /// <summary>
        /// Log Status
        /// </summary>
        public MdmWorkOrderActivityOutcome FST { get; set; }

        /// <summary>
        /// Log Status Details (if FST = Ko)
        /// </summary>
        public string FSTD { get; set; }

        /// <summary>
        /// Operator
        /// </summary>
        [StringTruncate(16)]
        public string UCS { get; set; }

        public override string ToString()
        {
            return new TrnStringBuilder(base.ToString())
                .AddIf(() => nameof(DTR), DTR)
                .Add(nameof(SRC), SRC)
                .Add(nameof(TRG), TRG)
                .Add(nameof(FST), FST)
                .Add(nameof(FSTD), FSTD)
                .Add(nameof(UCS), UCS);
        }
    }
}