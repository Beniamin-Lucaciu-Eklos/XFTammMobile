using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using Terranova.CrossPlatform.Mobile.MVVM.Ioc.Internals;

namespace Terranova.CrossPlatform.Mobile.MVVM.Ioc;

public class ContainerResolutionException : Exception
{
    public const string MissingRegistration = "No Registration was found in the container for the specified type";

    public const string CannotResolveAbstractType = "The Implementing Type is abstract.";

    public const string MultipleConstructors = "The Implementing Type has multiple constructors which may not be resolvable";

    public const string NoPublicConstructors = "The Implementing Type has no public constructors which cause issues with the type being resolved.";

    public const string CyclicalDependency = "A cyclical dependency was detected. Type A requires an instance of Type A.";

    public const string UnknownError = "You seem to have hit an edge case. Please file an issue with the Prism team along with a duplication.";

    private IContainerProvider _instance
    {
        get;
    }

    private bool IsKnownIssue
    {
        get
        {
            string message = this.Message;
            if (!(message == "No Registration was found in the container for the specified type") && !(message == "The Implementing Type is abstract.") && !(message == "The Implementing Type has multiple constructors which may not be resolvable") && !(message == "The Implementing Type has no public constructors which cause issues with the type being resolved.") && !(message == "A cyclical dependency was detected. Type A requires an instance of Type A.") && !(message == "You seem to have hit an edge case. Please file an issue with the Prism team along with a duplication."))
            {
                return false;
            }
            return true;
        }
    }

    public Type ServiceType { get; }

    public string? ServiceName { get; }

    public ContainerResolutionException(Type serviceType, Exception innerException, IContainerProvider instance) : this(serviceType, null, innerException, instance)
    {
    }

    public ContainerResolutionException(Type serviceType,string? serviceName, Exception innerException, IContainerProvider instance) : base(ContainerResolutionException.GetErrorMessage(serviceType, serviceName), innerException)
    {
        this._instance = instance;
        this.ServiceType = serviceType;
        this.ServiceName = serviceName;
    }

    private ContainerResolutionException(Type serviceType, string message, IContainerProvider instance) : base(message)
    {
        this._instance = instance;
        this.ServiceType = serviceType;
    }

    private static string GetErrorMessage(Type type,  string? name)
    {
        string str = String.Concat("An unexpected error occurred while resolving '", type.FullName, "'");
        if (!String.IsNullOrEmpty(name))
        {
            str = String.Concat(str, ", with the service name '", name, "'");
        }
        return str;
    }

    public ContainerResolutionErrorCollection GetErrors()
    {
        ContainerResolutionErrorCollection containerResolutionErrorCollections = new ContainerResolutionErrorCollection();
        if (this.IsKnownIssue)
        {
            return containerResolutionErrorCollections;
        }
        Type type = this.TryFindImplementingType();
        if (type is null)
        {
            containerResolutionErrorCollections.Add(this.ServiceType, new ContainerResolutionException(this.ServiceType, "No Registration was found in the container for the specified type", this._instance));
            return containerResolutionErrorCollections;
        }
        if (type.IsAbstract)
        {
            containerResolutionErrorCollections.Add(this.ServiceType, new ContainerResolutionException(type, "The Implementing Type is abstract.", this._instance));
        }
        this.PopulateErrors(type, ref containerResolutionErrorCollections);
        return containerResolutionErrorCollections;
    }

    private static bool IsConcreteType(Type type)
    {
        if (!type.IsAbstract && !type.IsEnum && !type.IsPrimitive && !(type == typeof(Object)))
        {
            return true;
        }
        return false;
    }

    private void PopulateErrors(Type implementingType, ref ContainerResolutionErrorCollection errors)
    {
        ConstructorInfo[] constructors = implementingType.GetConstructors();
        if ((int)constructors.Length > 1)
        {
            errors.Add(implementingType, new ContainerResolutionException(implementingType, "The Implementing Type has multiple constructors which may not be resolvable", this._instance));
        }
        else if (constructors.Length == 0)
        {
            errors.Add(implementingType, new ContainerResolutionException(implementingType, "The Implementing Type has no public constructors which cause issues with the type being resolved.", this._instance));
            return;
        }
        ConstructorInfo constructorInfo = ((IEnumerable<ConstructorInfo>)constructors).OrderByDescending<ConstructorInfo, int>((Func<ConstructorInfo, int>)(x => x.GetParameters().Length)).FirstOrDefault<ConstructorInfo>();
        if (constructorInfo is null)
        {
            errors.Add(implementingType, new ContainerResolutionException(implementingType, "The Implementing Type has no public constructors which cause issues with the type being resolved.", this._instance));
            return;
        }
        ParameterInfo[] parameters = constructorInfo.GetParameters();
        List<object> objs = new List<object>();
        ParameterInfo[] parameterInfoArray = parameters;
        for (int i = 0; i < (int)parameterInfoArray.Length; i++)
        {
            ParameterInfo parameterInfo = parameterInfoArray[i];
            try
            {
                if (ContainerResolutionException.IsConcreteType(parameterInfo.ParameterType))
                {
                    Type parameterType = parameterInfo.ParameterType;
                }
                if (ContainerLocator.Current.GetRegistrationType(parameterInfo.ParameterType) is null)
                {
                    throw new ContainerResolutionException(parameterInfo.ParameterType, "No Registration was found in the container for the specified type", this._instance);
                }
                objs.Add(this._instance.Resolve(parameterInfo.ParameterType));
            }
            catch (Exception exception1)
            {
                Exception exception = exception1;
                errors.Add(parameterInfo.ParameterType, exception);
                ContainerResolutionException containerResolutionException = exception as ContainerResolutionException;
                if (containerResolutionException is not null && !containerResolutionException.IsKnownIssue)
                {
                    foreach (KeyValuePair<Type, Exception> error in (IEnumerable<KeyValuePair<Type, Exception>>)containerResolutionException.GetErrors())
                    {
                        errors.Add(error.Key, error.Value);
                    }
                }
            }
        }
        if ((int)parameters.Length == objs.Count)
        {
            try
            {
                constructorInfo.Invoke(objs.ToArray());
                throw new ContainerResolutionException(implementingType, "You seem to have hit an edge case. Please file an issue with the Prism team along with a duplication.", this._instance);
            }
            catch (TargetInvocationException targetInvocationException1)
            {
                TargetInvocationException targetInvocationException = targetInvocationException1;
                errors.Add(implementingType, targetInvocationException);
                if (targetInvocationException.InnerException is not null)
                {
                    errors.Add(implementingType, targetInvocationException.InnerException);
                }
            }
            catch (Exception exception2)
            {
                errors.Add(implementingType, exception2);
            }
            return;
        }
    }

    private Type? TryFindImplementingType()
    {
        string serviceName = this.ServiceName;
        Type serviceType = ContainerResolutionException.IsConcreteType(this.ServiceType) ? this.ServiceType : (Type)null;
        return string.IsNullOrEmpty(serviceName) ? (!this._instance.IsRegistered(this.ServiceType) ? serviceType : ContainerLocator.Current.GetRegistrationType(this.ServiceType)) : (serviceName is not null && !this._instance.IsRegistered(this.ServiceType, serviceName) || serviceName is null ? serviceType : ContainerLocator.Current.GetRegistrationType(serviceName));
    }
}

