using System.Collections.Generic;


#nullable enable
namespace System;

public static class ExceptionExtensions
{
    private static List<Type> frameworkExceptionTypes;

    static ExceptionExtensions()
    {
        ExceptionExtensions.frameworkExceptionTypes = new List<Type>();
    }

    public static Exception GetRootException(this Exception exception)
    {
        Exception innerException = exception;
        try
        {
            while (true)
            {
                if (innerException is not null)
                {
                    if (!ExceptionExtensions.IsFrameworkException(innerException))
                    {
                        break;
                    }
                    innerException = innerException.InnerException;
                }
                else
                {
                    innerException = exception;
                    break;
                }
            }
        }
        catch (Exception exception1)
        {
            innerException = exception;
        }
        return innerException;
    }

    private static bool IsFrameworkException(Exception exception)
    {
        bool flag = ExceptionExtensions.frameworkExceptionTypes.Contains(exception.GetType());
        bool flag1 = false;
        if (exception.InnerException is not null)
        {
            flag1 = ExceptionExtensions.frameworkExceptionTypes.Contains(exception.InnerException.GetType());
        }
        return flag | flag1;
    }

    public static bool IsFrameworkExceptionRegistered(Type frameworkExceptionType)
    {
        return ExceptionExtensions.frameworkExceptionTypes.Contains(frameworkExceptionType);
    }

    public static void RegisterFrameworkExceptionType(Type frameworkExceptionType)
    {
        if (frameworkExceptionType is null)
        {
            throw new ArgumentNullException("frameworkExceptionType");
        }
        if (!ExceptionExtensions.frameworkExceptionTypes.Contains(frameworkExceptionType))
        {
            ExceptionExtensions.frameworkExceptionTypes.Add(frameworkExceptionType);
        }
    }
}
