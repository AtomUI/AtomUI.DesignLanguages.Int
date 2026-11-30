using System.Windows.Input;

namespace ThemeIntGallery.Commands;

/// <summary>
/// Synchronous <see cref="ICommand"/> implementation for UI actions that does not toggle
/// <see cref="ICommand.CanExecute(object?)"/> during execution.
/// </summary>
public sealed class RelayCommand : ICommand
{
    private readonly Action _execute;
    private readonly Func<bool>? _canExecute;

    /// <summary>
    /// Initializes a new instance of the <see cref="RelayCommand"/> class.
    /// </summary>
    /// <param name="execute">The synchronous action to invoke when the command executes.</param>
    /// <param name="canExecute">Optional predicate determining whether the command can execute.</param>
    public RelayCommand(Action execute, Func<bool>? canExecute = null)
    {
        ArgumentNullException.ThrowIfNull(execute);
        _execute    = execute;
        _canExecute = canExecute;
    }

    /// <inheritdoc />
    public event EventHandler? CanExecuteChanged;

    /// <summary>
    /// Determines whether the command can execute in its current state.
    /// </summary>
    public bool CanExecute() => _canExecute?.Invoke() ?? true;

    /// <summary>
    /// Executes the command if <see cref="CanExecute()"/> returns <see langword="true"/>.
    /// </summary>
    public void Execute()
    {
        if (CanExecute())
        {
            _execute();
        }
    }

    /// <summary>
    /// Raises <see cref="CanExecuteChanged"/> so bound controls re-evaluate <see cref="CanExecute()"/>.
    /// </summary>
    public void NotifyCanExecuteChanged() => CanExecuteChanged?.Invoke(this, EventArgs.Empty);

    bool ICommand.CanExecute(object? parameter) => CanExecute();

    void ICommand.Execute(object? parameter) => Execute();
}

/// <summary>
/// Parameterized synchronous <see cref="ICommand"/> implementation for UI actions that does not toggle
/// <see cref="ICommand.CanExecute(object?)"/> during execution.
/// </summary>
/// <typeparam name="T">The strongly-typed command parameter.</typeparam>
public sealed class RelayCommand<T> : ICommand
{
    private readonly Action<T> _execute;
    private readonly Func<T, bool>? _canExecute;

    /// <summary>
    /// Initializes a new instance of the <see cref="RelayCommand{T}"/> class.
    /// </summary>
    /// <param name="execute">The synchronous action to invoke when the command executes.</param>
    /// <param name="canExecute">Optional predicate determining whether the command can execute for a parameter.</param>
    public RelayCommand(Action<T> execute, Func<T, bool>? canExecute = null)
    {
        ArgumentNullException.ThrowIfNull(execute);
        _execute    = execute;
        _canExecute = canExecute;
    }

    /// <inheritdoc />
    public event EventHandler? CanExecuteChanged;

    /// <summary>
    /// Determines whether the command can execute for the specified <paramref name="parameter"/>.
    /// </summary>
    public bool CanExecute(T parameter) => _canExecute?.Invoke(parameter) ?? true;

    /// <summary>
    /// Executes the command with <paramref name="parameter"/> if <see cref="CanExecute(T)"/> returns <see langword="true"/>.
    /// </summary>
    public void Execute(T parameter)
    {
        if (CanExecute(parameter))
        {
            _execute(parameter);
        }
    }

    /// <summary>
    /// Raises <see cref="CanExecuteChanged"/> so bound controls re-evaluate <see cref="CanExecute(T)"/>.
    /// </summary>
    public void NotifyCanExecuteChanged() => CanExecuteChanged?.Invoke(this, EventArgs.Empty);

    bool ICommand.CanExecute(object? parameter) =>
        TryExtractParameter(parameter, out var value) && CanExecute(value);

    void ICommand.Execute(object? parameter)
    {
        if (TryExtractParameter(parameter, out var value))
        {
            Execute(value);
        }
    }

    private static bool TryExtractParameter(object? parameter, out T value)
    {
        if (parameter is T typed)
        {
            value = typed;
            return true;
        }

        if (parameter is null && default(T) is null)
        {
            value = default!;
            return true;
        }

        value = default!;
        return false;
    }
}
