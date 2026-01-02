using System;
using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.WebApi.IO;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.UserFiles
{
    [TrnDtoMarker(TrnDtoMarkerTarget.MdmPlugin, TrnDtoMarkerKind.Interface), ExcludeFromCodeCoverage]
    public class UploadedUserFileInfoV1 : ITrnDto
    {
        [TrnMap(MdmProperty.Id)]
        public string Id { get; set; }

        /// <summary>
        /// Info on the file
        /// </summary>
        [TrnMap(MdmProperty.File)]
        public TrnWebApiFileInfo File { get; set; }

        /// <summary>
        /// Upload date
        /// </summary>
        [TrnMap(MdmProperty.UploadTimestamp)]
        public DateTime? UploadTimestamp { get; set; }

        /// <summary>
        /// User id that executed the upload
        /// </summary>
        [TrnMap(MdmProperty.UserId)]
        public string UserId { get; set; }

        public override string ToString()
        {
            return new TrnStringBuilder()
                .Add(nameof(Id), Id)
                .AddIf(() => nameof(File), File?.Name)
                .AddIf(() => nameof(UploadTimestamp), UploadTimestamp);
        }
    }
}