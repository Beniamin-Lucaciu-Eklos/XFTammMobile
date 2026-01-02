using System;
using System.Threading;
using System.Threading.Tasks;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.Devices.Security;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.SwMassiveOperations;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkForceDataReadingOrders;
using Terranova.EIP.Plugin.MDM.Abstractions.V1.WorkForceOrders;
using Terranova.EIP.Plugin.MDM.BL.Services.V1.WorkForceOrders;
using Terranova.EIP.Plugin.MDM.BL.Services.V1.WorkOrders;
using Terranova.EIP.Plugin.MDM.BL.UnitsOfWork.V1;

namespace Terranova.EIP.Plugin.MDM.VirtualServices.SwMassiveOperation
{
    public partial class SwMassiveOperationVirtualServiceUnitOfWork
    {
        public async Task ProcessDataRequestsAsync(CancellationToken cancellationToken, Action onFileProcessed = null)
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

                                int currentIterations = 0;
                                bool continueOperation = true;

                                while (continueOperation)
                                {
                                    cancellationToken.ThrowIfCancellationRequested();

                                    try
                                    {
                                        InternalSwMassiveOperationInfoV1 operation = uowFile.SwMassiveOperationV1Service.GetFirstWithElementInProgress();

                                        if (operation != null)
                                        {
                                            switch (operation.DataType)
                                            {
                                                case MdmOperationDataType.ImportMassiveWorkForceOrder:
                                                    {
                                                        var mdmContext = CreateMdmContext(operation.UserId);
                                                        using (WorkOrderV1UnitOfWork uow = DependencyResolverV1.GetWorkOrdersV1UnitOfWork(mdmContext))
                                                        {
                                                            uow.Context.User.Acquire(GetMdmUser(operation.UserId, uowFile.Context));
                                                            CheckCurrentUserAndAcquireItV1(uow, mdmContext.User.OperatorCode, null, operation.OperatorId);

                                                            ProcessInProgressOperation(operation, uowFile, (massiveOperation, file, preProcessData) =>
                                                            {
                                                                uow.WorkOrderV1Service.AppendMassiveOperationPreProcessData(massiveOperation, file, preProcessData);
                                                            },
                                                            (massiveOperation, file, preProcessData) =>
                                                            {
                                                                InternalSwMassiveOperationInfoImportItemV1 result = uow.WorkOrderV1Service.ElaborateMassiveOperation(massiveOperation, file, preProcessData);
                                                                return result;
                                                            }, MaxIterationsForProcessDataRequests, MaxItemsPerIterationForProcessDataRequests, cancellationToken);
                                                        }
                                                    }
                                                    break;

                                                case MdmOperationDataType.ImportSecuritykeys:
                                                    {
                                                        var mdmContext = CreateMdmContext(operation.UserId);

                                                        using (MdmV1UnitOfWork uow = DependencyResolverV1.GetMdmV1UnitOfWork(mdmContext))
                                                        {
                                                            uow.Context.User.Acquire(GetMdmUser(operation.UserId, uowFile.Context));

                                                            CheckCurrentUserAndAcquireItV1(uow, mdmContext.User.OperatorCode, null, operation.OperatorId);

                                                            ProcessInProgressOperation(operation, uowFile, (massiveOperation, massiveOperationItem, preProcessData) =>
                                                            {
                                                                massiveOperationItem.ForEach(item => item.File = DeviceSecurityKeysV1HesTerranovaHelper.DecryptDeviceSecurityFields(item.File, uow.Encryptor));
                                                            },

                                                            (massiveOperation, massiveOperationItem, preProcessData) =>
                                                            {
                                                                InternalSwMassiveOperationInfoImportItemV1 result = uow.Telemanagement.ImportDeviceSecurityKeys(massiveOperation, massiveOperationItem, preProcessData);

                                                                return result;
                                                            },

                                                            MaxIterationsForProcessDataRequests, MaxItemsPerIterationForProcessDataRequests, cancellationToken);
                                                        }
                                                    }
                                                    break;

                                                case MdmOperationDataType.CheckSecuritykeys:
                                                    {
                                                        var mdmContext = CreateMdmContext(operation.UserId);

                                                        using (MdmV1UnitOfWork uow = DependencyResolverV1.GetMdmV1UnitOfWork(mdmContext))
                                                        {
                                                            uow.Context.User.Acquire(GetMdmUser(operation.UserId, uowFile.Context));

                                                            CheckCurrentUserAndAcquireItV1(uow, mdmContext.User.OperatorCode, null, operation.OperatorId);

                                                            ProcessInProgressOperation(operation, uowFile, (massiveOperation, massiveOperationItem, preProcessData) =>
                                                            {
                                                                massiveOperationItem.ForEach(item => item.File = DeviceSecurityKeysV1HesTerranovaHelper.DecryptDeviceSecurityFields(item.File, uow.Encryptor));
                                                            },

                                                            (massiveOperation, massiveOperationItem, preProcessData) =>
                                                            {
                                                                InternalSwMassiveOperationInfoImportItemV1 result = uow.Telemanagement.CheckDeviceSecurityKeys(massiveOperation, massiveOperationItem, preProcessData);

                                                                return result;
                                                            },

                                                            MaxIterationsForProcessDataRequests, MaxItemsPerIterationForProcessDataRequests, cancellationToken);
                                                        }
                                                    }
                                                    break;

                                                case MdmOperationDataType.WorkForceDataReading:
                                                    {
                                                        var mdmContext = CreateMdmContext(operation.UserId);

                                                        using (IMassiveWorkForceDataReadingOrderV1UnitOfWork uow = DependencyResolverV1.GetMassiveWorkForceDataReadingOrderV1UnitOfWork(mdmContext))
                                                        {
                                                            uow.Context.User.Acquire(GetMdmUser(operation.UserId, uowFile.Context));

                                                            CheckCurrentUserAndAcquireItV1(uow, mdmContext.User.OperatorCode, null, operation.OperatorId);

                                                            ProcessInProgressOperation(operation, uowFile, (massiveOperation, massiveOperationItem, preProcessData) =>
                                                            {
                                                                massiveOperationItem.ForEach(item => item.File = MassiveWorkForceDataReadingOrderHelperV1.DecryptWorkForceDataReadingOrderFields(item.File, uow.Encryptor));
                                                            },

                                                            (massiveOperation, massiveOperationItem, preProcessData) =>
                                                            {
                                                                InternalSwMassiveOperationInfoImportItemV1 result = uow.WorkForceDataReadingOrderV1Service.ImportMassiveOperationItem(massiveOperation, massiveOperationItem, preProcessData);

                                                                return result;
                                                            },

                                                            MaxIterationsForProcessDataRequests, MaxItemsPerIterationForProcessDataRequests, cancellationToken);
                                                        }
                                                    }
                                                    break;

                                                default:
                                                    break;
                                            }
                                        }

                                        currentIterations = ++currentIterations;
                                        continueOperation = currentIterations <= MaxIterationsForProcessDataRequests && operation != null;
                                    }
                                    catch (Exception ex)
                                    {
                                        Logger.WriteError(ex);

                                        if (uowFile.ConnectionState != TrnConnectionState.Open)
                                            throw;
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

                    await Task.Delay(QueueCycleTimeIntervalForProcessDataRequests).ConfigureAwait(false);
                }
                catch (OperationCanceledException)
                {
                    break;
                }
                catch (Exception ex)
                {
                    Logger.WriteError(ex);
                    await Task.Delay(QueueCycleTimeIntervalForProcessDataRequests).ConfigureAwait(false);
                }
            }
        }
    }
}