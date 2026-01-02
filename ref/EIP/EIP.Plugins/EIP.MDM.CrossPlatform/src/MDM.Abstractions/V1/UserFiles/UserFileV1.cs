using System;
using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.WebApi.IO;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.UserFiles
{
    [ExcludeFromCodeCoverage]
    public class UserFileV1 : TrnWebApiFile
    {
        public string Id { get; set; }

        public string UserId { get; set; }

        public static implicit operator UploadedUserFileInfoV1(UserFileV1 userFile)
        {
            return new UploadedUserFileInfoV1()
            {
                Id = userFile.Id,
                UserId = userFile.UserId,
                File = new TrnWebApiFileInfo() { Name = userFile.Name, Kind = userFile.Kind },
                UploadTimestamp = DateTime.Now
            };
        }
    }
}
