using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;

namespace Terranova.CrossPlatform.Mobile.MVVM.Ioc;

public sealed class ContainerResolutionErrorCollection :
  IEnumerable<KeyValuePair<Type, Exception>>,
  IEnumerable
{
    private readonly List<KeyValuePair<Type, Exception>> _errors = new List<KeyValuePair<Type, Exception>>();

    internal void Add(Type type, Exception exception) => this._errors.Add(new KeyValuePair<Type, Exception>(type, exception));

    public IEnumerable<Type> Types => this._errors.Select<KeyValuePair<Type, Exception>, Type>((Func<KeyValuePair<Type, Exception>, Type>)(x => x.Key)).Distinct<Type>();

    IEnumerator<KeyValuePair<Type, Exception>> IEnumerable<KeyValuePair<Type, Exception>>.GetEnumerator() => (IEnumerator<KeyValuePair<Type, Exception>>)this._errors.GetEnumerator();

    IEnumerator IEnumerable.GetEnumerator() => (IEnumerator)this._errors.GetEnumerator();
}

