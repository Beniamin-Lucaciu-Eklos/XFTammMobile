using System;
using System.Reflection;

namespace Terranova.CrossPlatform.Core.Abstractions.WeakEventManager
{
    internal struct TrnSubscription
	{
		public TrnSubscription(in WeakReference subscriber, in MethodInfo handler)
		{
			Subscriber = subscriber;
			Handler = handler ?? throw new ArgumentNullException(nameof(handler));
		}

		public WeakReference Subscriber { get; }
		public MethodInfo Handler { get; }
	}
}
