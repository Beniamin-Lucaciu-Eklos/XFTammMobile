using System;
using System.Threading.Tasks;

namespace Terranova.CrossPlatform.Core.Abstractions.Tap
{
    public class TrnTaskOutcome
    {
        public TrnTaskOutcome()
        {
        }

        public TrnTaskOutcome(Exception ex)
        {
            Exception = ex;
        }

        public Exception Exception { get; protected set; }

        public bool Canceled => Exception is TrnCanceledException || Exception is OperationCanceledException;

        public bool IsSuccess => Exception is null;
    }

    public class TrnTaskOutcome<T> : TrnTaskOutcome
    {
        public TrnTaskOutcome()
        {
        }

        public TrnTaskOutcome(Exception ex)
            : base(ex)
        {
        }

        public TrnTaskOutcome(T outcome)
        {
            Outcome = outcome;
        }

        public T Outcome { get; protected set; }
    }

    public static class TrnTaskOutcomeExtensions
    {
        public static TrnTaskOutcome<T> AsTaskOutcome<T>(this T value)
        {
            return new TrnTaskOutcome<T>(value);
        }

        public static TrnTaskOutcome<T> AsTaskOutcome<T>(this Exception exception)
        {
            return new TrnTaskOutcome<T>(exception);
        }

        public static Exception AsException<T>(this TrnTaskOutcome<T> outcome)
        {
            return AsExceptionCore(outcome);
        }

        public static Exception AsException(this TrnTaskOutcome outcome)
        {
            return AsExceptionCore(outcome);
        }

        private static Exception AsExceptionCore(this TrnTaskOutcome outcome)
        {
            if (outcome.Canceled)
                return new TaskCanceledException();

            if (outcome.Exception is not null)
                return outcome.Exception;

            return null;
        }
    }
}