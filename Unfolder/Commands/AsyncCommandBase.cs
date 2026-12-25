using System.Diagnostics;

namespace Unfolder.Commands
{
    public abstract class AsyncCommandBase : CommandBase
    {
        private bool _isExecuting;

        protected AsyncCommandBase(Func<object?, bool>? canExecute = null)
            : base(canExecute) { }

        public bool IsExecuting
        {
            get => _isExecuting;
            private set
            {
                if (_isExecuting == value) return;
                _isExecuting = value;
                RaiseCanExecuteChanged();
            }
        }

        public override bool CanExecute(object? parameter) => 
            !IsExecuting && base.CanExecute(parameter);
      
        public override async void Execute(object? parameter)
        {
            if (!CanExecute(parameter)) return;

            try
            {
                IsExecuting = true;
                await ExecuteAsync(parameter);
            }
            catch (Exception ex)
            {
                OnException(ex);
            }
            finally
            {
                IsExecuting = false;
            }
        }

        protected abstract Task ExecuteAsync(object? parameter);

        protected virtual void OnException(Exception ex) =>
            Debug.WriteLine(ex);
    }
}
