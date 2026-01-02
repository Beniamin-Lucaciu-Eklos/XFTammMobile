using System;
using System.Data;
using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions;
using TUFramework.TerranovaORM;

namespace Terranova.EIP.Plugin.MDM.DAL.ORM.MMU
{
    [ExcludeFromCodeCoverage]
    public class MMUKEY : TrnModelKey
    {
        public const string Code = "MMUKEY";

        protected override string GetCode() { return Code; }

        /// <summary>
        /// Company ID
        /// </summary>
        public string IDN { get; set; }

        /// <summary>
        /// Key MMU
        /// </summary>
        public string KMU { get; set; }

        protected override string[] GetKeys()
        {
            return new string[] { KeyToString(IDN), KeyToString(KMU) };
        }

        public override void MapKeys(string[] keys)
        {
            IDN = ToStringKey(keys[0]);
            KMU = ToStringKey(keys[1]);
        }

        public override bool IsValid()
        {
            return IsKeyValid(IDN) && IsKeyValid(KMU);
        }
    }

    [ExcludeFromCodeCoverage]
    public class MMU : MMUKEY, ITrnModel
    {
        /// <summary>
        /// Key UTE
        /// </summary>
        public string KUT { get; set; }

        /// <summary>
        /// Key MSE
        /// </summary>
        public string KSE { get; set; }

        /// <summary>
        /// Date install (yyyyMMdd)
        /// </summary>
        [StringDate(StringDateMode.yyyyMMdd)]
        public DateTime DMON { get; set; }

        /// <summary>
        /// Date removal (yyyyMMdd)
        /// </summary>
        [StringDate(StringDateMode.yyyyMMdd)]
        public DateTime DMOF { get; set; }

        /// <summary>
        /// Serial
        /// </summary>
        public string CODMSE { get; set; }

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
        /// TAMM Terelereading field
        /// </summary>
        public string IDTLT { get; set; }

        /// <summary>
        /// Hes Protocol code
        /// </summary>
        public string PRT { get; set; }

        /// <summary>
        /// Model
        /// </summary>
        public string MOM { get; set; }

        /// <summary>
        /// Brand
        /// </summary>
        public string MAM { get; set; }

        /// <summary>
        /// Telereading start date
        /// </summary>
        [StringDate(StringDateMode.yyyyMMdd)]
        public DateTime? DTL { get; set; }

        /// <summary>
        /// For Gas service only: 'C' = Integrated meter, NULL = mechanical
        /// </summary>
        public string FTYM { get; set; }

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
        /// Meter status
        /// </summary>
        public MdmDeviceStatusKind FMS { get; set; }

        /// <summary>
        /// Key ref MTM
        /// </summary>
        public string KTM { get; set; }

        /// <summary>
        /// Commnication mode
        /// </summary>
        public MdmCommunicationModeForElectricService? FCM { get; set; }

        /// <summary>
        /// Ip Port
        /// </summary>
        public string IPP { get; set; }

        /// <summary>
        /// Ip Address
        /// </summary>
        public string IPA { get; set; }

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
        /// Physical address (ID multidrop GME)
        /// </summary>
        public int? INDFIS { get; set; }

        public MMU() { }

        public MMU(MSE mse)
        {
            IDN = mse.IDN;
            KSE = mse.KSE;
            CODMSE = mse.CODMSE;
            FMS = mse.FMS;
            KTM = mse.KTM;
            MOM = mse.MOM;
            MAM = mse.MAM;
            CLM = mse.CLM;
            POI = mse.POI;
            POM = mse.POM;
            NCM = mse.NCM;
            NDM = mse.NDM;
            PRT = mse.PRT;
            TEL = mse.TEL;
            TELD = mse.TELD;
            OPE = mse.OPE;
            FTYM = mse.FTYM;
            IDTLT = mse.IDTLT;
            /* properties not implemented yet : 
            CODMSE2 = mse.CODMSE2,
            AAM = mse.AAM,
            LIM = mse.LIM,
            NCC = mse.NCC,
            DCC = mse.DCC,
            ECC = mse.ECC,                
            ITE = mse.ITE, 
            XTM = mse.XTM,
            */
        }
    }

    [ExcludeFromCodeCoverage]
    public class MMUEx : MMU
    {
        /// <summary>
        /// (XLUT) - Protocol Description
        /// </summary>
        public string PROTOCOL { get; set; }

        /// <summary>
        /// (UTE) - User - Code
        /// </summary>
        public string CODUTE { get; set; }

        /// <summary>
        /// (UTE) - User - MasterCode
        /// </summary>
        public string MASTERCODE { get; set; }

        /// <summary>
        /// (UTE) - User - Accessibility flag
        /// </summary>
        public MdmAccessibilityKind? FAC { get; set; }

        /// <summary>
        /// (UTE) - User - Note ubicazione misuratore
        /// </summary>
        public string UBM { get; set; }

        /// <summary>
        /// (UTE) - User - Service Key
        /// </summary>
        public MdmServiceKind KS { get; set; }

        /// <summary>
        /// (M_IDEDC) - Current Firmware version
        /// </summary>
        [Column(DbType.String)]
        public string VF { get; set; }

        /// <summary>
        /// (MSE) - ???
        /// </summary>
        public string TYP { get; set; }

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
        /// (MTM) - ??? 
        /// </summary>
        public string TTM { get; set; }

        /// <summary>
        /// (KMTE) - ???
        /// </summary>
        public string CODMTE { get; set; }
    }

    [ExcludeFromCodeCoverage]
    public class MMUInstallation
    {
        /// <summary>
        /// Company ID
        /// </summary>
        public string IDN { get; set; }

        /// <summary>
        /// Key MSE
        /// </summary>
        public string KSE { get; set; }

        /// <summary>
        /// Date install (yyyyMMdd)
        /// </summary>
        [StringDate(StringDateMode.yyyyMMdd)]
        public DateTime DMON { get; set; }

        /// <summary>
        /// Date removal (yyyyMMdd)
        /// </summary>
        [StringDate(StringDateMode.yyyyMMdd)]
        public DateTime DMOF { get; set; }
    }
}