using System;
using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.Tamm.Abstractions;
using TUFramework.TerranovaORM;

namespace Terranova.EIP.Plugin.MDM.DAL.ORM.M_xEVEx
{
    [ExcludeFromCodeCoverage]
    public class M_IEVERKEY : TrnModelKey
    {
        public const string Code = nameof(M_IEVERKEY);

        protected override string GetCode() { return Code; }

        /// <summary>
        /// ID
        /// </summary>
        public long ID { get; set; }

        protected override string[] GetKeys()
        {
            return new string[]
            {
                KeyToString(ID)
            };
        }

        public override void MapKeys(string[] keys)
        {
            ID = ToLongKey(keys[0]);
        }

        public override bool IsValid()
        {
            return IsKeyValid(ID);
        }
    }

    [ExcludeFromCodeCoverage]
    public class M_IEVER : M_IEVERKEY, ITrnModel
    {
      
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
        /// Event Queue: see <see cref="MdmDeviceEventQueue"/>
        /// </summary>
        public MdmDeviceEventQueue EQUE { get; set; }

        /// <summary>
        ///  UTE Key
        /// </summary>
        public string KUT { get; set; }

        /// <summary>
        ///  Manufacturer event description
        /// </summary>
        public string MDES { get; set; }

        /// <summary>
        ///  Timing: see <see cref="MdmDeviceEventTiming"/>
        /// </summary>
        public MdmDeviceEventTiming TMG { get; set; }

        /// <summary>
        ///  Source: see <see cref="MdmExternalDataSource"/>
        /// </summary>      
        public MdmExternalDataSource RSRC { get; set; }

        /// <summary>
        /// Further info
        /// </summary>
        public string FINFO { get; set; }

        /// <summary>
        /// Receiving date(yyyyMMddHHmmss)
        /// </summary>
        [StringDate(StringDateMode.yyyyMMddHHmmss)]
        public DateTime DTR { get; set; }

        /// <summary>
        /// Hes-Device Communication Date(Key M_ICOMD)
        /// </summary>
        [StringDate(StringDateMode.yyyyMMddHHmmss)]
        public DateTime? DTC { get; set; }


        /// <summary>
        /// Event progressive value
        /// </summary>
        public long? PROG { get; set; }

        /// <summary>
        /// Import timestamp (yyyyMMddHHmmss)
        /// </summary>
        [StringDate(StringDateMode.yyyyMMddHHmmss)]
        public DateTime DTIM { get; set; }
    }
}
