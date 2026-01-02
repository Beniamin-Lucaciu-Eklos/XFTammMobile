using System;
using System.Data;
using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.Tamm.Abstractions.Devices;
using TUFramework.TerranovaORM;

namespace Terranova.EIP.Plugin.MDM.DAL.ORM.M_IUTD
{
    [ExcludeFromCodeCoverage]
    public class M_IUTDKEY : TrnModelKey, ITrnAcquireService<M_IUTDKEY>
    {
        public const string Code = nameof(M_IUTDKEY);


        protected override string GetCode() { return Code; }

        /// <summary>
        /// Company Key
        /// </summary>
        public string IDN { get; set; }

        /// <summary>
        /// Supply point Key
        /// </summary>
        public string KUT { get; set; }

        /// <summary>
        /// Parameter Code, see <see cref="MdmSupplyPointDataCode"/>
        /// </summary>
        public string CODE { get; set; }

        /// <summary>
        /// Sampling timestamp (yyyyMMddHHmmss)
        /// </summary>
        [StringDate(StringDateMode.yyyyMMddHHmmss)]
        public DateTime DTA { get; set; }

        protected override string[] GetKeys()
        {
            return new string[]
            {
                KeyToString(IDN), KeyToString(KUT), KeyToString(DTA, StringDateMode.yyyyMMddHHmmss), KeyToString(CODE)
            };
        }

        public override void MapKeys(string[] keys)
        {
            IDN = ToStringKey(keys[0]);
            KUT = ToStringKey(keys[1]);
            DTA = ToDateTimeKey(keys[2], StringDateMode.yyyyMMddHHmmss);
            CODE = ToStringKey(keys[3]);
        }

        public override bool IsValid()
        {
            return IsKeyValid(IDN) && IsKeyValid(KUT) && IsKeyValid(DTA) && IsKeyValid(CODE);
        }

        public M_IUTDKEY Acquire(M_IUTDKEY other)
        {
            if (other != null && other != this)
            {
                IDN = other.IDN;
                KUT = other.KUT;
                CODE = other.CODE;
                DTA = other.DTA;
            }

            return this;
        }
    }

    [ExcludeFromCodeCoverage]
    public class M_IUTD_UPDATE_INFO : M_IUTDKEY, ITrnAcquireService<M_IUTD_UPDATE_INFO>
    {
        /// <summary>
        /// Device key         
        /// </summary>
        public string KSE { get; set; }

        /// <summary>
        /// Last refresh date (format yyyyMMddHHmmss)          
        /// </summary>
        [StringDate(StringDateMode.yyyyMMddHHmmss)]
        public DateTime DTU { get; set; }

        /// <summary>
        /// Receiving date (yyyyMMddHHmm)
        /// </summary>
        [StringDate(StringDateMode.yyyyMMddHHmm)]
        public DateTime DTE { get; set; }

        /// <summary>
        /// Source ('H' = HES, 'M' = Mobile, 'I' = Imported)
        /// </summary>
        public MdmExternalDataSource RSRC { get; set; }

        /// <summary>
        /// Source Type ('A' = Assumed, 'R' = Read)
        /// </summary>
        public MdmDataSourceKind TSRC { get; set; }


        public M_IUTD_UPDATE_INFO Acquire(M_IUTD_UPDATE_INFO other)
        {
            if (other != null && other != this)
            {
                base.Acquire(other);

                KSE = other.KSE;
                DTU = other.DTU;
                DTE = other.DTE;
                RSRC = other.RSRC;
                TSRC = other.TSRC;
            }

            return this;
        }
    }

    [ExcludeFromCodeCoverage]
    public class M_IUTD : M_IUTD_UPDATE_INFO, ITrnModel
    {
        /// <summary>
        /// Hes–Device Communication Date (Key M_ICOMD)
        /// </summary>
        [StringDate(StringDateMode.yyyyMMddHHmmss)]
        public DateTime? DTC { get; set; }

        /// <summary>
        /// Data category
        /// </summary>
        public MdmSupplyPointDataCategory CAT { get; set; }

        /// <summary>
        /// (Raw) Value
        /// </summary>
        [Column(DbType.String)]
        public string VAL { get; set; }

        /// <summary>
        /// Notification Date to MCDM (format yyyyMMddHHmmss)
        /// </summary>
        [StringDate(StringDateMode.yyyyMMddHHmmss)]
        public DateTime? DSENTE { get; set; }

        /// <summary>
        /// Marking timestamp (format yyMMddHHmmssfff)
        /// </summary>
        public Int64 PTAG { get; set; }

        public override string ToString()
        {
            return new TrnStringBuilder(base.ToString());
        }

    }
}