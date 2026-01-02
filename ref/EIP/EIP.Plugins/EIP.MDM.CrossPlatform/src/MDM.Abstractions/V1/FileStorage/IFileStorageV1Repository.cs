using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.Repositories;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.UserFiles;
using Terranova.WebApi.IO;

namespace Terranova.EIP.Plugin.MDM.Abstractions.V1.FileStorage
{
    public interface IFileStorageV1Repository : IMdmRepository<IMdmUnitOfWork>
    {
        UserFileV1 Load(string id);
        bool Exists(string id);
        UserFileV1 Create(TrnWebApiFile file);

        UserFileV1 CreateTemporary(TrnWebApiFile file);

        int Delete(string id);

        string GetTempFileCode();
        string ExtractOriginalFileNameFromTemporaryResource(string resourceId);

        string EnsureUserFolder(string userId);
        string EnsureTemporaryUserFolder(string userId);

        UserFileV1 LoadTemplateGuide(string code, TrnLanguage language);
        UserFileV1 LoadTemplate(string code, TrnWebApiFileKind format, TrnLanguage language);
    }
}
