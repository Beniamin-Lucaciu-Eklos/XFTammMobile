using Terranova.CrossPlatform.Mobile.MVVM.Commands;
using System;
using System.Linq.Expressions;
using System.Threading.Tasks;
using Terranova.CrossPlatform.Core.Abstractions.Tap;

namespace Terranova.CrossPlatform.Mobile.Core.Commands
{
    public class TrnTaskDelegateCommand : DelegateCommand
    {
        private readonly TrnNonReentrantExecutor<object> _executor;

        public TrnTaskDelegateCommand(Action executeMethod, Func<bool> canExecute = null)
            : this(() => { executeMethod(); return Task.CompletedTask; }, canExecute)
        {
        }

        public TrnTaskDelegateCommand(Func<Task> executeMethod, Func<bool> canExecute = null)
            : base(() => { }, () => canExecute?.Invoke() ?? true)
        {
            _executor = new TrnNonReentrantExecutor<object>(executeMethod);
        }

        protected override bool CanExecute(object parameter)
        {
            return base.CanExecute(parameter);
        }

        protected override void Execute(object parameter)
        {
            _ = _executor.ExecuteAsync(parameter);
        }

        public new TrnTaskDelegateCommand ObservesCanExecute(Expression<Func<bool>> canExecuteExpression)
        {
            base.ObservesCanExecute(canExecuteExpression);
            return this;
        }

        public new TrnTaskDelegateCommand ObservesProperty<T>(Expression<Func<T>> propertyExpression)
        {
            base.ObservesProperty<T>(propertyExpression);
            return this;
        }

        public bool IsRunning => _executor.IsRunning;
    }

    public class TrnTaskDelegateCommand<T> : DelegateCommand<T>
    {
        private readonly TrnNonReentrantExecutor<T> _executor;

        public TrnTaskDelegateCommand(Action<T> executeMethod, Func<bool> canExecute = null)
            : this(x => { executeMethod(x); return Task.CompletedTask; }, canExecute)
        {
        }

        public TrnTaskDelegateCommand(Func<T, Task> executeMethod, Func<bool> canExecute = null)
            : base(x => { }, x => canExecute?.Invoke() ?? true)
        {
            _executor = new TrnNonReentrantExecutor<T>(executeMethod);
        }

        protected override bool CanExecute(object parameter)
        {
            return base.CanExecute(parameter);
        }

        protected override async void Execute(object parameter)
        {
            await _executor.ExecuteAsync((T)parameter);
        }

        public new TrnTaskDelegateCommand<T> ObservesCanExecute(Expression<Func<bool>> canExecuteExpression)
        {
            base.ObservesCanExecute(canExecuteExpression);
            return this;
        }

        public new TrnTaskDelegateCommand<T> ObservesProperty<TType>(Expression<Func<TType>> propertyExpression)
        {
            base.ObservesProperty(propertyExpression);
            return this;
        }

        public bool IsRunning => _executor.IsRunning;
    }
}