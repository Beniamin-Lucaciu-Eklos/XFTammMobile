using System;
using System.Data;
using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.HesPlugins;
using TUFramework.TerranovaORM;

namespace Terranova.EIP.Plugin.MDM.DAL.ORM.M_FRMW
{
    [ExcludeFromCodeCoverage]
    public class M_FRMWKEY : TrnModelKey
    {
        public const string Code = "M_FRMWKEY";

        protected override string GetCode() { return Code; }

        /// <summary>
        /// Company ID
        /// </summary>
        public string IDN { get; set; }

        /// <summary>
        /// File Name
        /// </summary>
        public string FLN { get; set; }

        protected override string[] GetKeys()
        {
            return new string[]
            {
                KeyToString(IDN), KeyToString(FLN)
            };
        }

        public override void MapKeys(string[] keys)
        {
            IDN = ToStringKey(keys[0]);
            FLN = ToStringKey(keys[1]);
        }

        public override bool IsValid()
        {
            return IsKeyValid(IDN) && IsKeyValid(FLN);
        }
    }

    [ExcludeFromCodeCoverage]
    public class M_FRMW_ALIGN_INFO : M_FRMWKEY
    {
        /// <summary>
        /// Last date alignment with all HES
        /// </summary>
        [StringDate(StringDateMode.yyyyMMddHHmmss)]
        public DateTime? UHD { get; set; }
    }

    [ExcludeFromCodeCoverage]
    public class M_FRMW : M_FRMWKEY
    {
        /// <summary>
        /// Firmware ID
        /// </summary>
        public string IDFW { get; set; }

        /// <summary>
        /// Description
        /// </summary>
        [Column(DbType.String)]
        public string DES { get; set; }

        /// <summary>
        /// Status ('I' = Initial, 'A' = Active, 'R' = Removed)
        /// </summary>
        public MdmDeviceFirmwareStatus FST { get; set; }

        /// <summary>
        /// Protocol (DL della XLUT)
        /// </summary>
        public string PRT { get; set; }

        /// <summary>
        /// Specialized info (JSON format)
        /// </summary>
        public string INFO { get; set; }

        /// <summary>
        /// File content (binary data)
        /// </summary>
        public byte[] DAT { get; set; }

        /// <summary>
        /// Creation date
        /// </summary>
        [StringDate(StringDateMode.yyyyMMddHHmmss)]
        public DateTime UCD { get; set; }

        /// <summary>
        /// Last Editing Operator
        /// </summary>
        [StringTruncate(16)]
        public string UPS { get; set; }

        /// <summary>
        /// Last Update Date
        /// </summary>
        [StringDate(StringDateMode.yyyyMMddHHmmss)]
        public DateTime? UPD { get; set; }

        /// <summary>
        /// Last date alignment with all HES
        /// </summary>
        [StringDate(StringDateMode.yyyyMMddHHmmss)]
        public DateTime? UHD { get; set; }

        /// <summary>
        /// Flag to Update ('X' = need align on Hes)
        /// </summary>
        [StringBool()]
        public bool FHD { get; set; }

        /// <summary>
        /// Processing tag (format yyyyMMddHHmmssfff)
        /// </summary>
        [StringDate(StringDateMode.yyyyMMddHHmmssfff)]
        public DateTime? PTAG { get; set; }
    }

    [ExcludeFromCodeCoverage]
    public class M_FRMWEx : M_FRMW
    {
        /// <summary>
        /// (XLUT) - List of Service (eg: GEH)
        /// </summary>
        public string LKS { get; set; }

        /// <summary>
        /// (SINFO) - Company - Description
        /// </summary>
        [Column(DbType.String)]
        public string DNE1 { get; set; }
    }

    [ExcludeFromCodeCoverage]
    public class M_FRMWPlugin : M_FRMWEx
    {
        /// <summary>
        /// (SINFO) - External Company ID
        /// </summary>
        public string DISCO { get; set; }

        /// <summary>
        /// (M_PLG) - Key PLG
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
        public MdmHesPluginKind TYP { get; set; }
    }
}
