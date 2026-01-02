using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.QuarterHour;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.LoadProfiles.QuarterHour
{
    [ExcludeFromCodeCoverage]
    public class InternalQuarterHourLoadProfileRawDataExtendedV1 : InternalQuarterHourLoadProfileRawDataV1
    {
        /// <summary>
        /// Company Internal Id (IDN)
        /// </summary>
        [TrnMap(MdmProperty.CompanyId)]
        public string CompanyId { get; set; }

        /// <summary>
        /// Device internal key (KSE).
        /// </summary>
        [TrnMap(MdmProperty.Key)]
        public string DeviceInternalKey { get; set; }

        /// <summary>
        /// PdM code.
        /// Length lower than 16 digits.
        /// </summary>
        [TrnMap(MdmProperty.Code)]
        public string Code { get; set; }

        /// <summary>
        /// KAPI.
        /// </summary>
        [TrnMap(MdmProperty.PrimaryElementRatioTransformer)]
        public uint? PrimaryElementRatioTransformer { get; set; }

        /// <summary>
        /// KASI.
        /// </summary>
        [TrnMap(MdmProperty.SecondaryElementRatioTransformer)]
        public uint? SecondaryElementRatioTransformer { get; set; }
    }
}