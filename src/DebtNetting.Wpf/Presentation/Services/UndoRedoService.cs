using System.Collections.Generic;

namespace DebtNetting.Wpf.Presentation.Services;

internal sealed class UndoRedoService<T> : IUndoRedoService<T>
{
    private readonly Stack<T> _undoStack = new();
    private readonly Stack<T> _redoStack = new();

    public bool CanUndo => _undoStack.Count > 0;
    public bool CanRedo => _redoStack.Count > 0;

    public void SaveState(T state)
    {
        _undoStack.Push(state);
        _redoStack.Clear();
    }

    public T? Undo()
    {
        if (_undoStack.Count == 0)
            return default;

        var previousState = _undoStack.Pop();
        return previousState;
    }

    public void PushToRedo(T state)
    {
        _redoStack.Push(state);
    }

    public T? Redo()
    {
        if (_redoStack.Count == 0)
            return default;

        var nextState = _redoStack.Pop();
        return nextState;
    }

    public void PushToUndo(T state)
    {
        _undoStack.Push(state);
    }

    public void Clear()
    {
        _undoStack.Clear();
        _redoStack.Clear();
    }
}
