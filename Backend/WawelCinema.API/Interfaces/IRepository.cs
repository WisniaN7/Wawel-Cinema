namespace WawelCinema.Interfaces;

public interface IRepository<T> {
    Task<List<T>> GetAllAsync();
    Task<T?> GetByIdAsync(int id);
    Task<T> CreateAsync(T entity);
    Task<T?> UpdateAsync(int id, T entity);
    Task<T?> DeleteAsync(int id);
}