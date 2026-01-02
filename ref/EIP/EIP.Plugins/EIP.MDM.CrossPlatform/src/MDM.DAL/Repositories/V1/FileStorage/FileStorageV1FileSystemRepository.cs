using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.FileStorage;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.UserFiles;
using Terranova.EIP.Plugin.MDM.DAL.FileStorage;
using Terranova.EIP.Plugin.MDM.DAL.ORM.LGMOH;
using Terranova.EIP.Plugin.MDM.DAL.ORM.LNG;
using Terranova.WebApi;
using Terranova.WebApi.IO;

namespace Terranova.EIP.Plugin.MDM.DAL.Repositories.V1.FileStorage
{
    public class FileStorageV1FileSystemRepository : MdmV1DbRepository<IMdmUnitOfWork>, IFileStorageV1Repository
    {
        public string GetTempFileCode()
        {
            return TempUserFileKey.Code;
        }

        public string ExtractOriginalFileNameFromTemporaryResource(string resourceId)
        {
            TempUserFileKey keyTemp = TrnModelKey.FromId<TempUserFileKey>(resourceId, UnitOfWork.Encryptor);
            return keyTemp.OriginalName;
        }

        public string EnsureUserFolder(string userId)
        {
            LGNKEY keyLgn = TrnModelKey.FromId<LGNKEY>(userId, UnitOfWork.Encryptor);

            string userPath = Path.Combine(UnitOfWork.Context.Application.StorageInfo.TemporaryPath.FullPath, keyLgn.IDH, keyLgn.KLGN);

            Directory.CreateDirectory(userPath);

            return userPath;
        }

        public string EnsureTemporaryUserFolder(string userId)
        {
            LGNKEY keyLgn = TrnModelKey.FromId<LGNKEY>(userId, UnitOfWork.Encryptor);

            string userPath = Path.Combine(UnitOfWork.Context.Application.StorageInfo.TemporaryPath.FullPath, keyLgn.IDH, keyLgn.KLGN);

            Directory.CreateDirectory(userPath);

            return userPath;
        }

        public string EnsureTemplateFolder()
        {
            return UnitOfWork.Context.Application.StorageInfo.TemplatesPath.FullPath;
        }

        public bool Exists(string id)
        {
            try
            {
                string path;
                string fileName;
                string userId;

                string code = TrnModelKey.ExtractCode(id, UnitOfWork.Encryptor);

                if (code == UserFileKEY.Code)
                {
                    path = EnsureUserFolder(UnitOfWork.Context.User.Id);
                    UserFileKEY keyUserFileInfo = TrnModelKey.FromId<UserFileKEY>(id, UnitOfWork.Encryptor);
                    fileName = keyUserFileInfo.Name;
                    userId = keyUserFileInfo.UserId;
                }
                else if (code == TempUserFileKey.Code)
                {
                    path = EnsureTemporaryUserFolder(UnitOfWork.Context.User.Id);
                    TempUserFileKey keyUserFile = TrnModelKey.FromId<TempUserFileKey>(id, UnitOfWork.Encryptor);
                    fileName = keyUserFile.Name;
                    userId = keyUserFile.UserId;
                }
                else if (code == LGMOHKEY.Code)
                {
                    path = EnsureTemporaryUserFolder(UnitOfWork.Context.User.Id);
                    LGMOHKEY keyLgmoh = TrnModelKey.FromId<LGMOHKEY>(id, UnitOfWork.Encryptor);

                    UserCapabilities.ThrowIfCannotAccessByIdhKlgn(keyLgmoh);

                    LGMOH lgmoh = LGMOHDB.Load(keyLgmoh, UnitOfWork);
                    fileName = lgmoh.NOM;
                    userId = UnitOfWork.Context.User.Id;
                }
                else
                    throw new TrnNotSupportedException($"Unsupported Code: {code}");

                string pathFileName = Path.Combine(path, fileName);

                return File.Exists(pathFileName);
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public UserFileV1 Load(string id)
        {
            try
            {
                string path;
                string fileName;
                string userId;

                string code = TrnModelKey.ExtractCode(id, UnitOfWork.Encryptor);

                if (code == UserFileKEY.Code)
                {
                    path = EnsureUserFolder(UnitOfWork.Context.User.Id);
                    UserFileKEY keyUserFileInfo = TrnModelKey.FromId<UserFileKEY>(id, UnitOfWork.Encryptor);
                    fileName = keyUserFileInfo.Name;
                    userId = keyUserFileInfo.UserId;
                }
                else if (code == TempUserFileKey.Code)
                {
                    path = EnsureTemporaryUserFolder(UnitOfWork.Context.User.Id);
                    TempUserFileKey keyUserFile = TrnModelKey.FromId<TempUserFileKey>(id, UnitOfWork.Encryptor);
                    fileName = keyUserFile.Name;
                    userId = keyUserFile.UserId;
                }
                else if (code == LGMOHKEY.Code)
                {
                    path = EnsureTemporaryUserFolder(UnitOfWork.Context.User.Id);
                    LGMOHKEY keyLgmoh = TrnModelKey.FromId<LGMOHKEY>(id, UnitOfWork.Encryptor);

                    UserCapabilities.ThrowIfCannotAccessByIdhKlgn(keyLgmoh);

                    LGMOH lgmoh = LGMOHDB.Load(keyLgmoh, UnitOfWork);
                    fileName = lgmoh.NOM;
                    userId = UnitOfWork.Context.User.Id;
                }
                else
                    throw new TrnNotSupportedException($"Unsupported Code: {code}");

                string pathFileName = Path.Combine(path, fileName);
                var fsUserfile = new FileStream(pathFileName, FileMode.Open, FileAccess.Read);

                UserFileV1 item = new UserFileV1()
                {
                    Id = id,
                    UserId = userId,
                    Name = fileName,
                    Kind = Path.GetExtension(fileName).FileExtensionToKind(),
                    ContentStream = fsUserfile
                };

                return item;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public UserFileV1 LoadTemplateGuide(string code, TrnLanguage language)
        {
            try
            {
                StringBuilder fileName = new();

                fileName.Append(code);
                fileName.Append(TrnSeparators.ClassPropertyPathSeparator);
                fileName.Append(MdmConstants.GuideCode);
                fileName.Append(TrnSeparators.ClassPropertyPathSeparator);
                fileName.Append(language); 
                
                var userFile = LoadTemplateFile(fileName.ToString());
                return userFile;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public UserFileV1 LoadTemplate(string code, TrnWebApiFileKind format, TrnLanguage language) 
        {
            try
            {
                StringBuilder fileName = new();

                fileName.Append(code);
                fileName.Append(TrnSeparators.ClassPropertyPathSeparator);
                fileName.Append(MdmConstants.TemplateCode);
                fileName.Append(TrnSeparators.ClassPropertyPathSeparator);
                fileName.Append(format);
                fileName.Append(TrnSeparators.ClassPropertyPathSeparator);
                fileName.Append(language);

                var userFile = LoadTemplateFile(fileName.ToString());
                return userFile;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        private UserFileV1 LoadTemplateFile(string templateName)
        {
            try
            {
                UserFileV1 item;

                var templates = FileStorageV1MappingHelper.FileTemplateAndGuideMap();

                var templateFileName = templates.TryGetValue(templateName);

                if (!templateFileName.IsNullOrWhiteSpace())
                {
                    string filePath = EnsureTemplateFolder();

                    string pathFileName = Path.Combine(filePath, templateFileName);

                    var fsFile = new FileStream(pathFileName, FileMode.Open, FileAccess.Read);

                    item = new UserFileV1()
                    {
                        Id = null,
                        UserId = UnitOfWork.Context.User.Id,
                        Name = templateName,
                        Kind = Path.GetExtension(templateName).FileExtensionToKind(),
                        ContentStream = fsFile,
                    };
                }
                else
                {
                    throw new TrnResourceNotFoundException(UnitOfWork.Resources, $"Error: invalid template filename {templateName}");
                }

                return item;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public UserFileV1 Create(TrnWebApiFile file)
        {
            try
            {
                string userId = UnitOfWork.Context.User.Id;

                string path = EnsureUserFolder(userId);

                string pathFileName = Path.Combine(path, file.Name);

                using (FileStream fs = new FileStream(pathFileName, FileMode.OpenOrCreate, FileAccess.Write))
                    file.ContentStream.CopyTo(fs);

                UserFileKEY keyUserFile = new UserFileKEY()
                {
                    UserId = userId,
                    Name = file.Name
                };

                UserFileV1 item = FileStorageV1MappingHelper.MapFileV1(keyUserFile.GetId(UnitOfWork.Encryptor), file, UnitOfWork.Context);
                return item;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public UserFileV1 CreateTemporary(TrnWebApiFile file)
        {
            try
            {
                string uniqueFileName = Path.GetExtension(file.Name).BuildUniqueFileName();

                string userId = UnitOfWork.Context.User.Id;

                string path = EnsureTemporaryUserFolder(userId);

                string pathFileName = Path.Combine(path, uniqueFileName);

                using (FileStream fs = new FileStream(pathFileName, FileMode.OpenOrCreate, FileAccess.Write))
                    file.ContentStream.CopyTo(fs);

                TempUserFileKey keyTempUserFile = new TempUserFileKey()
                {
                    UserId = userId,
                    Name = uniqueFileName,
                    OriginalName = file.Name,
                };

                UserFileV1 item = FileStorageV1MappingHelper.MapFileV1(keyTempUserFile.GetId(UnitOfWork.Encryptor), file, UnitOfWork.Context);
                return item;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public int Delete(string id)
        {
            try
            {
                string path;
                string fileName;

                string code = TrnModelKey.ExtractCode(id, UnitOfWork.Encryptor);

                if (UserFileKEY.Code == code)
                {
                    path = EnsureUserFolder(UnitOfWork.Context.User.Id);
                    UserFileKEY keyUserFileInfo = TrnModelKey.FromId<UserFileKEY>(id, UnitOfWork.Encryptor);
                    fileName = keyUserFileInfo.Name;
                }
                else if (TempUserFileKey.Code == code)
                {
                    path = EnsureTemporaryUserFolder(UnitOfWork.Context.User.Id);
                    TempUserFileKey keyUserFileInfo = TrnModelKey.FromId<TempUserFileKey>(id, UnitOfWork.Encryptor);
                    fileName = keyUserFileInfo.Name;
                }
                else if (code == LGMOHKEY.Code)
                {
                    path = EnsureTemporaryUserFolder(UnitOfWork.Context.User.Id);
                    LGMOHKEY keyLgmoh = TrnModelKey.FromId<LGMOHKEY>(id, UnitOfWork.Encryptor);

                    LGMOH lgmoh = LGMOHDB.Load(keyLgmoh, UnitOfWork);
                    fileName = lgmoh.NOM;
                }
                else
                    throw new TrnNotSupportedException($"Not supported Code: {code}");

                string pathFile = Path.Combine(path, fileName);

                File.Delete(pathFile);

                return 1;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }
    }
}