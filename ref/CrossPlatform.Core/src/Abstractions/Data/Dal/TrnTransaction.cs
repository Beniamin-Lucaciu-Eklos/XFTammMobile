using System;
using System.Data;
using System.Diagnostics.CodeAnalysis;

namespace Terranova.CrossPlatform.Core.Abstractions.Data;

public interface ITrnTransaction : IDisposable
{
    IsolationLevel? IsolationLevel { get; }

    void Commit();
    void Rollback();
}

[ExcludeFromCodeCoverage]
public class TrnTransaction : ITrnTransaction
{
    /// <summary>
    /// IsolationLevel
    /// </summary>
    public virtual IsolationLevel? IsolationLevel { get; protected set; }

    /// <summary>
    /// Commit
    /// </summary>
    public virtual void Commit()
    {
        //nothing to do here
    }

    /// <summary>
    /// Rollback
    /// </summary>
    public virtual void Rollback()
    {
        //nothing to do here
    }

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
            try
            {
                //dispose managed resources here
            }
            catch
            {
                //nothing to do here
            }
        }
    }
}