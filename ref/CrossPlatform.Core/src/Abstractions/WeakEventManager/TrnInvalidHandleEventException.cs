
using System;
using System.Reflection;

namespace Terranova.CrossPlatform.Core.Abstractions.WeakEventManager
{
	public class TrnInvalidHandleEventException : Exception
	{
		/// <summary>
		/// Initializes a new instance of the <see cref="T:AsyncAwaitBestPractices.InvalidHandleEventException"/> class.
		/// </summary>
		/// <param name="message">Message.</param>
		/// <param name="targetParameterCountException">Target parameter count exception.</param>
		public TrnInvalidHandleEventException(string message, TargetParameterCountException targetParameterCountException) : base(message, targetParameterCountException)
		{
		}
	}
}
