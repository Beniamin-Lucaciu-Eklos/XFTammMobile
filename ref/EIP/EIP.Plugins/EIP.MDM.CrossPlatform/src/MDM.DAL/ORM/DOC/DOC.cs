using System;
using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.WebApi.IO;
using TUFramework.TerranovaORM;

namespace Terranova.EIP.Plugin.MDM.DAL.ORM.DOC
{
    [ExcludeFromCodeCoverage]
    public class DOCKEY : TrnModelKey
    {
        public const string Code = "DOCKEY";

        protected override string GetCode() { return Code; }

        /// <summary>
        /// Company ID
        /// </summary>
        public string IDN { get; set; }

        /// <summary>
        /// Key
        /// </summary>
        public string KDO { get; set; }

        protected override string[] GetKeys()
        {
            return new string[] { KeyToString(IDN), KeyToString(KDO) };
        }

        public override void MapKeys(string[] keys)
        {
            IDN = ToStringKey(keys[0]);
            KDO = ToStringKey(keys[1]);
        }

        public override bool IsValid()
        {
            return IsKeyValid(IDN) && IsKeyValid(KDO);
        }
    }

    [ExcludeFromCodeCoverage]
    public class DOC : DOCKEY, ITrnModel
    {
        /// <summary>
        /// File content (binary data)
        /// </summary>
        public byte[] DAT { get; set; }

        /// <summary>
        /// Reference
        /// </summary>
        public DocReferenceKind REF { get; set; }

        /// <summary>
        /// Reference Key
        /// </summary>
        public string KRE { get; set; }

        public string SER { get; set; }

        public string SUB { get; set; }

        public string MES { get; set; }

        /// <summary>
        /// File type (extension) (TODO(Gabriele): to be mapped to REPR's DocFileTypes enum?)
        /// </summary>
        public TrnWebApiFileKind? TYP { get; set; }

        /// <summary>
        /// Title
        /// </summary>
        public string TIT { get; set; }

        /// <summary>
        /// Filename with no path
        /// </summary>
        public string FIL { get; set; }

        /// <summary>
        /// Status
        /// </summary>
        public DocStatusKind FST { get; set; }

        /// <summary>
        /// Publish date
        /// </summary>
        [StringDate(StringDateMode.yyyyMMdd)]
        public DateTime? PUB { get; set; }

        /// <summary>
        /// Key OPE
        /// </summary>
        public string KOP { get; set; }

        public string KACCNT { get; set; }

        /// <summary>
        /// 'X' = visible on sales agents Web Portal
        /// </summary>
        [StringBool()]
        public bool XVWA { get; set; }

        /// <summary>
        /// 'X' = visible on final customers Web Portal
        /// </summary>
        [StringBool()]
        public bool XVWC { get; set; }

        /// <summary>
        /// 'X' = visible on "Sportello" [TO BE TRANSLATED]
        /// </summary>
        [StringBool()]
        public bool XVSP { get; set; }

        /// <summary>
        /// 'X' = to be sent as an email attachment to final customer, NULL otherwise
        /// </summary>
        [StringBool()]
        public bool XVMC { get; set; }

        /// <summary>
        /// Reference to external documentation repository (e.g. EIP WS GUID Varchar(36))
        /// </summary>
        public string CODDOC { get; set; }

        /// <summary>
        /// Protocol number
        /// </summary>
        public string PRT { get; set; }

        /// <summary>
        /// Protocol date (yyyyMMdd)
        /// </summary>
        [StringDate(StringDateMode.yyyyMMdd)]
        public DateTime? DTPR { get; set; }
    }
}
