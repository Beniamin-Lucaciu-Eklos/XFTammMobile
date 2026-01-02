using System;
using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.PrepaidBalance
{
    [TrnDtoMarker(TrnDtoMarkerTarget.MdmPlugin, TrnDtoMarkerKind.Interface), ExcludeFromCodeCoverage]
    public class PrepaidBalanceV1 : ITrnDto
    {
        //IDNEXT + KUT
        /// <summary>
        /// Resource id
        /// </summary>
        [TrnMap(MdmProperty.Id)]
        public string Id { get; set; }

        /// <summary>
        /// Supply point
        /// </summary>
        [TrnMap(MdmProperty.SupplyPointCode)]
        public string SupplyPointCode { get; set; }

        /// <summary>
        /// Supply point
        /// </summary>
        [TrnMap(MdmProperty.SupplyPointCustomer)]
        public string SupplyPointCustomer { get; set; }

        /// <summary>
        /// Service (Gas, Water, etc.)
        /// </summary>
        [TrnMap(MdmProperty.Service)]
        public TrnEnum<MdmServiceKind> Service { get; set; }

        /// <summary>
        /// Serial number (serial number id)
        /// </summary>
        [TrnMap(MdmProperty.SerialNumber)]
        public string SerialNumber { get; set; }

        /// <summary>
        /// Threshold
        /// </summary>
        [TrnMap(MdmProperty.Threshold)]
        public int? Threshold { get; set; }

        /// <summary>
        /// Alert Threshold 
        /// </summary>
        [TrnMap(MdmProperty.AlertThreshold)]
        public int? AlertThreshold { get; set; }

        /// <summary>
        /// Expire DateTime
        /// </summary>
        [TrnMap(MdmProperty.ExpireDateTime)]
        public DateTime ExpireDateTime { get; set; }

        /// <summary>
        /// Alert Expire Date
        /// </summary>
        [TrnMap(MdmProperty.AlertExpireDateTime)]
        public DateTime AlertExpireDateTime { get; set; }

        /// <summary>
        /// Installation Reading
        /// </summary>
        [TrnMap(MdmProperty.InstallationReading)]
        public int? InstallationReading { get; set; }

        /// <summary>
        /// Installation Reading Date
        /// </summary>
        [TrnMap(MdmProperty.InstallationReadingDate)]
        public DateTime? InstallationReadingDate { get; set; }

        /// <summary>
        /// Closure Reading
        /// </summary>
        [TrnMap(MdmProperty.ClosureReading)]
        public int? ClosureReading { get; set; }

        /// <summary>
        /// Closure Reading Date
        /// </summary>
        [TrnMap(MdmProperty.ClosureReadingDate)]
        public DateTime? ClosureReadingDate { get; set; }

        /// <summary>
        /// Last Reading
        /// </summary>
        [TrnMap(MdmProperty.LastReading)]
        public int? LastReading { get; set; }

        /// <summary>
        /// Last Reading Date
        /// </summary>
        [TrnMap(MdmProperty.LastReadingDate)]
        public DateTime? LastReadingDate { get; set; }

        public override string ToString()
        {
            return new TrnStringBuilder(nameof(Id), Id).AddIf(() => nameof(Service), Service?.Value);
        }
    }
}