using System;
using System.Data;
using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Abstractions.UnitsOfWork;

namespace Terranova.CrossPlatform.Core.Abstractions.Data;

public interface ITrnConnection : IDisposable
{
    TrnConnectionState State { get; }
    void Open();
    void Close();

    ITrnTransaction BeginTransaction(IsolationLevel? il);

    ITrnQueryBuilder Prepare(ITrnUnitOfWork uow);
    ITrnQueryBuilder Prepare(ITrnUnitOfWork uow, int timeout);
}

[ExcludeFromCodeCoverage]
public class TrnConnection : ITrnConnection
{
    protected virtual TrnTransaction Transaction { get; set; }

    /// <summary>
    /// ConnectionState
    /// </summary>
    public virtual TrnConnectionState State { get; protected set; }

    /// <summary>
    /// BeginTransaction
    /// </summary>
    /// <param name="il">nullable IsolationLevel</param>
    /// <returns>ITrnTransaction</returns>
    public virtual ITrnTransaction BeginTransaction(IsolationLevel? il)
    {
        Transaction = new TrnTransaction();
        return Transaction;
    }

    /// <summary>
    /// Open
    /// </summary>
    public virtual void Open()
    {
        State = TrnConnectionState.Open;
    }

    /// <summary>
    /// Close
    /// </summary>
    public virtual void Close()
    {
        State = TrnConnectionState.Closed;
    }

    /// <summary>
    /// Prepare
    /// </summary>
    /// <param name="uow">ITrnUnitOfWork uow</param>
    /// <returns>ITrnQueryBuilder</returns>
    public virtual ITrnQueryBuilder Prepare(ITrnUnitOfWork uow)
    {
        return uow.CreateQueryBuilder();
    }

    /// <summary>
    /// Prepare
    /// </summary>
    /// <param name="uow">ITrnUnitOfWork uow</param>
    /// <param name="timeout">int timeout</param>
    /// <returns>ITrnQueryBuilder</returns>
    public virtual ITrnQueryBuilder Prepare(ITrnUnitOfWork uow, int timeout)
    {
        return uow.CreateQueryBuilder(timeout);
    }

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
                Transaction?.Dispose();
            }
            catch
            {
                //nothing to do here
            }

            Transaction = null;
            State = TrnConnectionState.NotCreated;
        }
    }
}