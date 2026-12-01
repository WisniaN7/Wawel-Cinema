using Microsoft.EntityFrameworkCore;
using WawelCinema.Data;
using WawelCinema.Interfaces;
using WawelCinema.Models;

namespace WawelCinema.Repositories;

public class GenresRepository : IRepository<Genre> {
    private readonly ApplicationDBContext _dbContext;

    public GenresRepository(ApplicationDBContext dbContext) {
        _dbContext = dbContext;
    }
    
    public Task<List<Genre>> GetAllAsync() => _dbContext.Genres.ToListAsync();
    public Task<Genre?> GetByIdAsync(int id) => _dbContext.Genres.FirstOrDefaultAsync(g => g.Id == id);
    
    public async Task<Genre> CreateAsync(Genre genre) {
        await _dbContext.Genres.AddAsync(genre);
        await _dbContext.SaveChangesAsync();
        return genre;
    }

    public async Task<Genre?> UpdateAsync(int id, Genre genre) {
        Genre? existingGenre = await _dbContext.Genres.FirstOrDefaultAsync(g => g.Id == id);

        if (existingGenre is null)
            return null;

        existingGenre.Name = genre.Name;
        await _dbContext.SaveChangesAsync();
        return existingGenre;
    }
    
    public async Task<Genre?> DeleteAsync(int id) {
        Genre? existingGenre = await _dbContext.Genres.FirstOrDefaultAsync(g => g.Id == id);

        if (existingGenre is null)
            return null;

        _dbContext.Genres.Remove(existingGenre);
        await _dbContext.SaveChangesAsync();
        return existingGenre;
    }
}