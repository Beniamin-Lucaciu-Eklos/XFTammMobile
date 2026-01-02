using System;
using System.Data;
using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.CrossPlatform.Core.Data;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.SupplyPointConnectedEquipments;
using TUFramework.TerranovaORM;

namespace Terranova.EIP.Plugin.MDM.DAL.ORM.MMC
{
    [ExcludeFromCodeCoverage]
    public class MMCKEY : TrnModelKey
    {
        public const string Code = "MMCKEY";

        protected override string GetCode() { return Code; }

        /// <summary>
        /// Company ID
        /// </summary>
        public string IDN { get; set; }

        /// <summary>
        /// Key
        /// </summary>
        public string KMC { get; set; }

        protected override string[] GetKeys()
        {
            return new string[] { KeyToString(IDN), KeyToString(KMC) };
        }

        public override void MapKeys(string[] keys)
        {
            IDN = ToStringKey(keys[0]);
            KMC = ToStringKey(keys[1]);
        }

        public override bool IsValid()
        {
            return IsKeyValid(IDN) && IsKeyValid(KMC);
        }
    }

    [ExcludeFromCodeCoverage]
    public partial class MMC : MMCKEY, ITrnModel
    {
        public MMC() { }

        public MMC(MSE mse)
        {
            IDN = mse.IDN;
            KSE = mse.KSE;
            CODMMC = mse.CODMSE;
            TYC = SupplyPointConnectedEquipmentV1MappingHelper.MapMdmConnectedEquipmentKind(mse.TYP).Value;
            MOC = mse.MOM;
            MAC = mse.MAM;
            POI = mse.POI;
            POM = mse.POM;
            NCC = mse.NCM;
            TEL = mse.TEL;
            TELD = mse.TELD;
            OPE = mse.OPE;
            PIN = mse.PIN;
            PUK = mse.PUK;
            /* properties not implemented yet :                        
             CAT = mse.CAT;         
             CODMMC2 = mse.CODMSE2;
             AAC= mse.AAM;
             XTM = mse.XTM;
            */
        }

        /// <summary>
        /// ref UTE Key 
        /// </summary>
        public string KUT { get; set; }

        /// <summary>
        /// ref MMU Key 
        /// </summary>
        public string KMU { get; set; }

        /// <summary>
        /// ref MSE Key 
        /// </summary>
        public string KSE { get; set; }

        /// <summary>
        /// Serial
        /// </summary>
        public string CODMMC { get; set; }

        /// <summary>
        /// Model
        /// </summary>
        public string MOC { get; set; }

        /// <summary>
        /// Brand
        /// </summary>
        public string MAC { get; set; }

        /// <summary>
        /// Flow min
        /// </summary>
        public double? POI { get; set; }

        /// <summary>
        /// Flow max
        /// </summary>
        public double? POM { get; set; }

        /// <summary>
        /// type
        /// </summary>
        public MdmConnectedEquipmentKind TYC { get; set; }

        public const StringDateMode DConDCofDateMode = StringDateMode.yyyyMMddHHmm;

        private readonly TrnDbDateTime _retiDcon = new TrnDbDateTime(DConDCofDateMode);

        /// <summary>
        /// Start Date with RETI conventions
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

        private readonly TrnDbDateTime _retiDcof = new TrnDbDateTime(DConDCofDateMode);

        /// <summary>
        /// End Date with RETI conventions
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
        /// Number of digits
        /// </summary>
        public int? NCC { get; set; }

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
    public class MMCEx : MMC
    {
        /// <summary>
        /// (UTE) - User - Code
        /// </summary>
        public string CODUTE { get; set; }

        /// <summary>
        /// (UTE) - User - MasterCode
        /// </summary>
        public string MASTERCODE { get; set; }

        /// <summary>
        /// (MSE) - Devices warehouse - TAMM Terelereading field
        /// </summary>
        public string IDTLT { get; set; }

        /// <summary>
        /// (MSE) - Devices warehouse - Hes Protocol Code
        /// </summary>
        public string PRT { get; set; }

        /// <summary>
        /// (XLUT) - Protocol Description
        /// </summary>
        public string PROTOCOL { get; set; }

        /// <summary>
        /// Funct(MSE.MAM + MSE.MOM) -> Model / Brand
        /// </summary>
        public string BRAND_MODEL { get; set; }

        /// <summary>
        /// (MSE) - Devices warehouse - Service
        /// </summary>
        public MdmServiceKind KS { get; set; }

        /// <summary>
        /// (MSE) - Devices warehouse - Class
        /// </summary>
        public double? CLM { get; set; }

        /// <summary>
        /// (MTM) - Tecnologie di Misura - ???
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
    }
}
