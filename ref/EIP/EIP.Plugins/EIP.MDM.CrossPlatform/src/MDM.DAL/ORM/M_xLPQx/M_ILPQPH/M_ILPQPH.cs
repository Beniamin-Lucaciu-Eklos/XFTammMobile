using System;
using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.LoadProfiles;
using TUFramework.TerranovaORM;

namespace Terranova.EIP.Plugin.MDM.DAL.ORM.M_xLPQx
{
    [ExcludeFromCodeCoverage]
    public class M_ILPQPHKEY : TrnModelKey
    {
        public const string Code = "M_ILPQPHKEY";

        protected override string GetCode() { return Code; }

        /// <summary>
        /// ID
        /// </summary>
        public long ID { get; set; }

        /// <summary>
        /// KID
        /// </summary>
        public long KID { get; set; }

        protected override string[] GetKeys()
        {
            return new string[]
            {
                KeyToString(ID),
                KeyToString(KID)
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
    public class M_ILPQPH : M_ILPQPHKEY, ITrnModel
    {
        /// <summary>
        /// Processing date (yyyyMMddHHmmss)
        /// </summary>
        [StringDate(StringDateMode.yyyyMMddHHmmss)]
        public DateTime DTP { get; set; }

        /// <summary>
        /// Original Status (‘N’ = New, ‘R’ = To be sent, ‘W’ = Wait cut off , ‘F’ = Finalize)
        /// </summary>
        public MdmLoadProfileStatus FSTO { get; set; }

        /// <summary>
        /// New Status after processing (‘N’ = New, ‘R’ = To be sent, ‘W’ = Wait cut off , ‘F’ = Finalize)
        /// </summary>
        public MdmLoadProfileStatus FSTN { get; set; }

        /// <summary>
        /// Linked Company (if not found '####')
        /// </summary>
        public string IDN { get; set; }

        /// <summary>
        /// Linked Meter (if not found '######')
        /// </summary>
        public string KSE { get; set; }

        /// <summary>
        /// Sampling date (yyyyMMddHHmm)
        /// </summary>
        [StringDate(StringDateMode.yyyyMMddHHmm)]
        public DateTime DTQ { get; set; }

        /// <summary>
        /// Load Profile Quarterly type
        /// </summary>
        public MdmQuarterHourLoadProfileMeasureType TYPQ { get; set; }

    }
}