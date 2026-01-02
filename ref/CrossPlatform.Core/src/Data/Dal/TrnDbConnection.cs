using System;
using System.Data;
using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.CrossPlatform.Core.Abstractions.UnitsOfWork;
using TUFramework.TerranovaORM;

namespace Terranova.CrossPlatform.Core.Data
{
    [ExcludeFromCodeCoverage]
    public class TrnDbConnection : TrnConnection
    {
        private readonly Lazy<IDbConnection> _underlyingConnection;

        protected virtual TrnDbTransaction DbTransaction { get; set; }

        protected override TrnTransaction Transaction { get => DbTransaction; set {; } }

        public TrnDbConnection(Func<IDbConnection> getUnderlyingConnection)
        {
            _underlyingConnection = new Lazy<IDbConnection>(getUnderlyingConnection);
        }

        public override TrnConnectionState State
        {
            get
            {
                if (_underlyingConnection.IsValueCreated)
                    return (TrnConnectionState)UnderlyingConnection.State;
                else
                    return TrnConnectionState.NotCreated;
            }
        }

        public virtual IDbConnection UnderlyingConnection => _underlyingConnection.Value;

        public override void Open()
        {
            try
            {
                UnderlyingConnection.Open();
            }
            catch (Exception ex)
            {
                throw new TrnCommunicationException(ex);
            }
        }

        public override void Close()
        {
            if (_underlyingConnection.IsValueCreated)
            {
                DisposeTransaction();
                UnderlyingConnection.Close();
            }
        }

        public override ITrnTransaction BeginTransaction(IsolationLevel? il)
        {
            if (DbTransaction is not null)
                throw new InvalidOperationException("Transaction already started");

            DbTransaction = new TrnDbTransaction(() =>
            {
                try
                {
                    return il is not null ? UnderlyingConnection.BeginTransaction(il.Value) : UnderlyingConnection.BeginTransaction();
                }
                catch (Exception ex)
                {
                    throw new TrnCommunicationException(ex);
                }
            },
            () => DbTransaction = null);

            return DbTransaction;
        }

        public override ITrnQueryBuilder Prepare(ITrnUnitOfWork uow)
        {
            return Prepare(uow, uow.FastQueryTimeout);
        }

        public override ITrnQueryBuilder Prepare(ITrnUnitOfWork uow, int timeout)
        {
            QueryBuilder ormBuilder = UnderlyingConnection.Prepare();

            if (DbTransaction is not null)
                ormBuilder.Transaction = DbTransaction.UnderlyingTransaction;

            var queryBuilder = new TrnDbQueryBuilder(uow, ormBuilder)
            {
                Timeout = timeout
            };

            return queryBuilder;
        }

        public void DisposeTransaction()
        {
            try
            {
                DbTransaction?.Dispose();
            }
            catch
            {
                //nothing to do here
            }
            finally
            {
                DbTransaction = null;
            }
        }

        protected override void Dispose(bool disposing)
        {
            base.Dispose(disposing);

            if (disposing)
            {
                try
                {
                    if (_underlyingConnection.IsValueCreated)
                    {
                        DisposeTransaction();
                        UnderlyingConnection.Dispose();
                    }
                }
                catch
                {
                    //nothing to do here
                }
            }
        }
    }
}