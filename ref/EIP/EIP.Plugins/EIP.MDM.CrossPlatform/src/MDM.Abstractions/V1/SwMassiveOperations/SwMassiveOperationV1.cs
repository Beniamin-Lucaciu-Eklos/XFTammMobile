using System;
using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.WebApi;
using Terranova.WebApi.IO;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.SwMassiveOperations
{
    [TrnDtoMarker(TrnDtoMarkerTarget.Core, TrnDtoMarkerKind.Interface), ExcludeFromCodeCoverage]
    public class SwMassiveOperationV1 : ITrnDto
    {
        [TrnMap(MdmProperty.Id)]
        public string Id { get; set; }

        [TrnMap(MdmProperty.Kind)]
        public TrnEnum<TrnOperationKind> Kind { get; set; }

        [TrnMap(MdmProperty.Description)]
        public string Description { get; set; }

        [TrnMap(MdmProperty.RequestTimestamp)]
        public DateTime RequestTimestamp { get; set; }

        [TrnMap(MdmProperty.DataCode)]
        public string DataCode { get; set; }

        [TrnMap(MdmProperty.Target)]
        public TrnEnum<TrnOperationTarget> Target { get; set; }

        [TrnMap(MdmProperty.Status)]
        public TrnEnum<TrnOperationStatus> Status { get; set; }

        [TrnMap(MdmProperty.ProgressPercentage)]
        public int? ProgressPercentage { get; set; }

        [TrnMap(MdmProperty.Elapsed)]
        public TimeSpan? Elapsed { get; set; }

        [TrnMap(MdmProperty.Attachment)]
        public TrnWebApiFileInfo Attachment { get; set; }

        [TrnMap(MdmProperty.ErrorCode)]
        public string ErrorCode { get; set; }

        [TrnMap(MdmProperty.ErrorMessage)]
        public string ErrorMessage { get; set; }

        public static implicit operator SwMassiveOperationV1(InternalSwMassiveOperationInfoV1 operation)
        {
            var operationV1 = new SwMassiveOperationV1()
            {
                Id = operation.Id,
                Description = operation.DataType,
                DataCode = operation.DataType,
                Kind = operation.Kind.Wrap(),
                Target = operation.Target.Wrap(),
                Status = operation.Status.Wrap(),
                ProgressPercentage = operation.ProgressPercentage,
                Attachment = operation.File != null ? new TrnWebApiFileInfo() { Name = operation.File.Name, Kind = operation.File.Kind } : null,
                ErrorCode = operation.ErrorCode,
                ErrorMessage = operation.ErrorMessage,
                RequestTimestamp = operation.CreationDate,
                Elapsed = operation.Elapsed
            };

            return operationV1;
        }

        public override string ToString()
        {
            return new TrnStringBuilder()
               .Add(nameof(Id), Id)
               .AddIf(() => nameof(Kind), Kind?.Value)
               .Add(nameof(Description), Description)
               .Add(nameof(RequestTimestamp), RequestTimestamp)
               .Add(nameof(DataCode), DataCode)
               .AddIf(() => nameof(Target), Target?.Value)
               .AddIf(() => nameof(Status), Status?.Value)
               .AddIf(() => nameof(ProgressPercentage), ProgressPercentage)
               .AddIf(() => nameof(Elapsed), Elapsed)
               .AddIf(() => nameof(Attachment), Attachment)
               .Add(nameof(ErrorCode), ErrorCode)
               .Add(nameof(ErrorMessage), ErrorMessage);
        }
    }
}