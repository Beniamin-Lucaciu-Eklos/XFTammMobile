using System;
using System.Data;
using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions;
using TUFramework.TerranovaORM;

namespace Terranova.EIP.Plugin.MDM.DAL.ORM
{
    [ExcludeFromCodeCoverage]
    public class UFIKEY : TrnModelKey
    {
        public const string Code = "UFIKEY";

        protected override string GetCode() { return Code; }

        /// <summary>
        /// Company ID
        /// </summary>
        public string IDN { get; set; }

        /// <summary>
        /// Key
        /// </summary>
        public string KUF { get; set; }

        protected override string[] GetKeys()
        {
            return new string[] { KeyToString(IDN), KeyToString(KUF) };
        }

        public override void MapKeys(string[] keys)
        {
            IDN = ToStringKey(keys[0]);
            KUF = ToStringKey(keys[1]);
        }

        public override bool IsValid()
        {
            return IsKeyValid(IDN) && IsKeyValid(KUF);
        }
    }

    [ExcludeFromCodeCoverage]
    public class UFI : UFIKEY, ITrnModel
    {
        /// <summary>
        /// Code
        /// </summary>
        public string CODUFI { get; set; }

        /// <summary>
        /// Business Name if Company or FirstName + LastName if PrivateCitizen
        /// </summary>
        public string RAG { get; set; }

        /// <summary>
        /// First Name
        /// </summary>
        public string NOM { get; set; }

        /// <summary>
        /// Last name
        /// </summary>
        public string COG { get; set; }

        /// <summary>
        /// VAT code if Company or Tax code if PrivateCitizen
        /// </summary>
        public string CF { get; set; }

        /// <summary>
        /// Status flag
        /// </summary>
        public MdmCustomerStatus? FST { get; set; }

        /// <summary>
        /// Company or PrivateCitizen
        /// </summary>
        public MdmCustomerKind? FTU { get; set; }

        /// <summary>
        /// Registration Date
        /// </summary>
        [StringDate(StringDateMode.yyyyMMdd)]
        public DateTime? DTIN { get; set; }

        /// <summary>
        /// Phone number
        /// </summary>
        public string TEL { get; set; }

        /// <summary>
        /// Email
        /// </summary>
        public string EML { get; set; }

        /// <summary>
        /// Note
        /// </summary>
        public string NTE { get; set; }
    }

    [ExcludeFromCodeCoverage]
    public class UFIEx : UFI
    {
        /// <summary>
        /// Company - Description
        /// </summary>
        [Column(DbType.String)]
        public string DNE1 { get; set; }

        /// <summary>
        /// Funct(UFI.FTU + UFI.RAG + UFI.COG + UFI.NOM) -> Final User - Description
        /// </summary>
        public string DESCR { get; set; }
    }
}
