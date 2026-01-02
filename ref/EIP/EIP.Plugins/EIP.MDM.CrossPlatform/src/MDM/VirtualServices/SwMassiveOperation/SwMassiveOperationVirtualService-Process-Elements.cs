using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.SwMassiveOperations;

namespace Terranova.EIP.Plugin.MDM.VirtualServices.SwMassiveOperation
{
    public partial class SwMassiveOperationVirtualServiceUnitOfWork
    {
        public async Task ManagePendingRequestsAsync(CancellationToken cancellationToken, Action onFileProcessed = null)
        {
            while (true)
            {
                try
                {
                    cancellationToken.ThrowIfCancellationRequested();

                    using (ISwMassiveOperationV1UnitOfWork uowFile = DependencyResolverV1.GetSwMassiveOperationV1UnitOfWork(Context))
                    {
                        using (HoldConnection())
                        {
                            try
                            {
                                cancellationToken.ThrowIfCancellationRequested();

                                //NB this procedure not working in multi thread mode. to work in multi thread it is necessary to implement PTAG

                                List<InternalSwMassiveOperationInfoV1> operations = uowFile.SwMassiveOperationV1Service.SearchImportKindItems(TrnOperationStatus.Waiting, MaxItemsPerIterationForManagePendingRequests);

                                foreach (var waitingOperation in operations)
                                {
                                    cancellationToken.ThrowIfCancellationRequested();

                                    try
                                    {
                                        if (uowFile.SwMassiveOperationV1Service.IsExpired(waitingOperation, MaxValidityDays))
                                        {
                                            await uowFile.TransactionalAsync(inTransaction =>
                                            {
                                                if (uowFile.SwMassiveOperationV1Service.ChangeStatusInfo(waitingOperation.Id, waitingOperation.Status.Value, TrnOperationStatus.Canceled, TimeoutOperationMessage))
                                                    uowFile.SwMassiveOperationV1Service.DeleteProcessingItems(waitingOperation.Id);

                                                return Task.CompletedTask;
                                            })
                                            .ConfigureAwait(false);
                                            continue;
                                        }

                                        var operationUserContext = CreateMdmContext(waitingOperation.UserId);

                                        using (var uowFileOperation = DependencyResolverV1.GetSwMassiveOperationV1UnitOfWork(operationUserContext))
                                        {
                                            if (!uowFileOperation.UserFileV1Service.Exists(waitingOperation.GetUploadedFileInfo(uowFileOperation.Context).Id))
                                                continue;

                                            uowFileOperation.Context.User.Acquire(GetMdmUser(waitingOperation.UserId, uowFile.Context));
                                            CheckCurrentUserAndAcquireItV1(uowFileOperation, operationUserContext.User.OperatorCode, null, operationUserContext.User.OperatorId);

                                            try
                                            {
                                                uowFileOperation.SwMassiveOperationV1Service.ImportFileAndMoveToProcessingStatus(waitingOperation);
                                                MassiveOperationBroadcastClient(uowFileOperation, waitingOperation);
                                            }
                                            catch (Exception)
                                            {
                                                if (uowFile.ConnectionState == TrnConnectionState.Open)
                                                    waitingOperation.Status = TrnOperationStatus.ProcessedWithError;

                                                MassiveOperationBroadcastClient(uowFileOperation, waitingOperation);
                                                throw;
                                            }
                                        }
                                    }
                                    catch (Exception ex)
                                    {
                                        Logger.WriteError(ex);

                                        if (uowFile.ConnectionState != TrnConnectionState.Open)
                                            throw;

                                        if (uowFile.SwMassiveOperationV1Service.ChangeStatusInfo(waitingOperation.Id, TrnOperationStatus.Waiting, TrnOperationStatus.ProcessedWithError, ex.Message))
                                        {
                                            uowFile.SwMassiveOperationV1Service.DeleteProcessingItems(waitingOperation.Id);
                                        }
                                    }
                                }

                                operations = uowFile.SwMassiveOperationV1Service.SearchImportKindItems(TrnOperationStatus.Processing, MaxItemsPerIterationForManagePendingRequests);

                                foreach (var processingOperation in operations)
                                {
                                    cancellationToken.ThrowIfCancellationRequested();

                                    try
                                    {
                                        if (uowFile.SwMassiveOperationV1Service.IsExpired(processingOperation, MaxValidityDays))
                                        {
                                            await uowFile.TransactionalAsync(inTransaction =>
                                            {
                                                if (uowFile.SwMassiveOperationV1Service.ChangeStatusInfo(processingOperation.Id, processingOperation.Status.Value, TrnOperationStatus.Canceled, TimeoutOperationMessage))
                                                    uowFile.SwMassiveOperationV1Service.DeleteProcessingItems(processingOperation.Id);

                                                return Task.CompletedTask;
                                            })
                                            .ConfigureAwait(false);
                                            continue;
                                        }

                                        var mdmContext = CreateMdmContext(processingOperation.UserId);

                                        //Remove if(operation.TotalNumberRow == operation.ProcessedNumberRow) when context management is fixed. Added to avoid login and creation unitofwork if massive import is not complited
                                        if (processingOperation.TotalNumberRow == processingOperation.ProcessedNumberRow)
                                        {
                                            using (var uowFileOperation = DependencyResolverV1.GetSwMassiveOperationV1UnitOfWork(mdmContext))
                                            {
                                                if (!uowFileOperation.UserFileV1Service.Exists(processingOperation.GetUploadedFileInfo(uowFileOperation.Context).Id))
                                                    continue;

                                                uowFileOperation.Context.User.Acquire(GetMdmUser(processingOperation.UserId, uowFile.Context));
                                                CheckCurrentUserAndAcquireItV1(uowFileOperation, mdmContext.User.OperatorCode, null, processingOperation.OperatorId);

                                                try
                                                {
                                                    await FinalizeDataRequestsAsync(processingOperation);
                                                    uowFileOperation.SwMassiveOperationV1Service.GenerateReportAndCompleteOperation(processingOperation);
                                                    MassiveOperationBroadcastClient(uowFileOperation, processingOperation);
                                                }
                                                catch (Exception)
                                                {
                                                    if (uowFile.ConnectionState == TrnConnectionState.Open)
                                                        processingOperation.Status = TrnOperationStatus.ProcessedWithError;

                                                    MassiveOperationBroadcastClient(uowFileOperation, processingOperation);
                                                    throw;
                                                }
                                            }
                                        }
                                        else
                                        {
                                            MassiveOperationBroadcastClient(uowFile, processingOperation);
                                        }
                                    }
                                    catch (Exception ex)
                                    {
                                        Logger.WriteError(ex);

                                        if (uowFile.ConnectionState != TrnConnectionState.Open)
                                            throw;

                                        if (uowFile.SwMassiveOperationV1Service.ChangeStatusInfo(processingOperation.Id, TrnOperationStatus.Processing, TrnOperationStatus.ProcessedWithError, ex.Message))
                                        {
                                            uowFile.SwMassiveOperationV1Service.DeleteProcessingItems(processingOperation.Id);
                                        }
                                    }
                                }

                                uowFile.SwMassiveOperationV1Service.CleanupMassiveOperations();

                                onFileProcessed?.Invoke();
                            }
                            catch (OperationCanceledException ex)
                            {
                                _ = ex;
                                throw;
                                //nothing to do here
                            }
                            catch (Exception ex)
                            {
                                Logger.WriteError(ex);

                                if (uowFile.ConnectionState != TrnConnectionState.Open)
                                {
                                    Logger.WriteDebug($"Massive operation import - Wait for connection");

                                    await ConnectAndWaitAsync(PauseAfterConnectionFailInterval, cancellationToken).ConfigureAwait(false);

                                    cancellationToken.ThrowIfCancellationRequested();
                                }

                                //Check if there was a fatal error (the service must be stopped) or you want to continue working
                            }
                        }
                    }

                    await Task.Delay(QueueCycleTimeIntervalForManagePendingRequests).ConfigureAwait(false);
                }
                catch (OperationCanceledException ex)
                {
                    _ = ex;
                    break;
                }
                catch (Exception ex)
                {
                    Logger.WriteError(ex);
                    await Task.Delay(QueueCycleTimeIntervalForManagePendingRequests).ConfigureAwait(false);
                }
            }
        }
    }
}