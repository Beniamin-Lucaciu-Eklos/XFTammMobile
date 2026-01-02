using System;
using System.Data;
using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.CrossPlatform.Core.Data;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.HesPlugins;
using Terranova.EIP.Plugin.MDM.DAL.ORM.MMC;
using TUFramework.TerranovaORM;

namespace Terranova.EIP.Plugin.MDM.DAL.ORM
{
    [ExcludeFromCodeCoverage]
    public class MSEKEY : TrnModelKey
    {
        public const string Code = "MSEKEY";

        protected override string GetCode() { return Code; }

        /// <summary>
        /// Company ID
        /// </summary>
        public string IDN { get; set; }

        /// <summary>
        /// Key
        /// </summary>
        public string KSE { get; set; }

        protected override string[] GetKeys()
        {
            return new string[] { KeyToString(IDN), KeyToString(KSE) };
        }

        public override void MapKeys(string[] keys)
        {
            IDN = ToStringKey(keys[0]);
            KSE = ToStringKey(keys[1]);
        }

        public override bool IsValid()
        {
            return IsKeyValid(IDN) && IsKeyValid(KSE);
        }
    }

    [ExcludeFromCodeCoverage]
    public class MSE : MSEKEY, ITrnModel
    {
        /// <summary>
        /// Service Key: G = Gas, E = Electricity, H = Water, T = Heating, etc.
        /// </summary>
        public MdmServiceKind KS { get; set; }

        /// <summary>
        /// Serial
        /// </summary>
        public string CODMSE { get; set; }

        /// <summary>
        /// ???
        /// </summary>
        public string TYP { get; set; }

        /// <summary>
        /// For Gas service only: 'C' = Integrated meter, NULL = mechanical
        /// </summary>
        public string FTYM { get; set; }

        /// <summary>
        /// Meter status
        /// </summary>
        public MdmDeviceStatusKind FMS { get; set; }

        /// <summary>
        /// Model
        /// </summary>
        public string MOM { get; set; }

        /// <summary>
        /// Brand
        /// </summary>
        public string MAM { get; set; }

        /// <summary>
        /// Class
        /// </summary>
        public double? CLM { get; set; }

        /// <summary>
        /// Flow min
        /// </summary>
        public double? POI { get; set; }

        /// <summary>
        /// Flow max
        /// </summary>
        public double? POM { get; set; }

        /// <summary>
        /// Number of digits
        /// </summary>
        public int? NCM { get; set; }

        /// <summary>
        /// Number of decimal digits
        /// </summary>
        public double? NDM { get; set; }

        /// <summary>
        /// Protocol
        /// </summary>
        public string PRT { get; set; }

        /// <summary>
        /// Telephone Number (primary)
        /// </summary>
        public string TEL { get; set; }

        /// <summary>
        /// Telephone Number (fax / other)
        /// </summary>
        public string TELD { get; set; }

        /// <summary>
        /// Phone Provider
        /// </summary>
        public string OPE { get; set; }

        /// <summary>
        /// PIN
        /// </summary>
        public string PIN { get; set; }

        /// <summary>
        /// PUK
        /// </summary>
        public string PUK { get; set; }

        /// <summary>
        /// TAMM Telereading field
        /// </summary>
        public string IDTLT { get; set; }

        /// <summary>
        /// Key ref MTM
        /// </summary>
        public string KTM { get; set; }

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

        public override string ToString()
        {
            return new TrnStringBuilder(base.ToString())
                .Add(nameof(KS), KS)
                .Add(nameof(CODMSE), CODMSE)
                .Add(nameof(IDTLT), IDTLT)
                .Add(nameof(PRT), PRT);
        }
    }

    [ExcludeFromCodeCoverage]
    public class MSEEx : MSE, ITrnModel
    {
        /// <summary>
        /// City
        /// </summary>
        [Column(DbType.String)]
        public string DCOM { get; set; }

        /// <summary>
        /// Province
        /// </summary>
        [Column(DbType.String)]
        public string DPRO { get; set; }

        // -------------------------------------
        /// <summary>
        /// (SINFO) - Company - Distributor Code
        /// </summary>
        public string DISCO { get; set; }

        /// <summary>
        /// (SINFO) - Company - Description
        /// </summary>
        [Column(DbType.String)]
        public string DNE1 { get; set; }

        /// <summary>
        /// (XLUT) - Protocol Description
        /// </summary>
        public string PROTOCOL { get; set; }

        /// <summary>
        /// (UTE) - User - ref Key
        /// </summary>
        public string KUT { get; set; }

        /// <summary>
        /// (UTE) - User - Code
        /// </summary>
        public string CODUTE { get; set; }

        /// <summary>
        /// (UTE) - User - MasterCode
        /// </summary>
        public string MASTERCODE { get; set; }

        /// <summary>
        /// Funct(MSE.MAM + MSE.MOM) -> Model / Brand
        /// </summary>
        public string BRAND_MODEL { get; set; }

        /// <summary>
        /// (MMU) - key
        /// </summary>
        public string KMU { get; set; }

        /// <summary>
        /// (MMU) - Date install (yyyyMMdd)
        /// </summary>
        [StringDate(StringDateMode.yyyyMMdd)]
        public DateTime DMON { get; set; }

        /// <summary>
        /// (MMU) - Date removal (yyyyMMdd)
        /// </summary>
        [StringDate(StringDateMode.yyyyMMdd)]
        public DateTime DMOF { get; set; }

        /// <summary>
        /// (MMU) - Telereading start date
        /// </summary>
        [StringDate(StringDateMode.yyyyMMdd)]
        public DateTime? DTL { get; set; }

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
        /// (MMC) - Device associated - possible key 
        /// </summary>
        public string KMC { get; set; }

        private readonly TrnDbDateTime _retiDcon = new TrnDbDateTime(MMC.MMC.DConDCofDateMode);

        /// <summary>
        /// Start Date with RETI conventions
        /// (MMC) - Device associated - Date installation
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

        private readonly TrnDbDateTime _retiDcof = new TrnDbDateTime(MMC.MMC.DConDCofDateMode);

        /// <summary>
        /// End Date with RETI conventions
        /// (MMC) - Device associated - Date removal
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
        /// (MSE) - SIM associated - possible key 
        /// </summary>
        public string SIM_KSE { get; set; }

        /// <summary>
        /// (MMC) - SIM associated - possible key 
        /// </summary>
        public string SIM_KMC { get; set; }

        /// <summary>
        /// (MSE o MMC) - SIM associated - Serial Number
        /// </summary>
        public string SIM_CODMSE { get; set; }

        /// <summary>
        /// (MSE o MMC) - SIM associated - Voice phone number
        /// </summary>
        public string SIM_TEL { get; set; }

        /// <summary>
        /// (MSE o MMC) - SIM associated - Data phone number
        /// </summary>
        public string SIM_TELD { get; set; }

        /// <summary>
        /// (MSE o MMC) - SIM associated - Phone Provider
        /// </summary>
        public string SIM_OPE { get; set; }

        /// <summary>
        /// TMZ - Timezone
        /// </summary>
        public TrnTimeZone? TMZ { get; set; }

        /// <summary>
        /// OFG - Hour of end gas day
        /// </summary>
        public uint? OFG { get; set; }

        /// <summary>
        /// (M_PLG) - Key
        /// </summary>
        public string KPL { get; set; }

        /// <summary>
        /// (M_PLG) - Description
        /// </summary>
        public string DPL { get; set; }

        /// <summary>
        /// (M_PLG) - Internal code for SAC
        /// </summary>
        public string URL { get; set; }

        /// <summary>
        /// (M_PLG) - TYP
        /// </summary>
        public MdmHesPluginKind? PLUGIN_TYP { get; set; }

        /// <summary>
        /// (MMU) - FCM
        /// </summary>
        public MdmCommunicationModeForElectricService? MMU_FCM { get; set; }

        /// <summary>
        /// (MMU) - IPA
        /// </summary>
        public string MMU_IPA { get; set; }

        /// <summary>
        /// (MMU) - IPP
        /// </summary>
        public string MMU_IPP { get; set; }

        [StringBool()]
        /// <summary>
        /// (M_MSEEX) - NCLK
        /// </summary>
        public bool M_MSEEX_NCLK { get; set; }
    }
}