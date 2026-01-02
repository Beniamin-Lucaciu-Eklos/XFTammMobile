using System;
using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.WebApi;
using Terranova.WebApi.IO;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.SwMassiveOperations
{
    [TrnDtoMarker(TrnDtoMarkerTarget.Core, TrnDtoMarkerKind.Interface), ExcludeFromCodeCoverage]
    public class SwMassiveOperationInfoV1 : ITrnDto
    {
        [TrnMap(MdmProperty.Id)]
        public string Id { get; set; }

        [TrnMap(nameof(PluginCode))]
        public string PluginCode { get; set; }

        [TrnMap(MdmProperty.Kind)]
        public TrnEnum<TrnOperationKind> Kind { get; set; }

        [TrnMap(nameof(DataType))]
        public string DataType { get; set; }

        [TrnMap(MdmProperty.Target)]
        public TrnEnum<TrnOperationTarget> Target { get; set; }

        [TrnMap(MdmProperty.Status)]
        public TrnEnum<TrnOperationStatus> Status { get; set; }

        [TrnMap(MdmProperty.ProgressPercentage)]
        public int? ProgressPercentage { get; set; }

        [TrnMap(MdmProperty.File)]
        public TrnWebApiFileInfo File { get; set; }

        [TrnMap(MdmProperty.ErrorCode)]
        public string ErrorCode { get; set; }

        [TrnMap(MdmProperty.ErrorMessage)]
        public string ErrorMessage { get; set; }

        [TrnMap(MdmProperty.CreationDate)]
        public DateTime CreationDate { get; set; }

        [TrnMap(MdmProperty.Elapsed)]
        public TimeSpan? Elapsed { get; set; }

        public static implicit operator SwMassiveOperationInfoV1(InternalSwMassiveOperationInfoV1 operation)
        {
            var operationV1 = new SwMassiveOperationInfoV1()
            {
                Id = operation.Id,
                PluginCode = operation.PluginCode,
                Kind = operation.Kind.Wrap(),
                DataType = operation.DataType,
                Target = operation.Target.Wrap(),
                Status = operation.Status.Wrap(),
                ProgressPercentage = operation.ProgressPercentage,
                File = operation.File != null ? new TrnWebApiFileInfo() { Name = operation.File.Name, Kind = operation.File.Kind } : null,
                ErrorCode = operation.ErrorCode,
                ErrorMessage = operation.ErrorMessage,
                CreationDate = operation.CreationDate,
                Elapsed = operation.Elapsed
            };

            return operationV1;
        }
    }
}
