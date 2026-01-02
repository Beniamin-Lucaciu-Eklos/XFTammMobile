using System;
using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Companies;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.TammMobile.Log
{
    [TrnDtoMarker(TrnDtoMarkerTarget.MdmPlugin, TrnDtoMarkerKind.Interface), ExcludeFromCodeCoverage]
    public class TammMobileLogV1 : ITrnDto,
        ITrnAcquireService<TammMobileLogV1>, ITrnClearService<TammMobileLogV1>
    {
        [TrnMap(MdmProperty.Id)]
        public string Id { get; set; }

        [TrnMap(MdmProperty.HandHeldId)]
        public string HandHeldId { get; set; }

        [TrnMap(MdmProperty.Timestamp)]
        public DateTime Timestamp { get; set; }

        [TrnMap(MdmProperty.Platform)]
        public TrnEnum<TammMobilePlatform> Platform { get; set; }

        [TrnMap(MdmProperty.ApplicationVersion)]
        public string ApplicationVersion { get; set; }

        [TrnMap(MdmProperty.HandHeldDescription)]
        public string HandHeldDescription { get; set; }

        [TrnMap(MdmProperty.LogKind)]
        public TrnEnum<TammMobileLogKind> LogKind { get; set; }

        [TrnMap(MdmProperty.ActivityKind)]
        public TrnEnum<TammMobileActivityKind> ActivityKind { get; set; }

        [TrnMap(MdmProperty.OperatorDescription)]
        public string OperatorDescription { get; set; }

        [TrnMap(MdmProperty.Result)]
        public TrnEnum<TammMobileLogResult> Result { get; set; }

        public TammMobileLogV1 Acquire(TammMobileLogV1 other)
        {
            if (other != null && other != this)
            {
                Id = other.Id;
                HandHeldId = other.HandHeldId;
                Timestamp = other.Timestamp;
                Platform = other.Platform;
                ApplicationVersion = other.ApplicationVersion;
                HandHeldDescription = other.HandHeldDescription;
                LogKind = other.LogKind;
                ActivityKind = other.ActivityKind;
                OperatorDescription = other.OperatorDescription;
                Result = other.Result;
            }

            return this;
        }

        public TammMobileLogV1 Clear()
        {
            Id = null;
            HandHeldId = null;
            Timestamp = DateTime.MinValue;
            Platform = null;
            ApplicationVersion = null;
            HandHeldDescription = null;
            LogKind = null;
            ActivityKind = null;
            OperatorDescription = null;
            Result = null;

            return this;
        }

        public override string ToString()
        {
            return new TrnStringBuilder()
                .Add(nameof(Id), Id)
                .Add(nameof(HandHeldId), HandHeldId)
                .Add(nameof(Timestamp), Timestamp)
                .AddIf(() => nameof(Platform), Platform?.Value)
                .Add(nameof(HandHeldDescription), HandHeldDescription)
                .AddIf(() => nameof(LogKind), LogKind?.Value)
                .AddIf(() => nameof(ActivityKind), ActivityKind?.Value)
                .AddIf(() => nameof(Result), Result?.Value);
        }
    }

    [TrnDtoMarker(TrnDtoMarkerTarget.MdmPlugin, TrnDtoMarkerKind.Interface), ExcludeFromCodeCoverage]
    public class TammMobileLogExtendedV1 : TammMobileLogV1
    {
        /// <summary>
        /// Company
        /// </summary>
        [TrnMap(MdmProperty.Company)]
        public CompanyMainInfoV1 Company { get; set; }

        /// <summary>
        /// Service (Gas, Water, etc.)
        /// </summary>
        [TrnMap(MdmProperty.Service)]
        public TrnEnum<MdmServiceKind> Service { get; set; }

        /// <summary>
        /// Supply Point Code
        /// </summary>
        [TrnMap(MdmProperty.SupplyPointCode)]
        public string SupplyPointCode { get; set; }

        /// <summary>
        /// Target External Id
        /// </summary>
        [TrnMap(MdmProperty.TargetExternalId)]
        public string TargetExternalId { get; set; }

        /// <summary>
        /// Source
        /// </summary>
        [TrnMap(MdmProperty.Source)]
        public TrnEnum<TammMobileHandHeldRequestSource> Source { get; set; }

        /// <summary>
        /// Source Code
        /// </summary>
        [TrnMap(MdmProperty.SourceCode)]
        public string SourceCode { get; set; }

        /// <summary>
        /// Source Code Description
        /// </summary>
        [TrnMap(MdmProperty.SourceCodeDescription)]
        public string SourceCodeDescription { get; set; }

        /// <summary>
        /// Source Activity Code
        /// </summary>
        [TrnMap(MdmProperty.SourceActivityCode)]
        public string SourceActivityCode { get; set; }

        /// <summary>
        /// Source Activity Code Description
        /// </summary>
        [TrnMap(MdmProperty.SourceActivityCodeDescription)]
        public string SourceActivityCodeDescription { get; set; }
    }
}
