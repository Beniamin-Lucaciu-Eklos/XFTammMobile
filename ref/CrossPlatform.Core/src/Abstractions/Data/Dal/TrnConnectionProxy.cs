using System;
using System.Data;
using System.Diagnostics.CodeAnalysis;

namespace Terranova.CrossPlatform.Core.Abstractions.Data;

public interface ITrnConnectionProxy : ITrnConnectionHolder
{
}

[ExcludeFromCodeCoverage]
public class TrnConnectionProxy : ITrnConnectionProxy
{
    private ITrnConnectionHolder _innerHolder;

    /// <summary>
    /// TrnConnectionProxy
    /// </summary>
    /// <param name="holder">ITrnConnectionHolder holder</param>
    public TrnConnectionProxy(ITrnConnectionHolder holder)
    {
        _innerHolder = holder;
    }

    /// <summary>
    /// GetConnectionState
    /// </summary>
    /// <returns>TrnConnectionState</returns>
    public TrnConnectionState GetConnectionState()
    {
        return _innerHolder.GetConnectionState();
    }

    /// <summary>
    /// DisposeConnection
    /// </summary>
    public void DisposeConnection()
    {
        _innerHolder.DisposeConnection();
    }

    /// <summary>
    /// BeginTransaction
    /// </summary>
    /// <param name="il">IsolationLevel? il</param>
    public void BeginTransaction(IsolationLevel? il)
    {
        _innerHolder.BeginTransaction(il);
    }

    /// <summary>
    /// RollbackTransaction
    /// </summary>
    public void RollbackTransaction()
    {
        _innerHolder.RollbackTransaction();
    }

    /// <summary>
    /// CommitTransaction
    /// </summary>
    public void CommitTransaction()
    {
        _innerHolder.CommitTransaction();
    }

    /// <summary>
    /// DisposeTransaction
    /// </summary>
    public void DisposeTransaction()
    {
        _innerHolder.DisposeTransaction();
    }

    /// <summary>
    /// Connection
    /// </summary>
    public ITrnConnection Connection => _innerHolder.Connection;

    /// <summary>
    /// Transaction
    /// </summary>
    public ITrnTransaction Transaction => _innerHolder.Transaction;

    /// <summary>
    /// IsTransactionActive
    /// </summary>
    public bool IsTransactionActive => _innerHolder.IsTransactionActive;

    /// <summary>
    /// IsolationLevel
    /// </summary>
    public IsolationLevel? IsolationLevel => _innerHolder.IsolationLevel;

    /// <summary>
    /// Performs application-defined tasks associated with freeing, releasing, or resetting
    /// unmanaged resources.
    /// </summary>
    public void Dispose()
    {
        Dispose(true);
        GC.SuppressFinalize(this);
    }

    protected virtual void Dispose(bool disposing)
    {
        if (disposing)
        {
            _innerHolder = null;
        }
    }
}