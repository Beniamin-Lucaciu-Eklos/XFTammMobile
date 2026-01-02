using System;
using System.Data;
using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.TammMobile;
using TUFramework.TerranovaORM;

namespace Terranova.EIP.Plugin.MDM.DAL.ORM.M_MOBLOG
{
    [ExcludeFromCodeCoverage]
    public class M_MOBHHTKEY
    {
        /// <summary>
        /// Company ID
        /// </summary>
        public string IDN { get; set; }

        /// <summary>
        /// HandHeld Terminal Key
        /// </summary>
        public string KHHT { get; set; }


        public string GetId()
        {
            return $"{IDN}{KHHT}";
        }

        public static M_MOBHHTKEY FromId(string id)
        {
            M_MOBHHTKEY dto;

            if (!id.IsNullOrEmpty())
            {
                dto = new M_MOBHHTKEY();
                dto.IDN = id.SubstringSafe(0, 4);
                dto.KHHT = id.SubstringSafe(4, 3);
            }
            else
                dto = new M_MOBHHTKEY();

            return dto;
        }

        public bool IsValid()
        {
            return !IDN.IsNullOrEmpty() && !KHHT.IsNullOrEmpty();
        }
    }

    [ExcludeFromCodeCoverage]
    public class M_MOBHHT : M_MOBHHTKEY
    {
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
        /// Creation date (format yyyyMMddHHmmss)
        /// </summary>
        [StringDate(StringDateMode.yyyyMMddHHmmss)]
        public DateTime UCD { get; set; }

        /// <summary>
        /// Last editing date (format yyyyMMddHHmmss)
        /// </summary>
        [StringDate(StringDateMode.yyyyMMddHHmmss)]
        public DateTime? UPD { get; set; }

        public override string ToString()
        {
            return new TrnStringBuilder(base.ToString())
                .Add(nameof(PLATFORM), PLATFORM)
                .Add(nameof(DES), DES)
                .Add(nameof(APPV), APPV);
        }
    }
}
