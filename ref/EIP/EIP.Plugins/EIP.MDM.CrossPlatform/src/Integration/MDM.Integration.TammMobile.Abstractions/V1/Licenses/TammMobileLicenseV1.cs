using System;
using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Companies;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkOrders;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.TammMobile.Licenses
{
    [TrnDtoMarker(TrnDtoMarkerTarget.MdmPlugin, TrnDtoMarkerKind.Interface), ExcludeFromCodeCoverage]
    public class TammMobileLicenseV1 : ITrnDto
    {
        [TrnMap(MdmProperty.Id)]
        public string Id { get; set; }

        [TrnMap(MdmProperty.HandHeldId)]
        public string HandHeldId { get; set; }

        [TrnMap(MdmProperty.Status)]
        public TrnEnum<TammMobileLicenseStatus> Status { get; set; }

        [TrnMap(MdmProperty.ExpirationDate)]
        public DateTime? ExpirationDate { get; set; }

        [TrnMap(MdmProperty.ActivationKey)]
        public byte[] ActivationKey { get; set; }

        [TrnMap(MdmProperty.ApplicationVersion)]
        public string ApplicationVersion { get; set; }

        [TrnMap(MdmProperty.Platform)]
        public TrnEnum<TammMobilePlatform> Platform { get; set; }

        [TrnMap(MdmProperty.HandHeldDescription)]
        public string HandHeldDescription { get; set; }

        [TrnMap(MdmProperty.Note)]
        public string Note { get; set; }

        [TrnMap(MdmProperty.OperatorDescription)]
        public string OperatorDescription { get; set; }

        [TrnMap(MdmProperty.RegisterDate)]
        public DateTime RegisterDate { get; set; }

        [TrnMap(MdmProperty.LastAccessDate)]
        public DateTime LastAccessDate { get; set; }

        public override string ToString()
        {
            return new TrnStringBuilder(nameof(HandHeldId), HandHeldId)
               .AddIf(() => nameof(Status), Status?.Value)
               .AddIf(() => nameof(ExpirationDate), ExpirationDate);
        }
    }

    [TrnDtoMarker(TrnDtoMarkerTarget.MdmPlugin, TrnDtoMarkerKind.Interface), ExcludeFromCodeCoverage]
    public class TammMobileLicenseExtendedV1 : TammMobileLicenseV1
    {
        /// <summary>
        /// Company
        /// </summary>
        [TrnMap(MdmProperty.Company)]
        public CompanyMainInfoV1 Company { get; set; }
    }

    public static class TammMobileLicenseExtensions
    {
        public static HandHeldInfoV1 ToHandHeldInfoV1(this string handHeldDescription, ITrnContext context)
        {
            return handHeldDescription.TryDeserializeJson<HandHeldInfoV1>(context);
        }

        public static string ToHandHeldDescriptionV1(this HandHeldInfoV1 handHeldInfo, ITrnContext context)
        {
            return handHeldInfo.TrySerializeAsJson(context);
        }
    }
}