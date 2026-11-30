using WawelCinema.Models;

namespace WawelCinema.Interfaces;

public interface IReviewsRepository {
    Task<List<Review>> GetAllAsync();
    Task<Review?> GetByIdAsync(int id);
    Task<Review> CreateAsync(Review review);
    Task<Review?> UpdateAsync(int id, Review review);
    Task<Review?> DeleteAsync(int id);
}