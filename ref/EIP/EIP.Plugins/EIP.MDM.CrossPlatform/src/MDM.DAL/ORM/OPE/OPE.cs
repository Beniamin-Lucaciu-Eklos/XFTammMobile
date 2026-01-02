using System;
using System.Data;
using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using TUFramework.TerranovaORM;

namespace Terranova.EIP.Plugin.MDM.DAL.ORM.OPE
{
    [ExcludeFromCodeCoverage]
    public class OPEKEY : TrnModelKey
    {
        public const string Code = "OPEKEY";

        protected override string GetCode() { return Code; }

        /// <summary>
        /// Company ID
        /// </summary>
        public string IDN { get; set; }

        /// <summary>
        /// Key
        /// </summary>
        public string KOP { get; set; }

        protected override string[] GetKeys()
        {
            return new string[] { KeyToString(IDN), KeyToString(KOP) };
        }

        public override void MapKeys(string[] keys)
        {
            IDN = ToStringKey(keys[0]);
            KOP = ToStringKey(keys[1]);
        }

        public override bool IsValid()
        {
            return IsKeyValid(IDN) && IsKeyValid(KOP);
        }
    }

    /// <summary>
    /// Operators
    /// </summary>
    [ExcludeFromCodeCoverage]
    public class OPE : OPEKEY, ITrnModel
    {
        /// <summary>
        /// Code
        /// </summary>
        public string CODOP { get; set; }

        /// <summary>
        /// Description (NOM + COG or Company name)
        /// </summary>
        public string DOP { get; set; }

        /// <summary>
        /// Telephone
        /// </summary>
        public string TEL { get; set; }

        /// <summary>
        /// Username
        /// </summary>
        public string USN { get; set; }

        /// <summary>
        /// Password
        /// </summary>
        public string PSW { get; set; }

        /// <summary>
        /// Email
        /// </summary>
        public string EML { get; set; }

        /// <summary>
        /// Date of expire
        /// </summary>
        [StringDate(StringDateMode.yyyyMMdd)]
        public DateTime DTPSW { get; set; }

        /// <summary>
        /// Language: Italian, English, Chinese, etc.
        /// </summary>
        public TrnLanguage LNG { get; set; }

        /// <summary>
        /// Status: Enabled, Disabled (not managed)
        /// </summary>
        public string FST { get; set; }

        /// <summary>
        /// List of services enabled for Smart Metering, separated by $ character: 
        /// G = Gas, E = Electricity, H = Water, T = Heating
        /// </summary>
        public string LKS { get; set; }

        /// <summary>
        /// Profile key: 
        /// '#0' = None, '#1' = Complete, '#2' = Read-only, other from OPC.KOC
        /// </summary>
        public string KOC { get; set; }

        /// <summary>
        /// List of User Code (UTE.CODUTE) related to operator, single or list with ';' used as a separator
        /// </summary>
        public string PDRFINAL { get; set; }

        /// <summary>
        /// List of services enabled for Smart Grid, separated by $ character:
        /// G = Gas, H = Water, A = All
        /// </summary>
        public string LKSSG { get; set; }

        /// <summary>
        /// List of services enabled for Smart Things, separated by $ character:
        /// R = Noise, M = PM10 , U = Radiations, V = Environment
        /// </summary>
        public string LKSST { get; set; }

        /// <summary>
        /// List of services enabled for Smart Lighting, separated by $ character: 
        /// E = Electricity
        /// </summary>
        public string LKSSL { get; set; }

        /// <summary>
        /// List of services enabled for Smart Network, separated by $ character:
        /// Z = MHz_169 , Y = Power Line , X = Point To Point
        /// </summary>
        public string LKSSN { get; set; }

        /// <summary>
        /// Profile key for Web Platform, from OPC.KOC
        /// </summary>
        public string KOCW { get; set; }

        /// <summary>
        /// Fax
        /// </summary>
        public string FAX { get; set; }

        /// <summary>
        /// Address
        /// </summary>
        public string IND { get; set; }

        /// <summary>
        /// Zip Code
        /// </summary>
        public string CAP { get; set; }

        /// <summary>
        /// City
        /// </summary>
        public string CIT { get; set; }

        /// <summary>
        /// Province
        /// </summary>
        public string PRO { get; set; }

        /// <summary>
        /// Nationality
        /// </summary>
        public string NAZ { get; set; }

        /*
         * TO BE ADDED ...
        */
        /*
        KACC varchar(4),				--KACC of the verified: FORN.KFO with FFO = 'A'
	    FGS varchar(1),					--'X' if U.O.assigner, NULL otherwise
        KGE varchar(2),					--Key table GEA
        XGE varchar(1),					--Constrained geographic area
        KUN varchar(2),					--Territorial Unit
        XUN varchar(1),					--Constrained Territorial Unit
        KOW varchar(2),					--not used
        XOS varchar(1),					--'X' if customer service operator, NULL otherwise
        KCOC varchar(2),				--KCOC: key of table CMOPC
        FCH varchar(1),				    --Flag call-center operator
	    KSOG varchar(6),				--Key table AASOG
        KFO varchar(3),					--Key table FORN
        XATE char(1),					--'X' if operator is enabled to receive communications from ATEA
        KFOP varchar(3), 				--KEY responsible First Responder
	    -- *** START RETIAMM ***
        KCLIE varchar(6),				--Key table CLIE
        */
    }

    [ExcludeFromCodeCoverage]
    public class OPEEx : OPE
    {
        [Column(DbType.String)]
        public string DNE1 { get; set; }

        [Column(DbType.String)]
        public string DOC { get; set; }

        public TrnApplicationKind APPN { get; set; }
    }
}