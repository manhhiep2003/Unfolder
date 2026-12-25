namespace Unfolder.Commands
{
    public sealed class RelayAsyncCommand : AsyncCommandBase
    {
        private readonly Func<object?, Task> _execute;

        public RelayAsyncCommand(
            Func<object?, Task> execute,
            Func<object?, bool>? canExecute = null)
            : base(canExecute) => _execute = execute;

        protected override Task ExecuteAsync(object? parameter) => _execute(parameter);
    }
}
