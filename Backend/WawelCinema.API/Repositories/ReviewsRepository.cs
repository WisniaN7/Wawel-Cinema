using Microsoft.EntityFrameworkCore;
using WawelCinema.Data;
using WawelCinema.Interfaces;
using WawelCinema.Models;

namespace WawelCinema.Repositories;

public class ReviewsRepository : IRepository<Review> {
    private readonly ApplicationDBContext _dbContext;

    public ReviewsRepository(ApplicationDBContext dbContext) {
        _dbContext = dbContext;
    }
    
    public Task<List<Review>> GetAllAsync() => _dbContext.Reviews.Include(r => r.User).ToListAsync();
    public Task<Review?> GetByIdAsync(int id) => _dbContext.Reviews.Include(r => r.User).FirstOrDefaultAsync(m => m.Id == id);

    public async Task<Review> CreateAsync(Review movie) {
        await _dbContext.Reviews.AddAsync(movie);
        await _dbContext.SaveChangesAsync();
        return movie;
    }
    
    public async Task<Review?> UpdateAsync(int id, Review review) {
        Review? existingReview = await _dbContext.Reviews.FirstOrDefaultAsync(m => m.Id == id);

        if (existingReview is null)
            return null;

        existingReview.Content = review.Content;
        existingReview.Rating = review.Rating;
        await _dbContext.SaveChangesAsync();
        return existingReview;
    }
    
    public async Task<Review?> DeleteAsync(int id) {
        Review? movie = await _dbContext.Reviews.FirstOrDefaultAsync(m => m.Id == id);

        if (movie is null)
            return null;

        _dbContext.Reviews.Remove(movie);
        await _dbContext.SaveChangesAsync();
        return movie;
    }
}