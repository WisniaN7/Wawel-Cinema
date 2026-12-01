using Microsoft.EntityFrameworkCore;
using WawelCinema.Data;
using WawelCinema.DTOs.Movies;
using WawelCinema.Helpers;
using WawelCinema.Mappers;
using WawelCinema.Models;
using WawelCinema.Repositories;
using WawelCinema.Tests.Infrastructure;

namespace WawelCinema.Tests.Repositories;

[TestFixture]
public class MoviesRepositoryTest : SqlServerDatabaseFixture {
    [SetUp]
    public async Task ResetDatabaseAsync() {
        await using ApplicationDBContext db = CreateDbContext();
        await db.Database.EnsureDeletedAsync();
        await db.Database.MigrateAsync();
    }

    [Test]
    public async Task GetByIdAsync_WhenMovieExists_ReturnsMovie() {
        await using ApplicationDBContext db = CreateDbContext();

        var movie = new Movie {
            Title = "Movie 1",
            Description = "Description 1",
            Duration = new TimeSpan(2, 0, 0),
            PosterUrl = new Uri("https://example.com/poster1.jpg"),
            ReleaseDate = new DateOnly(2023, 1, 1)
        };

        await db.Movies.AddAsync(movie);
        await db.SaveChangesAsync();

        var repository = new MoviesRepository(db);
        Movie? retrievedMovie = await repository.GetByIdAsync(movie.Id);

        Assert.That(retrievedMovie, Is.Not.Null);

        using (Assert.EnterMultipleScope()) {
            Assert.That(retrievedMovie.Id, Is.EqualTo(movie.Id));
            Assert.That(retrievedMovie.Description, Is.EqualTo(movie.Description));
            Assert.That(retrievedMovie.Duration, Is.EqualTo(movie.Duration));
            Assert.That(retrievedMovie.PosterUrl, Is.EqualTo(movie.PosterUrl));
            Assert.That(retrievedMovie.ReleaseDate, Is.EqualTo(movie.ReleaseDate));
        }
    }

    [Test]
    public async Task GetAllAsync_WhenMoviesExist_ReturnsAllMovies() {
        await using ApplicationDBContext db = CreateDbContext();

        var movie1 = new Movie {
            Title = "Movie 1",
            Description = "Description 1",
            Duration = new TimeSpan(2, 0, 0),
            PosterUrl = new Uri("https://example.com/poster1.jpg"),
            ReleaseDate = new DateOnly(2023, 1, 1)
        };

        var movie2 = new Movie {
            Title = "Movie 2",
            Description = "Description 2",
            Duration = new TimeSpan(1, 30, 0),
            PosterUrl = new Uri("https://example.com/poster2.jpg"),
            ReleaseDate = new DateOnly(2023, 2, 1)
        };

        await db.Movies.AddRangeAsync(movie1, movie2);
        await db.SaveChangesAsync();

        var repository = new MoviesRepository(db);
        List<Movie> movies = await repository.GetAllAsync(new QueryObject());

        Assert.That(movies, Has.Count.EqualTo(2));
        Assert.That(movies.Select(x => x.Title), Is.EqualTo(new[] { movie1.Title, movie2.Title }));
    }

    [Test]
    public async Task GetByIdAsync_WhenMovieDoesNotExist_ReturnsNull() {
        await using ApplicationDBContext db = CreateDbContext();

        var repository = new MoviesRepository(db);
        Movie? retrievedMovie = await repository.GetByIdAsync(999);

        Assert.That(retrievedMovie, Is.Null);
    }

    [Test]
    public async Task CreateAsync_AddsMovieToDatabase() {
        await using ApplicationDBContext db = CreateDbContext();

        var movie = new Movie {
            Title = "New Movie",
            Description = "Description 1",
            Duration = new TimeSpan(2, 0, 0),
            PosterUrl = new Uri("https://example.com/poster1.jpg"),
            ReleaseDate = new DateOnly(2023, 1, 1)
        };

        var repository = new MoviesRepository(db);
        Movie createdMovie = await repository.CreateAsync(movie);

        Assert.That(createdMovie.Id, Is.GreaterThan(0));

        Movie? retrievedMovie = await db.Movies.FindAsync(createdMovie.Id);
        Assert.That(retrievedMovie, Is.Not.Null);

        using (Assert.EnterMultipleScope()) {
            Assert.That(retrievedMovie.Title, Is.EqualTo(movie.Title));
            Assert.That(retrievedMovie.Description, Is.EqualTo(movie.Description));
            Assert.That(retrievedMovie.Duration, Is.EqualTo(movie.Duration));
            Assert.That(retrievedMovie.PosterUrl, Is.EqualTo(movie.PosterUrl));
            Assert.That(retrievedMovie.ReleaseDate, Is.EqualTo(movie.ReleaseDate));
        }
    }

    [Test]
    public async Task UpdateAsync_WhenMovieExists_UpdatesMovie() {
        await using ApplicationDBContext db = CreateDbContext();

        var movie = new Movie {
            Title = "Original Movie",
            Description = "Original Description",
            Duration = new TimeSpan(2, 0, 0),
            PosterUrl = new Uri("https://example.com/original_poster.jpg"),
            ReleaseDate = new DateOnly(2023, 1, 1)
        };

        await db.Movies.AddAsync(movie);
        await db.SaveChangesAsync();

        var updateMovieRequestDTO = new UpdateMovieRequestDTO {
            Title = "Updated Movie",
            Description = "Updated Description",
            Duration = new TimeSpan(2, 30, 0),
            PosterUrl = new Uri("https://example.com/updated_poster.jpg"),
            ReleaseDate = new DateOnly(2023, 2, 1)
        };

        var repository = new MoviesRepository(db);
        Movie? updatedMovie = await repository.UpdateAsync(movie.Id, updateMovieRequestDTO.ToMovie());

        Assert.That(updatedMovie, Is.Not.Null);

        using (Assert.EnterMultipleScope()) {
            Assert.That(updatedMovie.Title, Is.EqualTo(updateMovieRequestDTO.Title));
            Assert.That(updatedMovie.Description, Is.EqualTo(updateMovieRequestDTO.Description));
            Assert.That(updatedMovie.Duration, Is.EqualTo(updateMovieRequestDTO.Duration));
            Assert.That(updatedMovie.PosterUrl, Is.EqualTo(updateMovieRequestDTO.PosterUrl));
            Assert.That(updatedMovie.ReleaseDate, Is.EqualTo(updateMovieRequestDTO.ReleaseDate));
        }

        Movie? retrievedMovie = await db.Movies.FindAsync(movie.Id);
        Assert.That(retrievedMovie, Is.Not.Null);

        using (Assert.EnterMultipleScope()) {
            Assert.That(retrievedMovie.Title, Is.EqualTo(updateMovieRequestDTO.Title));
            Assert.That(retrievedMovie.Description, Is.EqualTo(updateMovieRequestDTO.Description));
            Assert.That(retrievedMovie.Duration, Is.EqualTo(updateMovieRequestDTO.Duration));
            Assert.That(retrievedMovie.PosterUrl, Is.EqualTo(updateMovieRequestDTO.PosterUrl));
            Assert.That(retrievedMovie.ReleaseDate, Is.EqualTo(updateMovieRequestDTO.ReleaseDate));
        }
    }

    [Test]
    public async Task DeleteAsync_WhenMovieExists_DeletesMovie() {
        await using ApplicationDBContext db = CreateDbContext();

        var movie = new Movie {
            Title = "Movie To Delete",
            Description = "Description 1",
            Duration = new TimeSpan(2, 0, 0),
            PosterUrl = new Uri("https://example.com/poster1.jpg"),
            ReleaseDate = new DateOnly(2023, 1, 1)
        };

        await db.Movies.AddAsync(movie);
        await db.SaveChangesAsync();

        var repository = new MoviesRepository(db);
        Movie? deletedMovie = await repository.DeleteAsync(movie.Id);

        Assert.That(deletedMovie, Is.Not.Null);
        Assert.That(deletedMovie.Id, Is.EqualTo(movie.Id));

        Movie? retrievedMovie = await db.Movies.FindAsync(movie.Id);
        Assert.That(retrievedMovie, Is.Null);
    }

    [Test]
    public async Task MovieExistsAsync_WhenMovieExists_ReturnsTrue() {
        await using ApplicationDBContext db = CreateDbContext();

        var movie = new Movie {
            Title = "Existing Movie",
            Description = "Description 1",
            Duration = new TimeSpan(2, 0, 0),
            PosterUrl = new Uri("https://example.com/poster1.jpg"),
            ReleaseDate = new DateOnly(2023, 1, 1)
        };

        await db.Movies.AddAsync(movie);
        await db.SaveChangesAsync();

        var repository = new MoviesRepository(db);
        bool exists = await repository.MovieExists(movie.Id);

        Assert.That(exists, Is.True);
    }

    [Test]
    public async Task MovieExistsAsync_WhenMovieDoesNotExist_ReturnsFalse() {
        await using ApplicationDBContext db = CreateDbContext();

        var repository = new MoviesRepository(db);
        bool exists = await repository.MovieExists(999);

        Assert.That(exists, Is.False);
    }

    [Test]
    public async Task GetAllAsync_WithQueryObject_ReturnsFilteredAndSortedMovies() {
        await using ApplicationDBContext db = CreateDbContext();

        var movie1 = new Movie {
            Title = "Movie A",
            Description = "Description 1",
            Duration = new TimeSpan(2, 0, 0),
            PosterUrl = new Uri("https://example.com/poster1.jpg"),
            ReleaseDate = new DateOnly(2023, 1, 1)
        };

        var movie2 = new Movie {
            Title = "Movie B",
            Description = "Description 2",
            Duration = new TimeSpan(1, 30, 0),
            PosterUrl = new Uri("https://example.com/poster2.jpg"),
            ReleaseDate = new DateOnly(2023, 2, 1)
        };

        var movie3 = new Movie {
            Title = "Movie C",
            Description = "Description 3",
            Duration = new TimeSpan(1, 45, 0),
            PosterUrl = new Uri("https://example.com/poster3.jpg"),
            ReleaseDate = new DateOnly(2023, 3, 1)
        };

        await db.Movies.AddRangeAsync(movie1, movie2, movie3);
        await db.SaveChangesAsync();

        var queryObject = new QueryObject {
            Title = "Movie",
            ReleaseDateFrom = new DateOnly(2023, 2, 1),
            SortBy = "releaseDate",
            SortDescending = true
        };

        var repository = new MoviesRepository(db);
        List<Movie> filteredMovies = await repository.GetAllAsync(queryObject);

        Assert.That(filteredMovies, Has.Count.EqualTo(2));

        using (Assert.EnterMultipleScope()) {
            Assert.That(filteredMovies[0].Title, Is.EqualTo(movie3.Title));
            Assert.That(filteredMovies[1].Title, Is.EqualTo(movie2.Title));
        }
    }
    
    [Test]
    public async Task GetAllAsync_WithPagination_ReturnsCorrectPage() {
        await using ApplicationDBContext db = CreateDbContext();

        for (var i = 1; i <= 10; i++) {
            var movie = new Movie {
                Title = $"Movie {i}",
                Description = $"Description {i}",
                Duration = new TimeSpan(1, 30 + i, 0),
                PosterUrl = new Uri($"https://example.com/poster{i}.jpg"),
                ReleaseDate = new DateOnly(2023, 1, i)
            };
            await db.Movies.AddAsync(movie);
        }
        
        await db.SaveChangesAsync();

        var queryObject = new QueryObject {
            PageNumber = 2,
            PageSize = 3
        };

        var repository = new MoviesRepository(db);
        List<Movie> pagedMovies = await repository.GetAllAsync(queryObject);

        Assert.That(pagedMovies, Has.Count.EqualTo(3));

        using (Assert.EnterMultipleScope()) {
            Assert.That(pagedMovies[0].Title, Is.EqualTo("Movie 4"));
            Assert.That(pagedMovies[1].Title, Is.EqualTo("Movie 5"));
            Assert.That(pagedMovies[2].Title, Is.EqualTo("Movie 6"));
        }
    }
}