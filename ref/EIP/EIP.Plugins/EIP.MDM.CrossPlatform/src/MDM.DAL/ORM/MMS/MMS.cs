using System;
using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using TUFramework.TerranovaORM;

namespace Terranova.EIP.Plugin.MDM.DAL.ORM.MMS
{
    [ExcludeFromCodeCoverage]
    public class MMSKEY : TrnModelKey
    {
        public const string Code = "MMSKEY";

        protected override string GetCode() { return Code; }

        /// <summary>
        /// Company ID
        /// </summary>
        public string IDN { get; set; }

        /// <summary>
        /// Key MMS
        /// </summary>
        public string KMS { get; set; }

        protected override string[] GetKeys()
        {
            return new string[] { KeyToString(IDN), KeyToString(KMS) };
        }

        public override void MapKeys(string[] keys)
        {
            IDN = ToStringKey(keys[0]);
            KMS = ToStringKey(keys[1]);
        }

        public override bool IsValid()
        {
            return IsKeyValid(IDN) && IsKeyValid(KMS);
        }
    }

    [ExcludeFromCodeCoverage]
    public class MMS : MMSKEY, ITrnModel
    {
        /// <summary>
        /// Key UTE
        /// </summary>
        public string KUT { get; set; }

        /// <summary>
        /// Key MMU
        /// </summary>
        public string KMU { get; set; }

        /// <summary>
        ///
        /// </summary>
        public string CODMM { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public string CODMM2 { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public string ANFAB { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public string DMI { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public string SIMI { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public string UBMI { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public string FSL { get; set; }

        /// <summary>
        /// 
        /// </summary>
        [StringDate(StringDateMode.yyyyMMddHHmm)]
        public DateTime DTIN { get; set; }

        /// <summary>
        /// 
        /// </summary>
        [StringDate(StringDateMode.yyyyMMddHHmm)]
        public DateTime DTEN { get; set; }

        /// <summary>
        /// Date install (yyyyMMdd)
        /// </summary>
        [StringDate(StringDateMode.yyyyMMdd)]
        public DateTime DMON { get; set; }

        /// <summary>
        /// Date removal (yyyyMMdd)
        /// </summary>
        [StringDate(StringDateMode.yyyyMMdd)]
        public DateTime DMOF { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public string CODPC { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public string CODRR { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public double? CLA { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public double? POMAX { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public double? POMIN { get; set; }

        /// <summary>
        ///
        /// </summary>
        public int? NLE { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public int? NRI { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public int? NUC { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public int? NUS { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public double? LICO { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public double? LIRI { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public double? LIUC { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public double? LIUS { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public double? PERIN { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public double? FON { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public double? CCO { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public double? BAR { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public double? TER { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public double? KP { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public double? PDC { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public string TLE { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public string RIFM { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public string SIG { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public string KLMON { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public string KLMEN { get; set; }

        /// <summary>
        /// 
        /// </summary>
        [StringDate(StringDateMode.yyyyMMdd)]
        public DateTime? DTTL { get; set; }

        /// <summary>
        /// Operator last edit
        /// </summary>
        [StringTruncate(16)]
        public string UPS { get; set; }

        /// <summary>
        /// Date last edit
        /// </summary>
        [StringDate(StringDateMode.yyyyMMddHHmm)]
        public DateTime? UPD { get; set; }

        /// <summary>
        /// 
        /// </summary>
        [StringDate(StringDateMode.yyyyMMddHHmm)]
        public DateTime? UND { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public string NTE { get; set; }
    }
}