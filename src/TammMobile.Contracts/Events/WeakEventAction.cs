using TammMobile.Contracts.Events;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Reflection;
using System.Text;

namespace TammMobile.Contracts.Events
{
    public class WeakEventAction : WeakEventActionBase
    {
        private readonly MethodInfo _method;
        private readonly Type _delegateType;

        [DebuggerStepThrough]
        public WeakEventAction(object targetObject, MethodInfo method, Type parameterType)
        :base(targetObject)
        {
            _method = method;
            _delegateType = parameterType == null
                                 ? typeof(Action)
                                 : typeof(Action<>).MakeGenericType(parameterType);
        }

        [DebuggerStepThrough]
        internal Delegate CreateAction()
        {
            var target = TargetObject.Target;
            if (target != null)
            {
                return Delegate.CreateDelegate(_delegateType, TargetObject.Target, _method);
            }

            return null;
        }
    }

    public class WeakActionEvent<T> : WeakActionEventBase<T>
    {
        private readonly List<WeakEventAction> _delegates = new List<WeakEventAction>();

        [DebuggerStepThrough]
        public static WeakActionEvent<T> operator +(WeakActionEvent<T> wae, Action<T> handler)
        {
            wae.Add(handler);
            return wae;
        }

        [DebuggerStepThrough]
        protected override void Add(Action<T> handler)
        {
            var parameters = handler.Method.GetParameters();

            if (_delegates.Any(del => del.TargetObject.Target == handler.Target))
            {
                return;
            }

            var parameterType = parameters != null || parameters.Length > 0 ? parameters[0].ParameterType : null;

            _delegates.Add(new WeakEventAction(handler.Target, handler.Method, parameterType));
        }

        [DebuggerStepThrough]
        public static WeakActionEvent<T> operator -(WeakActionEvent<T> wae, Action<T> handler)
        {
            wae.Remove(handler);
            return wae;
        }

        [DebuggerStepThrough]
        protected override void Remove(Action<T> handler)
        {
            foreach (var del in _delegates)
            {
                if (del.TargetObject.Target == handler.Target)
                {
                    _delegates.Remove(del);
                    return;
                }
            }
        }

        [DebuggerStepThrough]
        public override void Invoke(T arg)
        {
            for (int i = _delegates.Count - 1; i > -1; --i)
            {
                var weakAction = _delegates[i];

                if (!weakAction.TargetObject.IsAlive)
                {
                    _delegates.RemoveAt(i);
                }
                else
                {
                    var action = weakAction.CreateAction();
                    action.DynamicInvoke(arg);
                }
            }
        }
    }
}
