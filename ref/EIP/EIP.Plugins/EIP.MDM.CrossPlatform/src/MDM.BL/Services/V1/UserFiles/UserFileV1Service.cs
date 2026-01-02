using System;
using System.Collections.Generic;
using System.IO;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.Services;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Attachments;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.DeviceFirmware;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.FileStorage;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.SwMassiveOperations;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.UserFiles;
using Terranova.WebApi;
using Terranova.WebApi.IO;

namespace Terranova.EIP.Plugin.MDM.BL.Services.V1.UserFiles
{
    public class UserFileV1Service : MdmV1Service<IMdmUnitOfWork>, IUserFileV1Service
    {
        private readonly IAttachmentV1Repository _repoAttachments;
        private readonly IFileStorageV1Repository _repoFileStorage;
        private readonly ISwMassiveOperationV1Repository _repoSwMassiveOperation;
        private readonly IDeviceFirmwareV1Repository _repoFirmware;


        public UserFileV1Service(IAttachmentV1Repository repoAttachments, IFileStorageV1Repository repoFileStorage, ISwMassiveOperationV1Repository repoSwMassiveOperation, IDeviceFirmwareV1Repository repoFirmware)
        {
            _repoAttachments = repoAttachments;
            _repoFileStorage = repoFileStorage;
            _repoSwMassiveOperation = repoSwMassiveOperation;
            _repoFirmware = repoFirmware;
        }

        protected override void OnUnitOfWorkChange()
        {
            base.OnUnitOfWorkChange();

            _repoAttachments.UnitOfWork = UnitOfWork;
            _repoFileStorage.UnitOfWork = UnitOfWork;
            _repoSwMassiveOperation.UnitOfWork = UnitOfWork;
            _repoFirmware.UnitOfWork = UnitOfWork;
        }

        public TrnDataOutcome<UserFileV1> DownloadForApi(string id)
        {
            try
            {
                UserFileV1 item = Load(id);
                var outcome = item.AsCompleted();
                return outcome;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public TrnDataOutcome<UserFileV1> DownloadTemplateForApi(string code, TrnWebApiFileKind format)
        {
            try
            {
                UserFileV1 item = DownloadTemplate(code, format);
                var outcome = item.AsCompleted();
                return outcome;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public TrnDataOutcome<UserFileV1> DownloadGuideForApi(string code)
        {
            try
            {
                UserFileV1 item = DownloadGuide(code);
                var outcome = item.AsCompleted();
                return outcome;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public UserFileV1 DownloadTemplate(string code, TrnWebApiFileKind format)
        {
            try
            {
                if (code.IsNullOrWhiteSpace())
                    throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.Code);

                if (!format.HasDefinedValue())
                    throw new TrnWrongParameterException(UnitOfWork.Resources, MdmProperty.Format.ToKvp(format));

                var fileFormat = format != TrnWebApiFileKind.Undefined ? format : MdmConstants.DefaultFileKindForImportTemplate;

                var item = _repoFileStorage.LoadTemplate(code, fileFormat, UnitOfWork.Context.User.LanguageTag.ToTrnLanguageOrDefault());

                return item;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public UserFileV1 DownloadGuide(string code)
        {
            try
            {
                if (code.IsNullOrWhiteSpace())
                    throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.Code);

                var item = _repoFileStorage.LoadTemplateGuide(code, UnitOfWork.Context.User.LanguageTag.ToTrnLanguageOrDefault());

                return item;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public InternalSwMassiveOperationInfoV1 Save(InternalSwMassiveOperationInfoV1 file)
        {
            try
            {
                return _repoSwMassiveOperation.Create(file);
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
                if (id.IsNullOrWhiteSpace())
                    throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.Id);

                UserFileV1 item;

                string code = TrnModelKey.ExtractCode(id, UnitOfWork.Encryptor);

                if (_repoAttachments.IsCodeSupported(code))
                {
                    item = _repoAttachments.LoadForAttachment(id);
                }
                else if (_repoSwMassiveOperation.IsCodeSupported(code))
                {
                    item = _repoFileStorage.Load(id);
                }
                else if (_repoFirmware.IsCodeSupported(code))
                {
                    var frmw = _repoFirmware.Load(id);

                    if (frmw == null)
                        throw new TrnCriticalException($"Firmware with ID: {id} does not exist");

                    item = new UserFileV1()
                    {
                        Id = id,
                        UserId = UnitOfWork.Context.User.Id,
                        Name = frmw.FileName,
                        Kind = Path.GetExtension(frmw.FileName).FileExtensionToKind(),
                        ContentStream = new MemoryStream(frmw.Content),
                    };
                }
                else
                {
                    item = _repoFileStorage.Load(id);
                }

                if (item == null)
                    throw new TrnResourceNotFoundException(UnitOfWork.Resources, MdmProperty.Attachment.ToKvp(id));

                return item;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public UserFileV1 SaveFile(TrnWebApiFile file)
        {
            return _repoFileStorage.Create(file);
        }

        public TrnDataOutcome<TrnDtoCollection> UploadForApi(Dictionary<string, byte[]> items)
        {
            try
            {
                if (items == null || items.Count == 0)
                    throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.Attachment);

                List<UploadedUserFileInfoV1> dtoItems = new List<UploadedUserFileInfoV1>();

                foreach (KeyValuePair<string, byte[]> item in items)
                {
                    TrnWebApiFile file = new TrnWebApiFile()
                    {
                        Name = item.Key,
                        Kind = Path.GetExtension(item.Key).FileExtensionToKind(),
                        ContentStream = new MemoryStream(item.Value),
                    };

                    UploadedUserFileInfoV1 dtoItem = _repoFileStorage.CreateTemporary(file);
                    dtoItems.Add(dtoItem);
                }

                TrnDtoCollection apiDtoItems = dtoItems.FilterPropertiesMany(UnitOfWork.Context.Data.Settings.Dto);

                return apiDtoItems.AdjustOutcomeWithCompletedResults(0);
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public bool Exists(string id)
        {
            try
            {
                return _repoFileStorage.Exists(id);
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }
    }
}