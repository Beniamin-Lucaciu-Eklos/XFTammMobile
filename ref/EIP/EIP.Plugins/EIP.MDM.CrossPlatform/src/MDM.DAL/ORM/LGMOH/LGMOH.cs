using System;
using System.Data;
using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.WebApi;
using Terranova.WebApi.IO;
using TUFramework.TerranovaORM;

namespace Terranova.EIP.Plugin.MDM.DAL.ORM.LGMOH
{
    [ExcludeFromCodeCoverage]
    public class LGMOHKEY : TrnModelKey
    {
        public const string Code = "LGMOHKEY";

        protected override string GetCode() { return Code; }

        /// <summary>
        /// Hierarchy ID
        /// </summary>
        public string IDH { get; set; }

        /// <summary>
        /// Key Table LGN
        /// </summary>
        public string KLGN { get; set; }

        /// <summary>
        /// Creation date (yyyyMMddHHmmss)
        /// </summary>
        [StringDate(StringDateMode.yyyyMMddHHmmss)]
        public DateTime DTC { get; set; }

        protected override string[] GetKeys()
        {
            return new string[] { KeyToString(IDH), KeyToString(KLGN), KeyToString(DTC, StringDateMode.yyyyMMddHHmmss) };
        }

        public override void MapKeys(string[] keys)
        {
            IDH = ToStringKey(keys[0]);
            KLGN = ToStringKey(keys[1]);
            DTC = ToDateTimeKey(keys[2], StringDateMode.yyyyMMddHHmmss);
        }

        public override bool IsValid()
        {
            return IsKeyValid(IDH) && IsKeyValid(KLGN) && IsKeyValid(DTC);
        }
    }

    [ExcludeFromCodeCoverage]
    public class LGMOH : LGMOHKEY, ITrnModel
    {
        //[Load(false)]
        public string KAUTH { get; set; }

        /// <summary>
        /// Company ID
        /// </summary>
        public string IDN { get; set; }

        /// <summary>
        /// Operator ID
        /// </summary>
        public string KOP { get; set; }

        /// <summary>
        /// Environment
        /// </summary>
        public MdmEnvironmentKind? ENV { get; set; }

        /// <summary>
        /// Plugin Code
        /// </summary>
        public string PLG { get; set; }

        /// <summary>
        /// Service
        /// </summary>
        public MdmServiceKind? KS { get; set; }

        /// <summary>
        /// Language: IT = Italian, EN = English, CH = Chinese
        /// </summary>
        public TrnLanguage LNG { get; set; }

        /// <summary>
        /// Massive Operation Data Type
        /// </summary>
        public string MODT { get; set; }

        /// <summary>
        /// Operation (E=Export, I=Import)
        /// </summary>
        public TrnOperationKind ACTT { get; set; }

        /// <summary>
        /// Target (D=Download, M=mail, I=Saving new rows, U=Updating rows)
        /// </summary>
        public TrnOperationTarget TRGT { get; set; }

        /// <summary>
        /// Status (X: processed, A: Waiting)
        /// </summary>
        public TrnOperationStatus FSL { get; set; }

        /// <summary>
        /// Search criteria, JSON format
        /// </summary>
        [Column(DbType.String)]
        public string FILTERS { get; set; }

        /// <summary>
        /// Massive operation behavior and characteristics, JSON format
        /// </summary>
        public string SETTINGS { get; set; }

        /// <summary>
        /// Massive operation entities, JSON format
        /// </summary>
        public string ENTITIES { get; set; }

        /// <summary>
        /// Filename
        /// </summary>
        public string NOM { get; set; }

        /// <summary>
        /// Format: kind of file, see <see cref="TrnWebApiFileKind"/>
        /// </summary>
        public TrnWebApiFileKind FMT { get; set; }

        /// <summary>
        /// Email
        /// </summary>
        public string EML { get; set; }

        /// <summary>
        /// Error code
        /// </summary>
        public string ERC { get; set; }

        /// <summary>
        /// ErrorMessage
        /// </summary>
        public string ERM { get; set; }

        /// <summary>
        /// Elapsed Time
        /// </summary>
        public int? ELP { get; set; }

        /// <summary>
        /// Total Number Row
        /// </summary>
        public int? NROW { get; set; }

        /// <summary>
        /// Number Row Processed
        /// </summary>
        public int? NROWE { get; set; }

        /// <summary>
        /// Operator last edit
        /// </summary>
        [StringTruncate(16)]
        public string UPS { get; set; }

        /// <summary>
        /// Date last edit (yyyyMMddHHmm)
        /// </summary>
        [StringDate(StringDateMode.yyyyMMddHHmm)]
        public DateTime? UPD { get; set; }

        public override string ToString()
        {
            return new TrnStringBuilder(base.ToString())
                .Add(nameof(MODT), MODT)
                .Add(nameof(KOP), KOP);
        }
    }
}