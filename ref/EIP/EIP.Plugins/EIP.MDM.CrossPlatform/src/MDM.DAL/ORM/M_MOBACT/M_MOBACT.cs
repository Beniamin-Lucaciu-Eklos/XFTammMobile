using System;
using System.Data;
using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.TammMobile;
using TUFramework.TerranovaORM;

namespace Terranova.EIP.Plugin.MDM.DAL.ORM.M_MOBACT
{
    [ExcludeFromCodeCoverage]
    public class M_MOBACTKEY : TrnModelKey
    {
        public const string Code = "M_MOBACTKEY";

        protected override string GetCode() { return Code; }

        /// <summary>
        /// Company ID
        /// </summary>
        public string IDN { get; set; }

        /// <summary>
        /// Device ID
        /// </summary>
        public string DEVICEID { get; set; }


        protected override string[] GetKeys()
        {
            return new string[] { KeyToString(IDN), KeyToString(DEVICEID) };
        }

        public override void MapKeys(string[] keys)
        {
            IDN = ToStringKey(keys[0]);
            DEVICEID = ToStringKey(keys[1]);
        }

        public override bool IsValid()
        {
            return IsKeyValid(IDN) && IsKeyValid(DEVICEID);
        }
    }

    [ExcludeFromCodeCoverage]
    public class M_MOBACT : M_MOBACTKEY, ITrnModel
    {
        /// <summary>
        /// License status
        /// </summary>
        public TammMobileLicenseStatus FST { get; set; }

        /// <summary>
        /// Version
        /// </summary>
        public string APPV { get; set; }

        /// <summary>
        /// Platform
        /// </summary>
        public TammMobilePlatform PLATFORM { get; set; }

        /// <summary>
        /// Description
        /// </summary>
        [Column(DbType.String)]
        public string DES { get; set; }

        /// <summary>
        /// Activation Id
        /// </summary>
        public string ACTID { get; set; }

        /// <summary>
        /// Expiration Date (yyyyMMdd)
        /// </summary>
        [StringDate(StringDateMode.yyyyMMdd)]
        public DateTime? DTEX { get; set; }

        /// <summary>
        /// Note
        /// </summary>
        [Column(DbType.String)]
        public string NTE { get; set; }

        /// <summary>
        /// Registration Timestamp
        /// </summary>
        [StringDate(StringDateMode.yyyyMMddHHmmss)]
        public DateTime URD { get; set; }

        /// <summary>
        /// Last change Timestamp
        /// </summary>
        [StringDate(StringDateMode.yyyyMMddHHmmss)]
        public DateTime UPD { get; set; }

        /// <summary>
        /// Last change operator
        /// </summary>
        [StringTruncate(16)]
        public string UPS { get; set; }

        /// <summary>
        /// Key table M_MOBHHT 
        /// </summary>
        public string KHHT { get; set; }

        public M_MOBACT()
        {
        }

        public override string ToString()
        {
            return new TrnStringBuilder(base.ToString())
                .Add(nameof(FST), FST)
                .Add(nameof(PLATFORM), PLATFORM)
                .Add(nameof(KHHT), KHHT)
                .Add(nameof(DES), DES)
                .Add(nameof(ACTID), ACTID)
                .Add(nameof(DTEX), DTEX)
                .Add(nameof(NTE), NTE);
        }
    }

    [ExcludeFromCodeCoverage]
    public class M_MOBACTEx : M_MOBACT
    {
        /// <summary>
        /// Company description
        /// </summary>
        [Column(DbType.String)]
        public string DNE1 { get; set; }

        /// <summary>
        /// M_MOBHHT Version
        /// </summary>
        public string M_MOBHHT_APPV { get; set; }

        /// <summary>
        /// M_MOBHHT Platform
        /// </summary>
        public TammMobilePlatform? M_MOBHHT_PLATFORM { get; set; }

        /// <summary>
        /// M_MOBHHT Description
        /// </summary>
        [Column(DbType.String)]
        public string M_MOBHHT_DES { get; set; }
    }
}
