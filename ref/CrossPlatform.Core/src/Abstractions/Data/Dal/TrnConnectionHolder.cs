using System;
using System.Data;
using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Diagnostics;

namespace Terranova.CrossPlatform.Core.Abstractions.Data;

public interface ITrnConnectionHolder : IDisposable
{
    ITrnConnection Connection { get; }
    TrnConnectionState GetConnectionState();
    void DisposeConnection();

    bool IsTransactionActive { get; }
    IsolationLevel? IsolationLevel { get; }
    ITrnTransaction Transaction { get; }

    void BeginTransaction(IsolationLevel? il);
    void CommitTransaction();
    void RollbackTransaction();
    void DisposeTransaction();
}

[ExcludeFromCodeCoverage]
public class TrnConnectionHolder : ITrnConnectionHolder
{
    /// <summary>
    /// TrnConnectionHolder
    /// </summary>
    /// <param name="connection">ITrnConnection connection</param>
    /// <param name="logger">ITrnLogger logger</param>
    public TrnConnectionHolder(ITrnConnection connection, ITrnLogger logger = null)
    {
        Connection = connection;
        Logger = logger;
    }

    /// <summary>
    /// GetConnectionState
    /// </summary>
    /// <returns>TrnConnectionState</returns>
    public virtual TrnConnectionState GetConnectionState()
    {
        return Connection is not null ? Connection.State : TrnConnectionState.NotCreated;
    }

    /// <summary>
    /// DisposeConnection
    /// </summary>
    public virtual void DisposeConnection()
    {
        try
        {
            DisposeTransaction();
        }
        catch (Exception ex)
        {
            Logger?.WriteError(ex);
        }

        try
        {
            Connection?.Close();
        }
        catch (Exception ex)
        {
            Logger?.WriteError(ex);
        }

        try
        {
            Connection?.Dispose();
        }
        catch (Exception ex)
        {
            Logger?.WriteError(ex);
        }

        Connection = null;
    }

    /// <summary>
    /// BeginTransaction
    /// </summary>
    /// <param name="il">IsolationLevel? il</param>
    public virtual void BeginTransaction(IsolationLevel? il)
    {
        Transaction = Connection.BeginTransaction(il);
    }

    /// <summary>
    /// RollbackTransaction
    /// </summary>
    public virtual void RollbackTransaction()
    {
        RollbackAndDisposeTransaction();
    }

    /// <summary>
    /// CommitTransaction
    /// </summary>
    public virtual void CommitTransaction()
    {
        Transaction.Commit();

        DisposeTransaction();
    }

    private void RollbackAndDisposeTransaction()
    {
        try
        {
            Transaction?.Rollback();
        }
        catch (Exception ex)
        {
            Logger?.WriteDebug(ex);
        }

        DisposeTransaction();
    }

    /// <summary>
    /// DisposeTransaction
    /// </summary>
    public virtual void DisposeTransaction()
    {
        try
        {
            Transaction?.Dispose();
        }
        catch (Exception ex)
        {
            Logger?.WriteDebug(ex);
        }
        finally
        {
            Transaction = null;
        }
    }

    /// <summary>
    /// Connection
    /// </summary>
    public virtual ITrnConnection Connection { get; private set; }

    /// <summary>
    /// Transaction
    /// </summary>
    public virtual ITrnTransaction Transaction { get; private set; }

    /// <summary>
    /// IsTransactionActive
    /// </summary>
    public virtual bool IsTransactionActive => Transaction is not null;

    /// <summary>
    /// IsolationLevel
    /// </summary>
    public virtual IsolationLevel? IsolationLevel => Transaction?.IsolationLevel;

    protected virtual ITrnLogger Logger { get; private set; }

    /// <summary>
    /// Performs application-defined tasks associated with freeing, releasing, or resetting
    /// unmanaged resources.
    /// </summary>
    public void Dispose()
    {
        Dispose(disposing: true);
        GC.SuppressFinalize(this);
    }

    protected virtual void Dispose(bool disposing)
    {
        if (disposing)
        {
            try
            {
                DisposeConnection();
            }
            catch
            {
                //nothing to do here
            }
        }
    }
}