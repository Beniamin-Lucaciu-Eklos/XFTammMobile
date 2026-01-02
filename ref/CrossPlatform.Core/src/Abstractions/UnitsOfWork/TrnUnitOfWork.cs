using System;
using System.Data;
using System.Diagnostics.CodeAnalysis;
using System.Threading;
using System.Threading.Tasks;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.CrossPlatform.Core.Abstractions.Resources;
using Terranova.CrossPlatform.Core.Abstractions.Security;
using Terranova.CrossPlatform.Core.Diagnostics;

namespace Terranova.CrossPlatform.Core.Abstractions.UnitsOfWork
{
    public interface ITrnUnitOfWork : IDisposable
    {
        string Id { get; }
        string Name { get; set; }

        ITrnContext Context { get; }

        void CheckCurrentUserAndAcquireIt(string operatorCode, string token, string operatorId, string operatorName);

        ITrnLogger Logger { get; }
        ITrnMetrics Metrics { get; }
        ITrnTraces Traces { get; }
        ITrnHealth Health { get; }

        ITrnTextEncryptor Encryptor { get; }
        ITrnResourcesService Resources { get; }

        ITrnQueryBuilder CreateQueryBuilder();
        ITrnQueryBuilder CreateQueryBuilder(int timeout);

        ITrnConnectionHolder HoldConnection();
        ITrnConnectionHolder GetProxy();

        Task<bool> ConnectAndWaitAsync(TimeSpan pollingInterval, CancellationToken cancellationToken, Action<Exception> onError = null);

        TrnConnectionState ConnectionState { get; }
        void CloseConnection();
        void ThrowIfNotConnected();

        bool IsTransactionActive { get; }

        void BeginTransaction(IsolationLevel? il);
        void RollbackTransaction();

        Task<bool> TransactionalAsync(Func<TransactionalBehaviours, Task> inTransaction, IsolationLevel? il = null);
        bool Transactional(Action<TransactionalBehaviours> inTransaction, IsolationLevel? il = null);

        Task<bool> TransactionalAsync(Func<TransactionalBehaviours, Task> inTransaction, Func<TransactionalBehaviours,
                                        Task> afterCommit, IsolationLevel? il = null);
        bool Transactional(Action<TransactionalBehaviours> inTransaction, Action<TransactionalBehaviours> afterCommit,
                                        IsolationLevel? il = null);

        Task<bool> TransactionalAsync(Func<TransactionalBehaviours, Task> inTransaction, Func<TransactionalBehaviours, Task> afterCommit,
                                        Func<AfterRollbackByErrorBehaviours, Task> afterRollbackByError, IsolationLevel? il = null);
        bool Transactional(Action<TransactionalBehaviours> inTransaction, Action<TransactionalBehaviours> afterCommit,
                            Action<AfterRollbackByErrorBehaviours> afterRollbackByError, IsolationLevel? il = null);

        Task<bool> TransactionalAsync(Func<TransactionalBehaviours, Task> inTransaction, Func<TransactionalBehaviours, Task> afterCommit,
                                        Func<AfterRollbackByErrorBehaviours, Task> afterRollbackByError,
                                        Func<AfterRollbackBehaviours, Task> afterRollback,
                                        IsolationLevel? il = null);
        bool Transactional(Action<TransactionalBehaviours> inTransaction, Action<TransactionalBehaviours> afterCommit,
                            Action<AfterRollbackByErrorBehaviours> afterRollbackByError, Action<AfterRollbackBehaviours> afterRollback,
                            IsolationLevel? il = null);

        int FastQueryTimeout { get; }
        int SlowQueryTimeout { get; }
    }

    public interface ITrnUnitOfWork<TContext> : ITrnUnitOfWork,
                                                ITrnDIDependent<TContext>,
                                                ITrnDIDependent<ITrnUnitOfWork<TContext>>
        where TContext : ITrnContext
    {
        new TContext Context { get; }
    }

    [ExcludeFromCodeCoverage]
    public abstract class TrnUnitOfWork<TContext> : ITrnUnitOfWork<TContext>
        where TContext : ITrnContext
    {
        private ITrnUnitOfWork<TContext> _parent;
        private ITrnConnectionHolder _connectionHolder;

        public virtual void Use(Lazy<TContext> dependency)
        {
            Use(dependency.Value);
        }

        public virtual void Use(TContext context)
        {
            _parent = null;

            Context = TrnGuard.ThrowIfNull(context, nameof(context));

            Initialize();
        }

        public virtual void Use(Lazy<ITrnUnitOfWork<TContext>> dependency)
        {
            Use(dependency.Value);
        }

        public virtual void Use(ITrnUnitOfWork<TContext> parent)
        {
            _parent = TrnGuard.ThrowIfNull(parent, nameof(parent));

            Context = _parent.Context;

            Initialize();
        }

        protected virtual void Initialize()
        {
            Id = Guid.NewGuid().ToString("N");
        }

        public abstract void CheckCurrentUserAndAcquireIt(string operatorCode, string token, string operatorId, string operatorName);

        public virtual ITrnConnectionHolder GetProxy()
        {
            return new TrnConnectionProxy(HoldConnection());
        }

        public virtual ITrnConnectionHolder HoldConnection()
        {
            if (!IsConnectionHolderValid)
            {
                CreateConnectionHolderIfNeeded();
                return _connectionHolder;
            }
            else
                return new TrnConnectionProxy(_connectionHolder);
        }

        protected virtual bool IsConnectionHolderValid => _connectionHolder?.Connection is not null;

        protected virtual void CreateConnectionHolderIfNeeded()
        {
            if (!IsConnectionHolderValid)
            {
                if (_parent is not null)
                {
                    _connectionHolder = _parent.GetProxy();
                }
                else
                {
                    var connection = Context.Data.CreateConnection();
                    connection.Open();

                    _connectionHolder = new TrnConnectionHolder(connection, Logger);
                }
            }
        }

        public virtual async Task<bool> ConnectAndWaitAsync(TimeSpan pollingInterval, CancellationToken cancellationToken, Action<Exception> onError = null)
        {
            while (true)
            {
                try
                {
                    cancellationToken.ThrowIfCancellationRequested();

                    SafeDisposeConnectionHolder();

                    CreateConnectionHolderIfNeeded();

                    if (ConnectionState == TrnConnectionState.Open)
                        return true;

                    throw new DataException($"Connection state: {ConnectionState}");
                }
                catch (Exception ex)
                {
                    onError?.Invoke(ex);
                    SafeDisposeConnectionHolder();

                    if (cancellationToken.IsCancellationRequested)
                        return false;
                }

                try
                {
                    await Task.Delay(pollingInterval, cancellationToken).ConfigureAwait(false);
                }
                catch
                {
                    return false;
                }
            }
        }

        public virtual void CloseConnection()
        {
            SafeDisposeConnectionHolder();
        }

        public virtual void ThrowIfNotConnected()
        {
            if (ConnectionState != TrnConnectionState.Open)
                throw new TrnCommunicationException("No connection available");
        }

        public virtual TrnConnectionState ConnectionState => _connectionHolder?.GetConnectionState() ?? TrnConnectionState.NotCreated;

        protected virtual void SafeDisposeConnectionHolder()
        {
            try
            {
                _connectionHolder?.Dispose();
            }
            catch (Exception ex)
            {
                Context.Logger.WriteDebug(ex);
            }
            finally
            {
                _connectionHolder = null;
            }
        }

        public virtual void BeginTransaction(IsolationLevel? il)
        {
            _connectionHolder.BeginTransaction(il);
        }

        public virtual void RollbackTransaction()
        {
            _connectionHolder?.RollbackTransaction();
        }

        public virtual bool IsTransactionActive => _connectionHolder?.IsTransactionActive ?? false;

        public virtual Task<bool> TransactionalAsync(Func<TransactionalBehaviours, Task> inTransaction, IsolationLevel? il = null)
        {
            return TransactionalCoreAsync(inTransaction, null, null, null, il);
        }

        public virtual bool Transactional(Action<TransactionalBehaviours> inTransaction, IsolationLevel? il = null)
        {
            return Transactional(inTransaction, null, null, null, il);
        }

        public virtual Task<bool> TransactionalAsync(Func<TransactionalBehaviours, Task> inTransaction,
                                                        Func<TransactionalBehaviours, Task> afterCommit,
                                                        IsolationLevel? il = null)
        {
            return TransactionalCoreAsync(inTransaction, afterCommit, null, null, il);
        }

        public virtual bool Transactional(Action<TransactionalBehaviours> inTransaction,
                                    Action<TransactionalBehaviours> afterCommit,
                                    IsolationLevel? il = null)
        {
            return Transactional(inTransaction, afterCommit, null, null, il);
        }

        public virtual Task<bool> TransactionalAsync(Func<TransactionalBehaviours, Task> inTransaction,
                                                        Func<TransactionalBehaviours, Task> afterCommit,
                                                        Func<AfterRollbackByErrorBehaviours, Task> afterRollbackByError,
                                                        IsolationLevel? il = null)
        {
            return TransactionalCoreAsync(inTransaction, afterCommit, afterRollbackByError, null, il);
        }

        public virtual bool Transactional(Action<TransactionalBehaviours> inTransaction,
                                    Action<TransactionalBehaviours> afterCommit,
                                    Action<AfterRollbackByErrorBehaviours> afterRollbackByError,
                                    IsolationLevel? il = null)
        {
            return Transactional(inTransaction, afterCommit, afterRollbackByError, null, il);
        }

        public virtual Task<bool> TransactionalAsync(Func<TransactionalBehaviours, Task> inTransaction,
                                                        Func<TransactionalBehaviours, Task> afterCommit,
                                                        Func<AfterRollbackByErrorBehaviours, Task> afterRollbackByError,
                                                        Func<AfterRollbackBehaviours, Task> afterRollback,
                                                        IsolationLevel? il = null)
        {
            return TransactionalCoreAsync(inTransaction, afterCommit, afterRollbackByError, afterRollback, il);
        }

        public virtual bool Transactional(Action<TransactionalBehaviours> inTransaction,
                                        Action<TransactionalBehaviours> afterCommit,
                                        Action<AfterRollbackByErrorBehaviours> afterRollbackByError,
                                        Action<AfterRollbackBehaviours> afterRollback,
                                        IsolationLevel? il = null)
        {
            Action<TransactionalBehaviours> fInTransaction = b =>
            {
                inTransaction?.Invoke(b);
            };

            Action<TransactionalBehaviours> fAfterCommit = b =>
            {
                afterCommit?.Invoke(b);
            };

            Action<AfterRollbackByErrorBehaviours> fAfterRollbackByError = b =>
            {
                afterRollbackByError?.Invoke(b);
            };

            Action<AfterRollbackBehaviours> fAfterRollback = b =>
            {
                afterRollback?.Invoke(b);
            };

            return TransactionalCore(fInTransaction, fAfterCommit, fAfterRollbackByError, fAfterRollback, il);
        }

        protected virtual bool TransactionalCore(Action<TransactionalBehaviours> inTransaction,
                                                 Action<TransactionalBehaviours> afterCommit,
                                                 Action<AfterRollbackByErrorBehaviours> afterRollbackByError,
                                                 Action<AfterRollbackBehaviours> afterRollback,
                                                 IsolationLevel? il = null)
        {

            if (inTransaction is null)
                throw new ArgumentNullException(nameof(inTransaction));

            bool wasTransactionActive = false;
            try
            {
                bool cancel = false;
                bool isRollbacked = false;
                var inTransactionBehaviours = new TransactionalBehaviours();
                try
                {
                    CreateConnectionHolderIfNeeded();

                    wasTransactionActive = IsTransactionActive;

                    if (!wasTransactionActive)
                        BeginTransaction(il);

                    inTransaction(inTransactionBehaviours);
                    cancel = inTransactionBehaviours.Cancel;

                    if (!wasTransactionActive)
                    {
                        if (!cancel)
                            _connectionHolder.CommitTransaction();
                        else
                        {
                            RollbackTransaction();
                            isRollbacked = true;
                            PerformAfterRollbackIfNeeded(afterRollback, Context.Logger);
                        }
                    }
                }
                catch (Exception ex)
                {
                    Context.Logger.WriteError(ex);

                    cancel = true;

                    if (!wasTransactionActive)
                    {
                        if (!isRollbacked)
                        {
                            _connectionHolder?.RollbackTransaction();
                        }

                        PerformAfterRollbackByErrorIfNeeded(afterRollbackByError, ex, Context.Logger);
                    }

                    if (!inTransactionBehaviours.IsRethrowDisabled)
                        throw;
                }

                if (!cancel)
                {
                    var afterCommitBehaviours = PerformAfterCommitIfNeeded(afterCommit, Context.Logger);
                    cancel = afterCommitBehaviours.Cancel;
                }

                return !cancel;
            }
            finally
            {
                try
                {
                    if (!wasTransactionActive)
                    {
                        _connectionHolder?.DisposeTransaction();
                    }
                }
                catch
                {
                    //nothing to do here
                }
            }
        }

        protected virtual async Task<bool> TransactionalCoreAsync(Func<TransactionalBehaviours, Task> inTransaction,
                                                           Func<TransactionalBehaviours, Task> afterCommit,
                                                           Func<AfterRollbackByErrorBehaviours, Task> afterRollbackByError,
                                                           Func<AfterRollbackBehaviours, Task> afterRollback,
                                                           IsolationLevel? il = null)
        {

            if (inTransaction is null)
                throw new ArgumentNullException(nameof(inTransaction));

            bool wasTransactionActive = false;
            try
            {
                bool cancel = false;
                bool isRollbacked = false;
                var inTransactionBehaviours = new TransactionalBehaviours();
                try
                {
                    CreateConnectionHolderIfNeeded();

                    wasTransactionActive = IsTransactionActive;

                    if (!wasTransactionActive)
                        BeginTransaction(il);

                    await inTransaction(inTransactionBehaviours).ConfigureAwait(false);
                    cancel = inTransactionBehaviours.Cancel;

                    if (!wasTransactionActive)
                    {
                        if (!cancel)
                            _connectionHolder.CommitTransaction();
                        else
                        {
                            RollbackTransaction();
                            isRollbacked = true;
                            await PerformAfterRollbackIfNeededAsync(afterRollback, Context.Logger).ConfigureAwait(false);
                        }
                    }
                }
                catch (Exception ex)
                {
                    Context.Logger.WriteError(ex);

                    cancel = true;

                    if (!wasTransactionActive)
                    {
                        if (!isRollbacked)
                        {
                            _connectionHolder?.RollbackTransaction();
                        }

                        await PerformAfterRollbackByErrorIfNeededAsync(afterRollbackByError, ex, Context.Logger).ConfigureAwait(false);
                    }

                    if (!inTransactionBehaviours.IsRethrowDisabled)
                        throw;
                }

                if (!cancel)
                {
                    var afterCommitBehaviours = await PerformAfterCommitIfNeededAsync(afterCommit, Context.Logger).ConfigureAwait(false);
                    cancel = afterCommitBehaviours.Cancel;
                }

                return !cancel;
            }
            finally
            {
                try
                {
                    if (!wasTransactionActive)
                    {
                        _connectionHolder?.DisposeTransaction();
                    }
                }
                catch
                {
                    //nothing to do here
                }
            }
        }

        private static TransactionalBehaviours PerformAfterCommitIfNeeded(Action<TransactionalBehaviours> afterCommit,
                                                                          ITrnLogger logger)
        {
            TransactionalBehaviours afterCommitBehaviours = new TransactionalBehaviours();

            if (afterCommit is null)
                return afterCommitBehaviours;

            try
            {
                afterCommit(afterCommitBehaviours);
            }
            catch (Exception ex)
            {
                logger.WriteError(ex);
                afterCommitBehaviours.Cancel = true;
                if (!afterCommitBehaviours.IsRethrowDisabled)
                    throw;
            }

            return afterCommitBehaviours;
        }

        private static async Task<TransactionalBehaviours> PerformAfterCommitIfNeededAsync(Func<TransactionalBehaviours, Task> afterCommit,
                                                                                            ITrnLogger logger)
        {
            TransactionalBehaviours afterCommitBehaviours = new TransactionalBehaviours();

            if (afterCommit is null)
                return afterCommitBehaviours;

            try
            {
                await afterCommit(afterCommitBehaviours).ConfigureAwait(false);
            }
            catch (Exception ex)
            {
                logger.WriteError(ex);
                afterCommitBehaviours.Cancel = true;
                if (!afterCommitBehaviours.IsRethrowDisabled)
                    throw;
            }

            return afterCommitBehaviours;
        }

        private static void PerformAfterRollbackIfNeeded(Action<AfterRollbackBehaviours> afterRollback, ITrnLogger logger)
        {
            if (afterRollback is not null)
            {
                var behaviors = new AfterRollbackBehaviours();
                try
                {
                    afterRollback(behaviors);
                }
                catch (Exception exAfterRollback)
                {
                    logger.WriteError(exAfterRollback);
                    if (!behaviors.IsRethrowDisabled)
                        throw;
                }
            }
        }

        private static async Task PerformAfterRollbackIfNeededAsync(Func<AfterRollbackBehaviours, Task> afterRollback, ITrnLogger logger)
        {
            if (afterRollback is not null)
            {
                var behaviors = new AfterRollbackBehaviours();
                try
                {
                    await afterRollback(behaviors).ConfigureAwait(false);
                }
                catch (Exception exAfterRollback)
                {
                    logger.WriteError(exAfterRollback);
                    if (!behaviors.IsRethrowDisabled)
                        throw;
                }
            }
        }

        private static void PerformAfterRollbackByErrorIfNeeded(Action<AfterRollbackByErrorBehaviours> afterRollbackByError,
                                                                    Exception ex, ITrnLogger logger)
        {
            if (afterRollbackByError is not null)
            {
                var behaviors = new AfterRollbackByErrorBehaviours(ex);
                try
                {
                    afterRollbackByError(behaviors);
                }
                catch (Exception exafterRollbackByError)
                {
                    logger.WriteError(exafterRollbackByError);
                    if (!behaviors.IsRethrowDisabled)
                        throw;
                }
            }
        }

        private static async Task PerformAfterRollbackByErrorIfNeededAsync(Func<AfterRollbackByErrorBehaviours, Task> afterRollbackByError,
                                                                            Exception ex, ITrnLogger logger)
        {
            if (afterRollbackByError is not null)
            {
                var behaviors = new AfterRollbackByErrorBehaviours(ex);
                try
                {
                    await afterRollbackByError(behaviors).ConfigureAwait(false);
                }
                catch (Exception exafterRollbackByError)
                {
                    logger.WriteError(exafterRollbackByError);
                    if (!behaviors.IsRethrowDisabled)
                        throw;
                }
            }
        }

        public virtual ITrnQueryBuilder CreateQueryBuilder()
        {
            return CreateQueryBuilder(Context.Data.Options.FastQueryTimeout);
        }

        public virtual ITrnQueryBuilder CreateQueryBuilder(int timeout)
        {
            CreateConnectionHolderIfNeeded();

            var qb = _connectionHolder.Connection.Prepare(this, timeout);

            Context.Data.AdjustSessionSchema(qb);

            return qb;
        }

        public virtual string Id { get; private set; }

        public virtual string Name { get; set; }

        public virtual TContext Context { get; private set; }

        ITrnContext ITrnUnitOfWork.Context => Context;

        public virtual bool IsNested { get; private set; }

        public virtual ITrnTextEncryptor Encryptor => Context.Encryptor;

        public virtual ITrnLogger Logger => Context.Logger;

        public virtual ITrnMetrics Metrics => Context.MetricsFactory.Build();

        public virtual ITrnTraces Traces => Context.TracesFactory.Build();

        public virtual ITrnHealth Health => Context.HealthFactory.Build();

        public virtual ITrnResourcesService Resources => Context.Resources;

        public virtual int FastQueryTimeout => Context.Data.Options.FastQueryTimeout;

        public virtual int SlowQueryTimeout => Context.Data.Options.SlowQueryTimeout;

        public virtual void Dispose()
        {
            Dispose(true);
            GC.SuppressFinalize(this);
        }

        protected virtual void Dispose(bool disposing)
        {
            if (disposing)
            {
                try
                {
                    SafeDisposeConnectionHolder();
                }
                catch
                {
                    //nothing to do here
                }

                _parent = null;
            }
        }

        public override string ToString()
        {
            return new TrnStringBuilder().AddIf(Name, () => null)
                .Add(GetType().Name)
                .Add(Id);
        }
    }
}