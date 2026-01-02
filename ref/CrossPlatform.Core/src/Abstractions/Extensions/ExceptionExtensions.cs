using System;
using System.Diagnostics.CodeAnalysis;
using System.Linq;

namespace Terranova.CrossPlatform.Core.Abstractions;

[ExcludeFromCodeCoverage]
public static class ExceptionExtensions
{
    public static TException FindInner<TException>(this AggregateException ex)
        where TException : Exception
    {
        var exception = ex.Flatten().InnerExceptions.FirstOrDefault(x => x is TException) as TException;
        return exception;
    }

    public static TException FindInner<TException>(this Exception ex)
        where TException : Exception
    {
        Exception exItem = ex;

        while (exItem is not null)
        {
            if (exItem is TException)
                return (TException)exItem;

            exItem = exItem.InnerException;
        }

        return null;
    }

    public static bool IsOfType<TException>(this Exception ex)
        where TException : Exception
    {
        return ex is TException || ex?.GetBaseException() is TException;
    }
}
