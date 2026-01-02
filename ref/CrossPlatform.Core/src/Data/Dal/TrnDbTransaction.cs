using System;
using System.Data;
using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions.Data;

namespace Terranova.CrossPlatform.Core.Data
{
    [ExcludeFromCodeCoverage]
    public class TrnDbTransaction : TrnTransaction
    {
        private bool _underlyingTransactionDisposed;
        private readonly Lazy<IDbTransaction> _underlyingTransaction;
        private readonly Action _releaseParentUnderlyingTransaction;

        public TrnDbTransaction(Func<IDbTransaction> getunderlyingTransactionFactory, Action releaseParentUnderlyingTransaction)
        {
            _underlyingTransaction = new Lazy<IDbTransaction>(getunderlyingTransactionFactory);
            _releaseParentUnderlyingTransaction = releaseParentUnderlyingTransaction;
        }

        public override void Commit()
        {
            try
            {
                if (_underlyingTransaction.IsValueCreated)
                    _underlyingTransaction.Value.Commit();
            }
            finally
            {
                DisposeUnderlyingTransaction();
            }
        }

        public override void Rollback()
        {
            try
            {
                if (_underlyingTransaction.IsValueCreated)
                    _underlyingTransaction.Value.Rollback();
            }
            finally
            {
                DisposeUnderlyingTransaction();
            }
        }

        private void DisposeUnderlyingTransaction()
        {
            try
            {
                if (!_underlyingTransactionDisposed && _underlyingTransaction.IsValueCreated)
                {
                    _underlyingTransaction.Value.Dispose();
                    _underlyingTransactionDisposed = true;
                }
            }
            catch
            {
                //nothing to do here
            }
            finally
            {
                try
                {
                    _releaseParentUnderlyingTransaction?.Invoke();
                }
                catch
                {
                    //nothing to do here
                }
            }
        }

        public IDbTransaction UnderlyingTransaction => _underlyingTransaction.Value;

        public override IsolationLevel? IsolationLevel => _underlyingTransaction.Value.IsolationLevel;

        protected override void Dispose(bool disposing)
        {
            base.Dispose(disposing);

            if (disposing)
            {
                try
                {
                    DisposeUnderlyingTransaction();
                }
                catch
                {
                    //nothing to do here
                }
            }
        }
    }
}