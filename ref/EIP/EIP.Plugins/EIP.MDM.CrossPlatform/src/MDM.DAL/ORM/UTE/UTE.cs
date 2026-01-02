using System;
using System.Data;
using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.CrossPlatform.Core.Data;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.LoadProfiles;
using TUFramework.TerranovaORM;

namespace Terranova.EIP.Plugin.MDM.DAL.ORM.UTE
{
    [ExcludeFromCodeCoverage]
    public class UTEKEY : TrnModelKey
    {
        public const string Code = "UTEKEY";

        protected override string GetCode() { return Code; }

        /// <summary>
        /// Company ID
        /// </summary>
        public string IDN { get; set; }

        /// <summary>
        /// Key
        /// </summary>
        public string KUT { get; set; }

        protected override string[] GetKeys()
        {
            return new string[] { KeyToString(IDN), KeyToString(KUT) };
        }

        public override void MapKeys(string[] keys)
        {
            IDN = ToStringKey(keys[0]);
            KUT = ToStringKey(keys[1]);
        }

        public override bool IsValid()
        {
            return IsKeyValid(IDN) && IsKeyValid(KUT);
        }
    }

    [ExcludeFromCodeCoverage]
    public class UTE : UTEKEY, ITrnModel
    {
        /// <summary>
        /// Service Key
        /// </summary>
        public MdmServiceKind KS { get; set; }

        /// <summary>
        /// User code
        /// </summary>
        public string CODUTE { get; set; }

        /// <summary>
        /// User description
        /// </summary>
        [Column(DbType.String)]
        public string DUT { get; set; }

        /// <summary>
        /// Code MPRN or connected REMI, ref key PIM
        /// </summary>
        public string KPP { get; set; }

        /// <summary>
        /// Attachment date
        /// </summary>
        [StringDate(StringDateMode.yyyyMMdd)]
        public DateTime? DTON { get; set; }

        /// <summary>
        /// Date of removal
        /// </summary>
        [StringDate(StringDateMode.yyyyMMdd)]
        public DateTime? DTOF { get; set; }

        /// <summary>
        /// Address and Street
        /// </summary>
        public string IND { get; set; }

        /// <summary>
        /// Street number
        /// </summary>
        public int? NCN { get; set; }

        /// <summary>
        /// Street number extension(A, B, Red, ...)
        /// </summary>
        public string NCA { get; set; }

        /// <summary>
        /// F
        /// </summary>
        public string NSC { get; set; }

        /// <summary>
        /// Floor
        /// </summary>
        public string NPI { get; set; }

        /// <summary>
        /// Intern
        /// </summary>
        public string NIN { get; set; }

        /// <summary>
        /// Geo coord X
        /// </summary>
        public double? POSX { get; set; }

        /// <summary>
        /// Geo coord Y
        /// </summary>
        public double? POSY { get; set; }

        /// <summary>
        /// Geo coord Z
        /// </summary>
        public double? POSZ { get; set; }

        /// <summary>
        /// Datum: W = WGS84, G = Gauss-Boaga, U = WGS84/UTM, E = ETRS89/UTM
        /// </summary>
        public MdmMapDatumKind? TGPS { get; set; }

        /// <summary>
        /// X = not powered in Low Pressure
        /// </summary>
        [StringBool()]
        public bool? XMB { get; set; }

        /// <summary>
        /// Note ubicazione misuratore
        /// </summary>
        public string UBM { get; set; }

        /// <summary>
        /// Accessibility flag
        /// </summary>
        public MdmAccessibilityKind? FAC { get; set; }

        /// <summary>
        /// Notes
        /// </summary>
        public string NTE { get; set; }

        /// <summary>
        /// ref Key CSE
        /// </summary>
        public string KCOM { get; set; }

        /// <summary>
        /// ref Key STE
        /// </summary>
        public string KST { get; set; }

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
        /// (UTE) - date commissioning 2G
        /// </summary>
        [StringDate(StringDateMode.yyyyMMdd)]
        public DateTime? DTPMS { get; set; }

        /// <summary>
        /// Key
        /// </summary>
        public string KUTP { get; set; }

        public override string ToString()
        {
            return new TrnStringBuilder(base.ToString())
                .Add(nameof(KS), KS)
                .Add(nameof(CODUTE), CODUTE);
        }
    }

    [ExcludeFromCodeCoverage]
    public class UTEEx : UTE
    {
        /// <summary>
        /// (NSC + NPI) - Room
        /// </summary>
        public string ROOM { get; set; }

        /// <summary>
        /// (NCN + NCA) - Street number
        /// </summary>
        public string STREET_NUMBER { get; set; }

        /// <summary>
        /// (SINFO) - Company - Description
        /// </summary>
        [Column(DbType.String)]
        public string DNE1 { get; set; }

        /// <summary>
        /// (UTE) - User - MasterCode
        /// </summary>
        public string MASTERCODE { get; set; }

        /// <summary>
        /// (CSE) - Served Municipalities - Description
        /// </summary>
        [Column(DbType.String)]
        public string DCOM { get; set; }

        /// <summary>
        /// (CSE) - Served Municipalities - ???
        /// </summary>
        [Column(DbType.String)]
        public string DREG { get; set; }

        /// <summary>
        /// (CSE) - Served Municipalities - ???
        /// </summary>
        [Column(DbType.String)]
        public string DPRO { get; set; }

        /// <summary>
        /// (CSE) - Served Municipalities - ZIP
        /// </summary>
        [Column(DbType.String)]
        public string ZIP { get; set; }

        /// <summary>
        /// (CSE) - Served Municipalities - 'X' if Electricity Service enabled
        /// </summary>
        public string XKSE { get; set; }

        /// <summary>
        /// (STE) - Streets - Description
        /// </summary>
        [Column(DbType.String)]
        public string DST { get; set; }

        /// <summary>
        /// (STE) - Streets - Fraction / Area / Neighborhood
        /// </summary>
        [Column(DbType.String)]
        public string LOC { get; set; }

        /// <summary>
        /// Funct(CSE.DCOM + STE.DST + UTE.NCN + UTE.NCA) o UTE.IND) -> Address
        /// </summary>
        [Column(DbType.String)]
        public string ADDR { get; set; }

        /// <summary>
        /// (PIM) - Plants - ref Key IMP
        /// </summary>
        public string KIA { get; set; }

        /// <summary>
        /// (PIM) - Plants - Plant startup date
        /// </summary>
        [StringDate(StringDateMode.yyyyMM)]
        public DateTime? AMIN { get; set; }

        /// <summary>
        /// (PIM) - Plants - Plant dismiss date
        /// </summary>
        [StringDate(StringDateMode.yyyyMM)]
        public DateTime? AMEN { get; set; }

        /// <summary>
        /// (IMP) - Plants - Name
        /// </summary>
        [Column(DbType.String)]
        public string DIA { get; set; }

        /// <summary>
        /// (UTC) - Contracts - static data Key
        /// </summary>
        public string KUC { get; set; }

        /// <summary>
        /// (UTC) - Contracts - static data Contract status
        /// </summary>
        public MdmSupplyContractStatusKind? FSV { get; set; }

        private readonly TrnDbDateTime _retiDcon = new TrnDbDateTime(UTC.UTC.DConDCofDateMode);

        /// <summary>
        /// (UTC) - Contracts - static data Date Start
        /// </summary>
        [Column("DCON")]
        public string DCONTextValue
        {
            get => _retiDcon.TextValue;
            set => _retiDcon.TextValue = value;
        }

        [Load(false)]
        public DateTime? DCON
        {
            get => _retiDcon.DateTimeValue;
            set => _retiDcon.DateTimeValue = value;
        }

        private readonly TrnDbDateTime _retiDcof = new TrnDbDateTime(UTC.UTC.DConDCofDateMode);

        /// <summary>
        /// (UTC) - Contracts - static data Date End
        /// </summary>
        [Column("DCOF")]
        public string DCOFTextValue
        {
            get => _retiDcof.TextValue;
            set => _retiDcof.TextValue = value;
        }

        [Load(false)]
        public DateTime? DCOF
        {
            get => _retiDcof.DateTimeValue;
            set => _retiDcof.DateTimeValue = value;
        }

        /// <summary>
        /// (UTV) - Contracts - Key
        /// </summary>
        public string KUV { get; set; }

        /// <summary>
        /// (UTV) - Contracts - Start Date
        /// </summary>
        [StringDate(StringDateMode.yyyyMMdd)]
        public DateTime? DVON { get; set; }

        /// <summary>
        /// (UTV) - Contracts - End Date
        /// </summary>
        [StringDate(StringDateMode.yyyyMMdd)]
        public DateTime? DVOF { get; set; }

        /// <summary>
        /// (UTV) - Contracts - Electricity: Tension type
        /// </summary>
        public MdmPhysicalQuantityRangeKind? TTE { get; set; }

        /// <summary>
        /// Funct(UTV.TTe o UTE.XMB) -> Tension (UTV.TTE) for Electric service or Pressure (UTE.XMB) for Gas service
        /// </summary>
        public MdmPhysicalQuantityRangeKind? TENS_PRES { get; set; }

        /// <summary>
        /// (UTSTA) - User Staus - Start Date
        /// </summary>
        [StringDate(StringDateMode.yyyyMMdd)]
        public DateTime? UTSTA_DTIN { get; set; }

        /// <summary>
        /// (UTSTA) - User Staus - End Date
        /// </summary>
        [StringDate(StringDateMode.yyyyMMdd)]
        public DateTime? UTSTA_DTEN { get; set; }

        /// <summary>
        /// (UTSTA) - User Staus - End Date of previous
        /// </summary>
        [StringDate(StringDateMode.yyyyMMdd)]
        public DateTime? PREVIOUS_DTEN { get; set; }

        /// <summary>
        /// (UTSTA) - User Staus - Flag record's source: Created because the MPRN has been put in Late Payment (M), it has been put in Safety (S))
        /// </summary>
        public MdmSupplyPointStatusKind? FSO { get; set; }

        /// <summary>
        /// (UTSTA) - User Staus - Notes
        /// </summary>
        public string UTSTA_NTE { get; set; }

        /// <summary>
        /// (UTPAR) - Starting Date
        /// </summary>
        [StringDate(StringDateMode.yyyyMMdd)]
        public DateTime UTPAR_DTIN { get; set; }

        /// <summary>
        /// (UTPAR) - Ending Date
        /// </summary>
        [StringDate(StringDateMode.yyyyMMdd)]
        public DateTime UTPAR_DTEN { get; set; }

        /// <summary>
        /// (UTPAR) - Parameter
        /// </summary>
        public string PAR { get; set; }

        /// <summary>
        /// (UTPAR) - User parametrizations (historical) - Note: in this case Billing System
        /// </summary>
        public MdmBillingSystemKind? VAS { get; set; }

        /// <summary>
        /// (UTU) - Final User - Key
        /// </summary>
        public string KUU { get; set; }

        /// <summary>
        /// (UTU) - Final User - key
        /// </summary>
        public string KUF { get; set; }

        /// <summary>
        /// (UTU) - Final User Code
        /// </summary>
        public string CODUU { get; set; }

        /// <summary>
        /// (UTU) - Start Date
        /// </summary>
        [StringDate(StringDateMode.yyyyMMdd)]
        public DateTime? DTIN { get; set; }

        /// <summary>
        /// (UTU) - Start End
        /// </summary>
        [StringDate(StringDateMode.yyyyMMdd)]
        public DateTime? DTEN { get; set; }

        /// <summary>
        /// (UTU) - First name
        /// </summary>
        public string NOM { get; set; }

        /// <summary>
        /// (UTU) - Last name
        /// </summary>
        [Column(DbType.String)]
        public string COG { get; set; }

        /// <summary>
        /// (UTU) - Description
        /// </summary>
        [Column(DbType.String)]
        public string DUU { get; set; }

        /// <summary>
        /// (UTU) - Social Security Number
        /// </summary>
        [Column(DbType.String)]
        public string UCF { get; set; }

        /// <summary>
        /// (UTU) - Phone
        /// </summary>
        public string TEL { get; set; }

        /// <summary>
        /// (UFI) - Final User - Status
        /// </summary>
        public MdmCustomerStatus? FST { get; set; }

        /// <summary>
        /// (UFI) - Final User - Type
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
        public string CUSTOMER_NTE { get; set; }

        /// <summary>
        /// Funct(UFI.FTU + UFI.RAG + UFI.COG + UFI.NOM) -> Final User - Description
        /// </summary>
        [Column(DbType.String)]
        public string DESCR { get; set; }

        /// <summary>
        /// (MMU) - Meter - Key MMU
        /// </summary>
        public string KMU { get; set; }

        /// <summary>
        /// (MMU) - Meter - Key MSE
        /// </summary>
        public string KSE { get; set; }

        /// <summary>
        /// (MMU) - Meter - Date install (yyyyMMdd)
        /// </summary>
        [StringDate(StringDateMode.yyyyMMdd)]
        public DateTime? DMON { get; set; }

        /// <summary>
        /// (MMU) - Meter - Date removal (yyyyMMdd)
        /// </summary>
        [StringDate(StringDateMode.yyyyMMdd)]
        public DateTime? DMOF { get; set; }

        /// <summary>
        /// (MMU) - Meter - Serial
        /// </summary>
        public string CODMSE { get; set; }

        /// <summary>
        /// (MMU) - Meter - Class
        /// </summary>
        public double? CLM { get; set; }

        /// <summary>
        /// (MMU) - Meter - Flow min
        /// </summary>
        public double? POI { get; set; }

        /// <summary>
        /// (MMU) - Meter - Flow max
        /// </summary>
        public double? POM { get; set; }

        /// <summary>
        /// (MMU) - Meter - Number of digits
        /// </summary>
        public int? NCM { get; set; }

        /// <summary>
        /// (MMU) - Meter - Number of decimal digits
        /// </summary>
        public double? NDM { get; set; }

        /// <summary>
        /// (MMU) - Meter - Model
        /// </summary>
        public string MOM { get; set; }

        /// <summary>
        /// (MMU) - Meter - Brand
        /// </summary>
        public string MAM { get; set; }

        /// <summary>
        /// (MMU) - Meter - Telereading start date
        /// </summary>
        [StringDate(StringDateMode.yyyyMMdd)]
        public DateTime? DTL { get; set; }

        /// <summary>
        /// (MMU) - Meter - TAMM Terelereading field
        /// </summary>
        public string IDTLT { get; set; }

        /// <summary>
        /// (MMU) - Meter - Hes Protocol code
        /// </summary>
        public string PRT { get; set; }

        /// <summary>
        /// (XLUT) - Meter - Protocol Description
        /// </summary>
        public string PROTOCOL { get; set; }

        /// <summary>
        /// (MSE) - Meter - ???
        /// </summary>
        public string TYP { get; set; }

        /// <summary>
        ///  (MSE) - Meter - For Gas service only: 'C' = Integrated meter, NULL = mechanical
        /// </summary>
        public string FTYM { get; set; }

        /// <summary>
        /// Funct(MSE.MAM + MSE.MOM) -> Model / Brand
        /// </summary>
        public string BRAND_MODEL { get; set; }

        /// <summary>
        /// (MMS) - Meter periods - Measurement system
        /// </summary>
        //public MdmMeasurementConversionKind? FSL { get; set; }
        public string FSL { get; set; }

        /// <summary>
        /// (MTM) - Key
        /// </summary>
        public string KTM { get; set; }

        /// <summary>
        /// (MTM) - ???
        /// </summary>
        public string TTM { get; set; }

        /// <summary>
        /// (KMTE) - ???
        /// </summary>
        public string CODMTE { get; set; }

        /// <summary>
        /// (M_IDEDC) - Current Firmware version
        /// </summary>
        [Column(DbType.String)]
        public string VF { get; set; }
        /// <summary>
        /// (MMU) - FCM
        /// </summary>
        public MdmCommunicationModeForElectricService? MMU_FCM { get; set; }
        /// <summary>
        /// (PPR) - Flag Type Category
        /// </summary>
        public string FCAT { get; set; }

        /// <summary>
        /// (RUO) - Water Flag Type Category
        /// </summary>
        public string RUTH { get; set; }

        /// <summary>
        /// (RUO) - Gas Flag Type Category
        /// </summary>
        public string RUTG { get; set; }
    }

    #region (Giacomo) do not delete !!! 
    /* public class UTEUTSTA : UTE
    {
        /// <summary>
        /// (UTE) - User - MasterCode
        /// </summary>
        public string MASTERCODE { get; set; }

        /// <summary>
        /// (UTSTA) - User Staus - Flag record's source: Created because the MPRN has been put in Late Payment (M), it has been put in Safety (S))
        /// </summary>
        public MdmSupplyPointStatusKind? FSO { get; set; }
        
        /// <summary>
        /// (UTSTA) - User Staus - Start Date
        /// </summary>
        [StringDate(StringDateMode.yyyyMMdd)]
        public DateTime? DTIN { get; set; }

        /// <summary>
        /// (UTSTA) - User Staus - End Date
        /// </summary>
        [StringDate(StringDateMode.yyyyMMdd)]
        public DateTime? DTEN { get; set; }
        
        /// <summary>
        /// (UTSTA) - User Staus - Notes
        /// </summary>
        public string UTSTA_NTE { get; set; } 
    } */
    #endregion

    [ExcludeFromCodeCoverage]
    public class UTEUTPAR : UTE
    {
        /// <summary>
        /// (UTE) - User - MasterCode
        /// </summary>
        public string MASTERCODE { get; set; }

        /// <summary>
        /// (UTPAR) - Starting Date
        /// </summary>
        [StringDate(StringDateMode.yyyyMMdd)]
        public DateTime DTIN { get; set; }

        /// <summary>
        /// (UTPAR) - Ending Date
        /// </summary>
        [StringDate(StringDateMode.yyyyMMdd)]
        public DateTime DTEN { get; set; }

        /// <summary>
        /// (UTPAR) - Parameter
        /// </summary>
        public string PAR { get; set; }

        /// <summary>
        /// (UTPAR) - Parameter String Value
        /// </summary>
        public string VAS { get; set; }
    }

    [ExcludeFromCodeCoverage]
    public class UTELoadProfileKey : TrnModelKey
    {
        public const string Code = "UTELoadProfileKey";

        protected override string GetCode() { return Code; }

        /// <summary>
        /// Company ID
        /// </summary>
        public string IDN { get; set; }

        /// <summary>
        /// Key
        /// </summary>
        public string KUT { get; set; }

        /// <summary>
        /// (M_ILPQ) - Sampling date (yyyyMMddHHmm)
        /// </summary>
        [StringDate(StringDateMode.yyyyMMddHHmm)]
        public DateTime DTQ { get; set; }

        /// <summary>
        /// M_ILPQ - Load Profile Quarterly type
        /// </summary>
        public string TYPQ { get; set; }

        protected override string[] GetKeys()
        {
            return new string[] { KeyToString(IDN), KeyToString(KUT), KeyToString(DTQ, StringDateMode.yyyyMMdd), KeyToString(TYPQ) };
        }

        public override void MapKeys(string[] keys)
        {
            IDN = ToStringKey(keys[0]);
            KUT = ToStringKey(keys[1]);
            DTQ = ToDateTimeKey(keys[2], StringDateMode.yyyyMMdd);
            TYPQ = ToStringKey(keys[3]);
        }

        public override bool IsValid()
        {
            return IsKeyValid(IDN) && IsKeyValid(KUT) && IsKeyValid(DTQ) && IsKeyValid(TYPQ);
        }
    }

    [ExcludeFromCodeCoverage]
    public class UTELoadProfile : UTE
    {
        /// <summary>
        /// (SINFO) - Description
        /// </summary>
        [Column(DbType.String)]
        public string SINFO_DNE1 { get; set; }

        /// <summary>
        /// (SINFO) - Time zone
        /// </summary>
        public TrnTimeZone? SINFO_TMZ { get; set; }

        /// <summary>
        /// (MSE) - Serial Number
        /// </summary>
        public string MSE_CODMSE { get; set; }

        /// <summary>
        /// (PPR) - Electric Flag Type Category
        /// </summary>
        public string PPR_FCAT { get; set; }

        /// <summary>
        /// (RUO) - Water Flag Type Category
        /// </summary>
        public string RUTH { get; set; }

        /// <summary>
        /// (RUO) - Gas Flag Type Category
        /// </summary>
        public string RUTG { get; set; }

        /// <summary>
        /// (CAL) - Sampling date (yyyyMMdd)
        /// </summary>
        [StringDate(StringDateMode.yyyyMMdd)]
        public DateTime CAL_DTG { get; set; }

        /// <summary>
        /// (M_ILPQ) - Load Profile Quarterly type
        /// </summary>
        public MdmQuarterHourLoadProfileMeasureType M_ILPQ_TYPQ { get; set; }

        /// <summary>
        /// (M_ILPQ) - Aggregated volume (only NOT NULL samples)
        /// </summary>
        public double? M_ILPQ_AVOL { get; set; }

        /// <summary>
        /// (NTOBJ) - Description object
        /// </summary>
        public string NTOBJ_CODOBJ { get; set; }

        /// <summary>
        /// (XLUT) - Protocol
        /// </summary>
        public string XLUT_DL { get; set; }

        /// <summary>
        /// (UTPAR) - Value with APR = 'TRT'
        /// </summary>
        public MdmReadingInterval? UTPAR_TRT_VAS { get; set; }

        /// <summary>
        /// Funct(UTC.IDN + UTC.FSV) -> number of Samples
        /// </summary>
        [StringBool()]
        public bool? ISACTIVE { get; set; }

        /// <summary>
        /// (MMU) - date Programming 2G
        /// </summary>
        [StringDate(StringDateMode.yyyyMMdd)]
        public DateTime? MMU_DTPL2G { get; set; }

        /// <summary>
        /// (MMU) - Primary transformer current turn ratio
        /// </summary>
        public int? MMU_KAPI { get; set; }

        /// <summary>
        /// (MMU) - Secondary transformer current turn ratio
        /// </summary>
        public int? MMU_KASI { get; set; }

        /// <summary>
        /// (MMU) Primary transformer voltage turn ratio
        /// </summary>
        public int? MMU_KVPI { get; set; }

        /// <summary>
        /// (MMU) Secondary transformer voltage turn ratio
        /// </summary>
        public int? MMU_KVSI { get; set; }

        /// <summary>
        /// (UTV) - Electricity: Power (calories for hour of max usage)
        /// </summary>
        public double? UTV_PWR { get; set; }

        /// <summary>
        /// (UTV) - Electricity: Franchise power
        /// </summary>
        public double? UTV_PWF { get; set; }

        /// <summary>
        /// (M_ILPQ) - Receiving date (yyyyMMddHHmm)
        /// </summary>
        [StringDate(StringDateMode.yyyyMMddHHmm)]
        public DateTime? M_ILPQ_DTE { get; set; }

        /// <summary>
        /// (M_IREA) - Receiving date (yyyyMMddHHmm)
        /// </summary>
        [StringDate(StringDateMode.yyyyMMddHHmm)]
        public DateTime? M_IREA_DTE { get; set; }

        /// <summary>
        /// (M_ILPQ) - Number of samples with check fields (CYYXX) in Ok
        /// </summary>
        public int? M_ILPQ_NCO { get; set; }

        /// <summary>
        /// (M_ILPQ) - Number of samples with check fields (CYYXX) in OutageLongerThan1Minute, OutageOfLessThan1Minute
        /// </summary>
        public int? M_ILPQ_NCG { get; set; }

        /// <summary>
        /// (M_ILPQ) - Number of samples with check fields(CYYXX) in OutOfRange, Invalid
        /// </summary>
        public int? M_ILPQ_NCK { get; set; }

        /// <summary>
        /// (M_ILPQ) - Number of samples with NULL or check fields(CYYXX) equal to Null
        /// </summary>
        public int? M_ILPQ_NCE { get; set; }

        /// <summary>
        /// Funct(((M_ILPQ.NCO + M_ILPQ.NCG + M_ILPQ.NCK) * 100) / (M_ILPQ.NCO + M_ILPQ.NCG + M_ILPQ.NCK + M_ILPQ.NCE)) - Progress Percentage
        /// </summary>
        public double? M_ILPQ_PCT { get; set; }

        /// <summary>
        /// (M_ILPQ) - Pre-validation result (O = Ok, K= Ko , P = Partial)
        /// </summary>
        public MdmLoadProfilePrevalidationResult? M_ILPQ_FSTPV { get; set; }
    }

    [ExcludeFromCodeCoverage]
    public class UTELoadProfileVersion : UTE
    {
        /// <summary>
        /// (SINFO) - Description
        /// </summary>
        [Column(DbType.String)]
        public string SINFO_DNE1 { get; set; }

        /// <summary>
        /// (SINFO) - Time zone
        /// </summary>
        public TrnTimeZone? SINFO_TMZ { get; set; }

        /// <summary>
        /// (CAL) - Sampling date (yyyyMMdd)
        /// </summary>
        [StringDate(StringDateMode.yyyyMMdd)]
        public DateTime CAL_DTG { get; set; }

        /// <summary>
        /// (M_ILPQ) - Load Profile Quarterly type
        /// </summary>
        public MdmQuarterHourLoadProfileMeasureType M_ILPQ_TYPQ { get; set; }

        /// <summary>
        /// Funct(M_ILPQ)- Exist Raw
        /// </summary>
        [StringBool()]
        public bool? ERAW { get; set; }

        /// <summary>
        /// (M_ILPDE)- Version
        /// </summary>
        public uint? M_ILPDE_VER { get; set; }
    }

    [ExcludeFromCodeCoverage]
    public class UTELoadProfileRejected : UTE
    {
        /// <summary>
        /// (SINFO) - Description
        /// </summary>
        [Column(DbType.String)]
        public string SINFO_DNE1 { get; set; }

        /// <summary>
        /// (CAL) - Sampling date (yyyyMMdd)
        /// </summary>
        [StringDate(StringDateMode.yyyyMMdd)]
        public DateTime CAL_DTG { get; set; }

        /// <summary>
        /// (MSE) - serial number
        /// </summary>
        public string MSE_CODMSE { get; set; }

        /// <summary>
        /// (M_ILPQR) Aggregated volume (only NOT NULL samples)
        /// </summary>
        public double? M_ILPQR_AVOL { get; set; }

        /// <summary>
        /// (MSE) - meter status
        /// </summary>
        public MdmDeviceStatusKind MSE_FMS { get; set; }

        /// <summary>
        /// size class
        /// </summary>
        public string SIZE_CLASS { get; set; }

        /// <summary>
        /// (M_ILPQR) - Load Profile Rejected source
        /// </summary>
        public MdmExternalDataSource? M_ILPQR_RSRC { get; set; }

        /// <summary>
        /// (M_ILPQR) - Load Profile Rejected quarterly type
        /// </summary>
        public MdmQuarterHourLoadProfileMeasureType M_ILPQR_TYPQ { get; set; }

        /// <summary>
        /// (M_ILPQR) - Load Profile Rejected receiving date
        /// </summary>
        [StringDate(StringDateMode.yyyyMMddHHmm)]
        public DateTime? M_ILPQR_DTE { get; set; }
    }
}