namespace WawelCinema.Interfaces;

public interface IJointRepository<T> {
    Task<List<T>> GetAllAsync();
    Task<T> CreateAsync(T entity);
    Task<T?> DeleteAsync(T entity);
}