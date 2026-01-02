using System.Collections.Generic;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions.Services;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using Terranova.WebApi.Data;
using Terranova.WebApi.IO;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.UserFiles
{
    public interface IUserFileV1Service : IMdmService<IMdmUnitOfWork>
    {
        TrnDataOutcome<TrnDtoCollection> UploadForApi(Dictionary<string, byte[]> attachments);
        TrnDataOutcome<UserFileV1> DownloadForApi(string id);
        TrnDataOutcome<UserFileV1> DownloadTemplateForApi(string code, TrnWebApiFileKind format);
        TrnDataOutcome<UserFileV1> DownloadGuideForApi(string code);
        UserFileV1 DownloadTemplate(string code, TrnWebApiFileKind format);
        UserFileV1 DownloadGuide(string code);
        UserFileV1 Load(string id);
        UserFileV1 SaveFile(TrnWebApiFile file);
        bool Exists(string id);
    }
}