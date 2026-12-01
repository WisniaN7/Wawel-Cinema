using WawelCinema.Helpers;
using WawelCinema.Models;

namespace WawelCinema.Interfaces;

public interface IMoviesRepository : IRepository<Movie> {
    Task<List<Movie>> GetAllAsync(QueryObject query);
    Task<bool> MovieExists(int id);
}