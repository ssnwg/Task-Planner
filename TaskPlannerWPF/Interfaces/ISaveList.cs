namespace TaskPlannerWPF.Interfaces;

/// <summary>Контракт для любого класса, который сохраняет и загружает список.</summary>
public interface ISaveList<T>
{
    T Load(string path);
    void Save(T data, string path);
}
