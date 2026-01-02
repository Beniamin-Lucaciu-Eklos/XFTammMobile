using System;
using System.Data;
using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions;
using TUFramework.TerranovaORM;

namespace Terranova.EIP.Plugin.MDM.DAL.ORM.LNG
{
    [ExcludeFromCodeCoverage]
    public class LGNKEY : TrnModelKey
    {
        public const string Code = "LGNKEY";

        protected override string GetCode() { return Code; }

        /// <summary>
        /// Company hierarchy ID (Key table SINFOH)
        /// </summary>
        public string IDH { get; set; }

        /// <summary>
        /// Key
        /// </summary>
        public string KLGN { get; set; }

        /// <summary>
        /// Key on EIP.AUTH
        /// </summary>
        public string KAUTH { get; set; }

        protected override string[] GetKeys()
        {
            return new string[] { KeyToString(IDH), KeyToString(KLGN), KeyToString(KAUTH) };
        }

        public override void MapKeys(string[] keys)
        {
            IDH = ToStringKey(keys[0]);
            KLGN = ToStringKey(keys[1]);
            KAUTH = ToStringKey(keys[2]);
        }

        public override bool IsValid()
        {
            return IsKeyValid(IDH) && IsKeyValid(KLGN) && IsKeyValid(KAUTH);
        }
    }

    /// <summary>
    /// Operators (with security)
    /// </summary>
    [ExcludeFromCodeCoverage]
    public class LGN : LGNKEY, ITrnModel
    {
        /// <summary>
        /// First name
        /// </summary>
        public string NOM { get; set; }

        /// <summary>
        /// Last name
        /// </summary>
        public string COG { get; set; }

        /// <summary>
        /// Email
        /// </summary>
        public string EML { get; set; }

        /// <summary>
        /// Username
        /// </summary>
        public string USN { get; set; }

        /// <summary>
        /// Password (encrypted)
        /// </summary>
        public string PSW { get; set; }

        /// <summary>
        /// Last Password used before current
        /// </summary>
        public string PSWP1 { get; set; }

        /// <summary>
        /// Last Password used (2 before current)
        /// </summary>
        public string PSWP2 { get; set; }

        /// <summary>
        /// Last Password used (3 before current)
        /// </summary>
        public string PSWP3 { get; set; }

        /// <summary>
        /// Last Password used (4 before current)
        /// </summary>
        public string PSWP4 { get; set; }

        /// <summary>
        /// Date of last password change
        /// </summary>
        [StringDate(StringDateMode.yyyyMMdd)]
        public DateTime DTLCH { get; set; }

        /// <summary>
        /// Date of expire
        /// </summary>
        [StringDate(StringDateMode.yyyyMMdd)]
        public DateTime DTEXP { get; set; }

        /// <summary>
        /// Status: Y = Enabled, N = Disabled, X = First Access
        /// </summary>
        public TrnUserStatus FST { get; set; }

        /// <summary>
        /// Language: IT = Italian, EN = English, CH = Chinese
        /// </summary>
        public TrnLanguage LNG { get; set; }

        /// <summary>
        /// Date of Last Access
        /// </summary>
        [StringDate(StringDateMode.yyyyMMddHHmmss)]
        public DateTime? DTLA { get; set; }

        /// <summary>
        /// 'X' if user needs to be automatically disabled at expire
        /// </summary>
        [StringBool()]
        public bool FEXP { get; set; }

        /// <summary>
        /// Counter wrong attempts (after 10 consecutive wrong attempts, user needs to be disabled)
        /// </summary>
        public int PSWCNT { get; set; }

        /// <summary>
        /// List of cross company permission enabled, separated by $ character
        /// </summary>
        public string LCPER { get; set; }
    }

    [ExcludeFromCodeCoverage]
    public class LGNEx : LGN
    {
        /// <summary>
        /// Hierarchy description
        /// </summary>
        [Column(DbType.String)]
        public string DHIE { get; set; }

        /// <summary>
        /// CompanyProfile Type: O=Owner, H=CompanyProfile, C=Company
        /// </summary>
        public MdmCompanyProfileKind TYCO { get; set; }

        /// <summary>
        /// Number of companies
        /// </summary>
        public int NCOMP { get; set; }
    }
}