using System;
using System.Data;
using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions;
using TUFramework.TerranovaORM;

namespace Terranova.EIP.Plugin.MDM.DAL.ORM.UTU
{
    [ExcludeFromCodeCoverage]
    public class UTUKEY : TrnModelKey
    {
        public const string Code = "UTUKEY";

        protected override string GetCode() { return Code; }

        /// <summary>
        /// Company ID
        /// </summary>
        public string IDN { get; set; }

        /// <summary>
        /// Key
        /// </summary>
        public string KUU { get; set; }

        protected override string[] GetKeys()
        {
            return new string[] { KeyToString(IDN), KeyToString(KUU) };
        }

        public override void MapKeys(string[] keys)
        {
            IDN = ToStringKey(keys[0]);
            KUU = ToStringKey(keys[1]);
        }

        public override bool IsValid()
        {
            return IsKeyValid(IDN) && IsKeyValid(KUU);
        }
    }

    [ExcludeFromCodeCoverage]
    public class UTU : UTUKEY, ITrnModel
    {
        public UTU() { }

        public UTU(UFI ufi)
        {
            IDN = ufi.IDN;
            KUF = ufi.KUF;
            CODUU = ufi.CODUFI;
            DUU = ufi.RAG;
            NOM = ufi.NOM;
            COG = ufi.COG;
            TEL = ufi.TEL;
            UCF = ufi.CF;
            /* properties not implemented yet : 
            UPI = ufi.PIVA;
            */
        }

        /// <summary>
        /// User - Key
        /// </summary>
        public string KUT { get; set; }

        /// <summary>
        /// Final User - key
        /// </summary>
        public string KUF { get; set; }

        /// <summary>
        /// Final User Code
        /// </summary>
        public string CODUU { get; set; }

        /// <summary>
        /// Start Date
        /// </summary>
        [StringDate(StringDateMode.yyyyMMdd)]
        public DateTime DTIN { get; set; }

        /// <summary>
        /// Start End
        /// </summary>
        [StringDate(StringDateMode.yyyyMMdd)]
        public DateTime DTEN { get; set; }

        /// <summary>
        /// First name
        /// </summary>
        [Column(DbType.String)]
        public string NOM { get; set; }

        /// <summary>
        /// Last name
        /// </summary>
        [Column(DbType.String)]
        public string COG { get; set; }

        /// <summary>
        /// Description
        /// </summary>
        [Column(DbType.String)]
        public string DUU { get; set; }

        /// <summary>
        /// Social Security Number
        /// </summary>
        [Column(DbType.String)]
        public string UCF { get; set; }

        /// <summary>
        /// Phone
        /// </summary>
        public string TEL { get; set; }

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
    }

    [ExcludeFromCodeCoverage]
    public class UTUEx : UTU
    {
        /// <summary>
        /// Company - Description
        /// </summary>
        [Column(DbType.String)]
        public string DNE1 { get; set; }

        /// <summary>
        /// (UFI) - Final User - Status
        /// </summary>
        public MdmCustomerStatus? FST { get; set; }

        /// <summary>
        /// (UFI) - Final User- Type
        /// </summary>
        public MdmCustomerKind? FTU { get; set; }

        /// <summary>
        /// (UFI) - Final User - Date start
        /// </summary>
        [StringDate(StringDateMode.yyyyMMdd)]
        public DateTime? REGISTER_DATE { get; set; }

        /// <summary>
        /// (UFI) - Final User - Email
        /// </summary>
        public string EML { get; set; }

        /// <summary>
        /// (UFI) - Final User - Note
        /// </summary>
        public string NTE { get; set; }

        /// <summary>
        /// Funct(UFI.FTU + UFI.RAG + UFI.COG + UFI.NOM) -> Final User - Description
        /// </summary>
        [Column(DbType.String)]
        public string DESCR { get; set; }

        /// <summary>
        /// (UTE) - User - Code
        /// </summary>
        public string CODUTE { get; set; }

        /// <summary>
        /// (UTE) - User - MasterCode
        /// </summary>
        public string MASTERCODE { get; set; }
    }
}
