using System.Windows.Input;

namespace Unfolder.Commands
{
    public abstract class CommandBase : ICommand
    {
        private readonly Func<object?, bool>? _canExecute;

        protected CommandBase(Func<object?, bool>? canExecute = null) 
            => _canExecute = canExecute;

        public event EventHandler? CanExecuteChanged;

        public virtual bool CanExecute(object? parameter) =>
            _canExecute?.Invoke(parameter) ?? true;

        public abstract void Execute(object? parameter);

        public void RaiseCanExecuteChanged() =>
            CanExecuteChanged?.Invoke(this, EventArgs.Empty);
    }
}
