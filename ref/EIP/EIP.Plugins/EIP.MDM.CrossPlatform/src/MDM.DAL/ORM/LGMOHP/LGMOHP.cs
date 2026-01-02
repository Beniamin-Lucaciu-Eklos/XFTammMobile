using System;
using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions;
using TUFramework.TerranovaORM;

namespace Terranova.EIP.Plugin.MDM.DAL.ORM.LGMOHP
{
    [ExcludeFromCodeCoverage]
    public class LGMOHPKEY : TrnModelKey
    {
        public const string Code = "LGMOHPKEY";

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

        /// <summary>
        /// Index of processing element (row index in case of Csv or Excel)
        /// </summary>
        public int IDR { get; set; }

        protected override string[] GetKeys()
        {
            return new string[] { KeyToString(IDH), KeyToString(KLGN), KeyToString(DTC, StringDateMode.yyyyMMddHHmmss), KeyToString(IDR) };
        }

        public override void MapKeys(string[] keys)
        {
            IDH = ToStringKey(keys[0]);
            KLGN = ToStringKey(keys[1]);
            DTC = ToDateTimeKey(keys[2], StringDateMode.yyyyMMddHHmmss);
            IDR = ToIntKey(keys[3]);
        }

        public override bool IsValid()
        {
            return IsKeyValid(IDH) && IsKeyValid(KLGN) && IsKeyValid(DTC) && IsKeyValid(IDR);
        }
    }

    [ExcludeFromCodeCoverage]
    public class LGMOHP : LGMOHPKEY, ITrnModel
    {
        /// <summary>
        /// Processing element content, JSON format
        /// </summary>
        public string ROW { get; set; }

        /// <summary>
        /// Status: A=Waiting, E=Processed with error, X=Processed with success
        /// </summary>
        public MdmMassiveOperationImportDataFileStatusKind FSL { get; set; }

        /// <summary>
        /// Error Message (if any)
        /// </summary>
        public string ERM { get; set; }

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
                .Add(nameof(FSL), FSL).Add(nameof(ROW), ROW).Add(nameof(ERM), ERM);
        }
    }
}