using NPOI.SS.UserModel;
using NPOI.XSSF.UserModel;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.Services;
using Terranova.EIP.Plugin.MDM.Abstractions.UnitsOfWork;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Devices.Security;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.SwMassiveOperations;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.UserFiles;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkForceDataReadingOrders;
using Terranova.WebApi;
using Terranova.WebApi.IO;
using Terranova.WebApi.Query.V1;
using Terranova.WebApi.Reports.V1;

namespace Terranova.EIP.Plugin.MDM.BL.Services.V1.SwMassiveOperations
{
    public class SwMassiveOperationV1Service : MdmV1Service<IMdmUnitOfWork>, ISwMassiveOperationV1Service
    {
        private readonly ISwMassiveOperationV1Repository _repoSwMassiveOperation;

        public SwMassiveOperationV1Service(ISwMassiveOperationV1Repository repoSwMassiveOperation)
        {
            _repoSwMassiveOperation = repoSwMassiveOperation;
        }

        protected override void OnUnitOfWorkChange()
        {
            base.OnUnitOfWorkChange();

            _repoSwMassiveOperation.UnitOfWork = UnitOfWork;
        }

        public TrnDataOutcome<TrnDto> LoadForApi(string id, TrnSearchSettingsV1 settings)
        {
            try
            {
                SwMassiveOperationV1 item = Load(id);
                TrnDto dto = item.FilterProperties(settings.Properties, UnitOfWork.Context.Data.Settings.Dto);
                return dto.AsCompleted();
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public SwMassiveOperationV1 Load(string id)
        {
            try
            {
                if (id.IsNullOrWhiteSpace())
                    throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.Id);

                InternalSwMassiveOperationInfoV1 internalMassiveOperationInfoV1 = _repoSwMassiveOperation.InternalLoad(id);
                if (internalMassiveOperationInfoV1 == null)
                    throw new TrnResourceNotFoundException(UnitOfWork.Resources, MdmProperty.Id.ToKvp(id));

                return internalMassiveOperationInfoV1;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public TrnDtoCollection SearchForReport(SwMassiveOperationV1Filters filters, TrnReportSettingsV1 settings)
        {
            throw new NotImplementedException();
        }

        public TrnDataOutcome<TrnDtoCollection> SearchForApi(SwMassiveOperationV1Filters filters, TrnSearchSettingsV1 settings)
        {
            try
            {
                settings.MaxItems = CalculateMaxItemsForComputingCompletedResults(settings.MaxItems);

                IEnumerable<SwMassiveOperationV1> items = Search(filters, settings);

                TrnDtoCollection dtoItems = items.FilterPropertiesMany(settings.Properties, UnitOfWork.Context.Data.Settings.Dto);

                return dtoItems.AdjustOutcomeWithCompletedResults(settings.MaxItems);
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        private List<SwMassiveOperationV1> Search(SwMassiveOperationV1Filters filters, TrnSearchSettingsV1 settings)
        {
            try
            {
                ValidateSearchFilters(filters);

                List<SwMassiveOperationV1> items = _repoSwMassiveOperation.Search(filters, settings);

                return items;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public List<InternalSwMassiveOperationInfoV1> InternalSearch(string userId, TrnEnumArrayFilter<TrnOperationStatus> status, int maxItems)
        {
            try
            {
                ValidateForInternalSearch(status);

                List<InternalSwMassiveOperationInfoV1> items = _repoSwMassiveOperation.InternalSearch(userId, status, maxItems);
                return items;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public void ValidateSearchFilters(SwMassiveOperationV1Filters filters)
        {
            filters.Id?.Validate(TrnFilterMode.Equal);

            filters.Kind?.Validate(TrnFilterMode.Equal);

            filters.RequestTimestamp?.Validate(new TrnFilterMode[] { TrnFilterMode.GreaterOrEqual, TrnFilterMode.LesserOrEqual, TrnFilterMode.Between }, TrnFilterMode.GreaterOrEqual);

            filters.DataCode?.Validate(TrnFilterMode.Equal);

            filters.Target?.Validate(TrnFilterMode.Equal);

            filters.Status?.Validate(TrnFilterMode.Equal);

            filters.Elapsed?.Validate(new TrnFilterMode[] { TrnFilterMode.GreaterOrEqual, TrnFilterMode.LesserOrEqual, TrnFilterMode.Between }, TrnFilterMode.GreaterOrEqual);

            filters.HasAttachment?.Validate(TrnFilterMode.Equal);
        }

        private void ValidateForInternalSearch(TrnEnumArrayFilter<TrnOperationStatus> status)
        {
            status.Validate(new TrnFilterMode[] { TrnFilterMode.Equal, TrnFilterMode.NotEqual }, TrnFilterMode.Equal);
        }

        public InternalSwMassiveOperationInfoV1 Enqueue(string pluginName, TrnOperationKind kind, TrnOperationTarget target,
                                                        UploadedUserFileInfoV1 fileInfo,
                                                        string dataType, MdmServiceKind? service,
                                                        string requestUserId, string requestOperatorId)
        {
            return BuildInternalSwMassiveOperationInfoV1<object>(pluginName, kind, target, fileInfo, dataType, service, requestUserId, requestOperatorId, null);
        }

        public InternalSwMassiveOperationInfoV1 Enqueue<T>(string pluginName, TrnOperationKind kind, TrnOperationTarget target,
                                                           UploadedUserFileInfoV1 fileInfo,
                                                           string dataType, MdmServiceKind? service,
                                                           string requestUserId, string requestOperatorId,
                                                           T entities) where T : class
        {
            return BuildInternalSwMassiveOperationInfoV1(pluginName, kind, target, fileInfo, dataType, service, requestUserId, requestOperatorId, entities);
        }

        private InternalSwMassiveOperationInfoV1 BuildInternalSwMassiveOperationInfoV1<T>(string pluginName, TrnOperationKind kind, TrnOperationTarget target,
                                                                                          UploadedUserFileInfoV1 fileInfo,
                                                                                          string dataType, MdmServiceKind? service,
                                                                                          string requestUserId, string requestOperatorId,
                                                                                          T entities) where T : class
        {
            try
            {
                if (kind == TrnOperationKind.Import)
                {
                    if (fileInfo?.Id.IsNullOrEmpty() ?? true)
                        throw new TrnMissingParameterException(UnitOfWork.Resources, MdmProperty.UploadedFileId);
                }

                var iswmo = new InternalSwMassiveOperationInfoV1();

                iswmo.CreationDate = DateTime.Now;
                iswmo.Status = TrnOperationStatus.Waiting;
                iswmo.DataType = dataType;
                iswmo.File = fileInfo.File;
                iswmo.Service = service;
                iswmo.Kind = kind;
                iswmo.OperatorId = requestOperatorId;
                iswmo.PluginCode = pluginName;
                iswmo.Target = target;
                iswmo.UserId = requestUserId;
                if (kind == TrnOperationKind.Import)
                    iswmo.SetSettings(fileInfo, UnitOfWork.Context);

                if (entities != null)
                    iswmo.Entities = entities.SerializeAsJson(UnitOfWork.Context);

                var outcome = _repoSwMassiveOperation.Create(iswmo);
                return outcome;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        private bool IsValidRow(IRow row, int maxcolumns)
        {
            if (row == null)
            {
                return false;
            }

            for (int column = 0; column < maxcolumns; column++)
            {
                XSSFCell currentCell = row.GetCell(column) as XSSFCell;
                if (currentCell != null && !string.IsNullOrEmpty(currentCell.ValueToString()))
                {
                    return true;
                }
            }

            return false;
        }

        public void ImportFileAndMoveToProcessingStatus(InternalSwMassiveOperationInfoV1 operation)
        {
            UserFileV1 file = null;

            try
            {
                UploadedUserFileInfoV1 uploadedFileInfo = operation.GetUploadedFileInfo(UnitOfWork.Context);

                file = UnitOfWork.Framework.LoadUserFile(uploadedFileInfo.Id);

                Dictionary<int, List<KeyValuePair<string, object>>> processableLines = new();

                _repoSwMassiveOperation.DeleteProcessingItems(operation.Id);

                int rowCount = 0;

                switch (operation.File.Kind.Value)
                {
                    case TrnWebApiFileKind.Excel:
                        {
                            processableLines = SwMassiveOperationV1Helper.ImportedFileReader(file);
                            rowCount = processableLines.Count();
                        }
                        break;

                    case TrnWebApiFileKind.Csv:

                        List<string> allRows = SwMassiveOperationV1Helper.CsvRows(file.Content);

                        List<string> headerColumns = SwMassiveOperationV1Helper.CsvHeaderColumns(allRows);

                        if ((headerColumns.Count() != 0) && (allRows.Count() != 0))
                        {
                            foreach (var row in allRows.Skip(1))
                            {
                                List<KeyValuePair<string, object>> rowColumns = new();

                                List<string> cells = SwMassiveOperationV1Helper.CsvCells(row);

                                int rowKeysCounter = 0;

                                foreach (var cell in cells)
                                {
                                    rowColumns.Add(new KeyValuePair<string, object>(headerColumns[rowKeysCounter], cell));
                                    rowKeysCounter++;
                                }

                                processableLines.Add(rowCount, rowColumns);

                                rowCount++;
                            }
                        }
                        break;

                    default:
                        throw new NotImplementedException($"{nameof(TrnWebApiFileKind)}: {operation.File.Kind.Value}");
                }

                InternalSwMassiveOperationInfoImportItemV1 processingItem = new();
                processingItem.Status = MdmMassiveOperationImportDataFileStatusKind.Waiting;
                processingItem.CreationDate = DateTime.Now;

                if (rowCount == 0)
                    throw new TrnResourceNotFoundException(UnitOfWork.Resources, $"No items found for operation {operation.Id}");

                foreach (var line in processableLines)
                {
                    switch (operation.DataType)
                    {
                        case MdmOperationDataType.ImportSecuritykeys:
                            processingItem.Data = DeviceSecurityKeysV1HesTerranovaHelper.EncryptDeviceSecurityFields(line.Value, UnitOfWork.Encryptor).SerializeAsJson(UnitOfWork.Context);
                            break;

                        case MdmOperationDataType.CheckSecuritykeys:
                            processingItem.Data = DeviceSecurityKeysV1HesTerranovaHelper.EncryptDeviceSecurityFields(line.Value, UnitOfWork.Encryptor).SerializeAsJson(UnitOfWork.Context);
                            break;

                        case MdmOperationDataType.WorkForceDataReading:
                            processingItem.Data = MassiveWorkForceDataReadingOrderHelperV1.EncryptWorkForceDataReadingOrderFields(line.Value, UnitOfWork.Encryptor).SerializeAsJson(UnitOfWork.Context);
                            break;

                        default:
                            processingItem.Data = line.Value.SerializeAsJson(UnitOfWork.Context);
                            break;
                    }

                    _repoSwMassiveOperation.CreateProcessingItem(operation.Id, line.Key, processingItem);
                }

                operation.Status = TrnOperationStatus.Processing;
                operation.TotalNumberRow = rowCount;
                operation.ProcessedNumberRow = 0;

                _repoSwMassiveOperation.Update(operation);
            }
            catch (Exception ex)
            {
                _ = ex;
                throw;
            }
            finally
            {
                try
                {
                    if (file?.ContentStream != null)
                    {
                        file.ContentStream.Dispose();
                    }
                }
                catch (Exception)
                {
                    //nothign to do here
                }
            }
        }

        public void GenerateReportAndCompleteOperation(InternalSwMassiveOperationInfoV1 operation)
        {
            TrnWebApiFile file = null;

            try
            {
                //LOAD ELEMENTS, Generate Report, change status in complete and remove Elements
                XSSFWorkbook workbook = new();
                ISheet sheet = workbook.CreateSheet();

                var elements = _repoSwMassiveOperation.SearchProcessingItems(operation.Id);

                switch (operation.DataType)
                {
                    case MdmOperationDataType.ImportSecuritykeys:
                        elements.ForEach(item => item.File = DeviceSecurityKeysV1HesTerranovaHelper.HideDeviceSecurityFields(item.File));
                        break;

                    case MdmOperationDataType.CheckSecuritykeys:
                        elements.ForEach(item => item.File = DeviceSecurityKeysV1HesTerranovaHelper.HideDeviceSecurityFields(item.File));
                        break;

                    case MdmOperationDataType.WorkForceDataReading:
                        elements.ForEach(item => item.File = MassiveWorkForceDataReadingOrderHelperV1.HideWorkForceDataReadingOrderFields(item.File));
                        break;
                }

                int rowIndex = 0;

                if (elements.Count > 0)
                {
                    IRow row = sheet.CreateRow(rowIndex);

                    ICell status = row.CreateCell(row.Cells.Count);
                    status.SetCellValue(UnitOfWork.Context.Resources.GetResource("Status", UnitOfWork.Context.User.GetCultureInfo()));

                    ICell msg = row.CreateCell(row.Cells.Count);
                    msg.SetCellValue(UnitOfWork.Context.Resources.GetResource("Errors", UnitOfWork.Context.User.GetCultureInfo()));

                    var header = elements[0];

                    for (int i = 0; i < header.File.Count; i++)
                    {
                        ICell cell = row.CreateCell(row.Cells.Count);
                        string value = header.File[i].Key;
                        cell.SetCellValue(value);
                    }
                }

                foreach (var item in elements)
                {
                    rowIndex += 1;
                    IRow row = sheet.CreateRow(rowIndex);

                    ICell status = row.CreateCell(row.Cells.Count);
                    status.SetCellValue(item.Status.ToString());

                    ICell msg = row.CreateCell(row.Cells.Count);
                    msg.SetCellValue(item.ErrorMessage);

                    for (int i = 0; i < item.File.Count; i++)
                    {
                        ICell cell = row.CreateCell(row.Cells.Count);
                        string value = item.File[i].Value;
                        cell.SetCellValue(value);
                    }
                }

                using (MemoryStream msTempWorkbook = new MemoryStream())
                {
                    workbook.Write(msTempWorkbook);

                    file = new TrnWebApiFile();

                    file.ContentStream = new MemoryStream(msTempWorkbook.ToArray());
                    file.Kind = TrnWebApiFileKind.Excel;
                    file.Name = Guid.NewGuid().ToString() + ".xlsx";

                    var reportFile = UnitOfWork.Framework.SaveUserFile(file);

                    operation.File = new TrnWebApiFileInfo() { Name = reportFile.Name, Kind = reportFile.Kind };
                    operation.Elapsed = (DateTime.Now - operation.CreationDate);
                    operation.Status = TrnOperationStatus.ProcessedWithSuccess; // elements.Where(x => x.Status == MdmMassiveOperationImportDataFileStatusKind.Error).Count() > 0 ? TrnOperationStatus.ProcessedWithError : TrnOperationStatus.ProcessedWithSuccess;
                }
                UnitOfWork.Transactional(inTransaction =>
                {
                    _repoSwMassiveOperation.Update(operation);
                    _repoSwMassiveOperation.DeleteProcessingItems(operation.Id);
                });
            }
            catch (Exception ex)
            {
                _ = ex;
                throw;
            }
            finally
            {
                try
                {
                    if (file?.ContentStream != null)
                    {
                        file.ContentStream.Dispose();
                    }
                }
                catch (Exception)
                {
                    //nothign to do here
                }
            }
        }

        public List<InternalSwMassiveOperationInfoV1> SearchImportKindItems(TrnOperationStatus status, int maxItems)
        {
            try
            {
                return _repoSwMassiveOperation.SearchImportKindItems(status, maxItems);
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public InternalSwMassiveOperationInfoV1 GetFirstWithElementInProgress()
        {
            try
            {
                return _repoSwMassiveOperation.GetFirstWithProcessingItemsInProgress();
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public List<InternalSwMassiveOperationInfoImportItemV1> MarkProcessingItems(InternalSwMassiveOperationInfoV1 dto, MdmMassiveOperationImportDataFileStatusKind status, int maxItems)
        {
            try
            {
                long marker = GetNewNumericProcessingMarker();
                return _repoSwMassiveOperation.MarkProcessingItems(marker, dto, status, maxItems);
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public int ChangeProcessingItemsStatusByMarker(long marker, MdmMassiveOperationImportDataFileStatusKind currentStatus, MdmMassiveOperationImportDataFileStatusKind newStatus)
        {
            try
            {
                var affectedRows = _repoSwMassiveOperation.ChangeProcessingItemsStatusByMarker(marker, currentStatus, newStatus);
                return affectedRows;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public int ChangeStatusItemInfo(string id, MdmMassiveOperationImportDataFileStatusKind newStatus, string message)
        {
            try
            {
                var affectedRows = _repoSwMassiveOperation.ChangeStatusInfo(id, newStatus, message);
                return affectedRows;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public int MassiveOperationUpdateProgress(string id)
        {
            try
            {
                var affectedRows = _repoSwMassiveOperation.CalculateProcessingInfo(id);
                return affectedRows;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public bool ChangeStatusInfo(string id, TrnOperationStatus currentStatus, TrnOperationStatus requestedStatus, string message)
        {
            try
            {
                var affectedRows = _repoSwMassiveOperation.ChangeStatus(id, currentStatus, requestedStatus, message);
                return affectedRows > 0;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public bool DeleteProcessingItems(string swMassiveOperationId)
        {
            try
            {
                var affectedRows = _repoSwMassiveOperation.DeleteProcessingItems(swMassiveOperationId);
                return affectedRows > 0;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public bool CleanupMassiveOperations()
        {
            try
            {
                long cleanupTag = GetCleanupNumericProcessingMarker();
                _repoSwMassiveOperation.CleanupMassiveOperations(cleanupTag);
                return true;
            }
            catch (Exception ex)
            {
                UnitOfWork.Logger.WriteError(ex);
                throw;
            }
        }

        public bool IsExpired(InternalSwMassiveOperationInfoV1 operation, int maxValidityDays)
        {
            return operation.CreationDate < DateTime.Now.AddDays(-maxValidityDays);
        }
    }
}