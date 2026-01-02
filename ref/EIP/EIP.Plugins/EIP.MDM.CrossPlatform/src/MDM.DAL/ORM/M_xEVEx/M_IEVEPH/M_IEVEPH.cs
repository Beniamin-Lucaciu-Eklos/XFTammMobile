using System;
using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.Tamm.Abstractions;
using TUFramework.TerranovaORM;

namespace Terranova.EIP.Plugin.MDM.DAL.ORM.M_xEVEx
{
    [ExcludeFromCodeCoverage]
    public class M_IEVEPHKEY : TrnModelKey
    {
        public const string Code = nameof(M_IEVEPHKEY);

        protected override string GetCode() { return Code; }

        /// <summary>
        /// ID (from M_IEVEP)
        /// </summary>
        public long ID { get; set; }

        /// <summary>
        /// ID
        /// </summary>
        public long KID { get; set; }

        protected override string[] GetKeys()
        {
            return new string[]
            {
                KeyToString(ID), KeyToString(KID)
            };
        }

        public override void MapKeys(string[] keys)
        {
            ID = ToLongKey(keys[0]);
            KID = ToLongKey(keys[1]);
        }

        public override bool IsValid()
        {
            return IsKeyValid(ID) && IsKeyValid(KID);
        }
    }

    [ExcludeFromCodeCoverage]
    public class M_IEVEPH : M_IEVEPHKEY, ITrnModel
    {
        /// <summary>
        /// Processing date (yyyyMMddHHmmss)
        /// </summary>
        [StringDate(StringDateMode.yyyyMMddHHmmss)]
        public DateTime DTP { get; set; }

        /// <summary>
        /// Original Status: see <see cref="MdmDeviceEventProcessingStatus"/>
        /// </summary>
        public MdmDeviceEventProcessingStatus FSTO { get; set; }

        /// <summary>
        /// New Status: see <see cref="MdmDeviceEventProcessingStatus"/>
        /// </summary>
        public MdmDeviceEventProcessingStatus FSTN { get; set; }

        /// <summary>
        /// Event timestamp (yyyyMMddHHmmss)
        /// </summary>
        [StringDate(StringDateMode.yyyyMMddHHmmss)]
        public DateTime DTE { get; set; }

        /// <summary>
        /// Company ID
        /// </summary>
        public string IDN { get; set; }

        /// <summary>
        /// Meter Key
        /// </summary>
        public string KSE { get; set; }

        /// <summary>
        /// Event Global ID
        /// </summary>
        public MdmDeviceEvent EGID { get; set; }

        /// <summary>
        /// Manufacturer event code
        /// </summary>
        public string MCODE { get; set; }

        /// <summary>
        /// Event Queue (M=Metrological, N=Non metrological)
        /// </summary>
        public MdmDeviceEventQueue EQUE { get; set; }
    }
}
