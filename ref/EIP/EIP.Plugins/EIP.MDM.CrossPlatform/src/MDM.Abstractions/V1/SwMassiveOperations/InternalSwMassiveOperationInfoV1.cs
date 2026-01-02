using System;
using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.UserFiles;
using Terranova.WebApi;
using Terranova.WebApi.IO;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.SwMassiveOperations
{
    [ExcludeFromCodeCoverage]
    public class InternalSwMassiveOperationInfoV1 : ITrnDto
    {
        public string Id { get; set; }

        public string UserId { get; set; }

        public string OperatorId { get; set; }

        public string CompanyId { get; set; }

        public string PluginCode { get; set; }

        public TrnOperationKind? Kind { get; set; }

        public string DataType { get; set; }

        public TrnOperationTarget? Target { get; set; }

        public TrnOperationStatus? Status { get; set; }

        public int? ProgressPercentage { get; set; }

        public int? TotalNumberRow { get; set; }

        public int? ProcessedNumberRow { get; set; }

        public TrnWebApiFileInfo File { get; set; }

        public string Filters { get; set; }

        public string Settings { get; set; }

        public string Entities { get; set; }

        public string ErrorCode { get; set; }

        public string ErrorMessage { get; set; }

        public DateTime CreationDate { get; set; }

        public DateTime? LastUpdateDate { get; set; }

        public TimeSpan? Elapsed { get; set; }

        public MdmServiceKind? Service { get; set; }

        public UploadedUserFileInfoV1 GetUploadedFileInfo(ITrnContext context)
        {
            if (Kind.HasValue && Kind.Value == TrnOperationKind.Import)
                return Settings.DeserializeJson<UploadedUserFileInfoV1>(context);
            else
                return null;
        }

        public void SetSettings(UploadedUserFileInfoV1 fileInfo, ITrnContext context)
        {
            Settings = fileInfo.SerializeAsJson(context);
        }
    }
}