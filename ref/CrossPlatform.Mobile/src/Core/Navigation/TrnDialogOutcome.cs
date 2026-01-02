
using System;
using Terranova.CrossPlatform.Core.Abstractions;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.CrossPlatform.Mobile.MVVM.Services.Dialogs;

namespace Terranova.CrossPlatform.Mobile.Core.Navigation
{
    public interface ITrnDialogOutcome : ITrnNavigationParameters, IDialogResult
    {
        TrnErrorOutcome ErrorOutcome { get; }
    }

    public interface ITrnDialogOutcome<T> : ITrnDialogOutcome
    {
        T Outcome { get; }
    }

    public class TrnDialogOutcome : TrnDialogParameters, ITrnDialogOutcome
    {
        public TrnDialogOutcome(ITrnDialogOutcome outcome)
            : base(outcome)
        {
        }

        public TrnDialogOutcome(IDialogParameters parameters)
            : base(parameters)
        {
        }

        public TrnDialogOutcome(IDialogResult result)
            : this(result.Parameters, result.Exception)
        {
        }

        public TrnDialogOutcome(Exception ex)
            : this(new TrnDialogParameters(), ex)
        {
        }

        public TrnDialogOutcome(TrnErrorOutcome errorOutcome)
            : this(new TrnDialogParameters(), errorOutcome)
        {
        }

        public TrnDialogOutcome(IDialogParameters parameters, Exception ex)
            : base(parameters ?? new TrnDialogParameters())
        {
            ErrorOutcome = ex is not null ? new TrnErrorOutcome(ex) : null;
            Exception = ex;
        }

        public TrnDialogOutcome(IDialogParameters parameters, TrnErrorOutcome errorOutcome)
            : base(parameters)
        {
            ErrorOutcome = errorOutcome;
            Exception = new TrnCriticalException(ErrorOutcome.ErrorMessage);
        }

        public TrnErrorOutcome ErrorOutcome { get; protected set; }

        public Exception Exception { get; protected set; }

        public IDialogParameters Parameters => this;
    }

    public class TrnDialogOutcome<T> : TrnDialogOutcome, ITrnDialogOutcome<T>
    {
        private const string OutcomeKey = nameof(OutcomeKey);

        public TrnDialogOutcome(T outcome)
            : base(new TrnDialogParameters().Add(OutcomeKey, outcome))
        {
        }

        public TrnDialogOutcome(IDialogResult result)
            : base(result)
        {
        }

        public TrnDialogOutcome(Exception ex)
            : base(ex)
        {
        }

        public TrnDialogOutcome(TrnErrorOutcome errorOutcome)
            : base(errorOutcome)
        {
        }

        public TrnDialogOutcome(IDialogParameters parameters, Exception ex)
            : base(parameters, ex)
        {
        }

        public TrnDialogOutcome(IDialogParameters parameters, TrnErrorOutcome errorOutcome)
            : base(parameters, errorOutcome)
        {
        }

        public T Outcome => TryGetValue<T>(OutcomeKey);
    }
}
