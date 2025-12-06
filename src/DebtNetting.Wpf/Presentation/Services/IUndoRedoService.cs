namespace DebtNetting.Wpf.Presentation.Services;

public interface IUndoRedoService<T>
{
    bool CanUndo { get; }
    bool CanRedo { get; }
    void SaveState(T state);
    T? Undo();
    T? Redo();
    void PushToUndo(T state);
    void PushToRedo(T state);
    void Clear();
}
