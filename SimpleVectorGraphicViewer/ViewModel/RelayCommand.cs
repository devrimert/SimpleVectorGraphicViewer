using System.Windows.Input;

namespace SimpleVectorGraphicViewer.ViewModel;

/// <summary>
/// Implementation of ICommand interface.
/// </summary>
public class RelayCommand : ICommand
{
    private readonly Action _execute;
    private readonly Func<bool>? _canExecute;

    /// <summary>
    /// Event raised when CanExecute state might have changed.
    /// </summary>
    public event EventHandler? CanExecuteChanged
    {
        add => CommandManager.RequerySuggested += value;
        remove => CommandManager.RequerySuggested -= value;
    }

    /// <summary>
    /// Constructor: Command that always executes.
    /// </summary>
    public RelayCommand(Action execute) : this(execute, null)
    {
    }

    /// <summary>
    /// Constructor: Command with optional condition.
    /// </summary>
    public RelayCommand(Action execute, Func<bool>? canExecute)
    {
        _execute = execute ?? throw new ArgumentNullException(nameof(execute));
        _canExecute = canExecute;
    }

    /// <summary>
    /// Determines if command can be executed.
    /// </summary>
    public bool CanExecute(object? parameter)
    {
        return _canExecute?.Invoke() ?? true;
    }

    /// <summary>
    /// Executes the command action.
    /// </summary>
    public void Execute(object? parameter)
    {
        _execute();
    }
}

/// <summary>
/// Generic RelayCommand with parameter support.
/// </summary>
public class RelayCommand<T> : ICommand
{
    private readonly Action<T?> _execute;
    private readonly Func<T?, bool>? _canExecute;

    public event EventHandler? CanExecuteChanged
    {
        add => CommandManager.RequerySuggested += value;
        remove => CommandManager.RequerySuggested -= value;
    }

    /// <summary>
    /// Constructor: Command that always executes.
    /// </summary>
    public RelayCommand(Action<T?> execute) : this(execute, null)
    {
    }

    /// <summary>
    /// Constructor: Command with optional condition.
    /// </summary>
    public RelayCommand(Action<T?> execute, Func<T?, bool>? canExecute)
    {
        _execute = execute ?? throw new ArgumentNullException(nameof(execute));
        _canExecute = canExecute;
    }

    /// <summary>
    /// Determines if command can be executed.
    /// </summary>
    public bool CanExecute(object? parameter)
    {
        return _canExecute?.Invoke((T?)parameter) ?? true;
    }

    /// <summary>
    /// Executes the command action with parameter.
    /// </summary>
    public void Execute(object? parameter)
    {
        _execute((T?)parameter);
    }
}