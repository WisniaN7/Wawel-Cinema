using WawelCinema.Data;
using WawelCinema.Helpers;
using WawelCinema.Interfaces;
using WawelCinema.Models;
using WawelCinema.Repositories;

namespace WawelCinema.Tests.Repositories;

public class MoviesRepositoryTests : RepositoryTests<Movie> {
    protected override IRepository<Movie> CreateRepository(ApplicationDBContext db) => new MoviesRepository(db);

    protected override Movie CreateEntity(ApplicationDBContext db) => new() {
        Title = "Test Movie",
        Description = "Test Description",
        Duration = new TimeSpan(2, 0, 0),
        PosterUrl = new Uri("http://example.com/poster.jpg"),
        ReleaseDate = new DateOnly(2023, 1, 1)
    };

    protected override int GetId(Movie entity) => entity.Id;

    protected override Movie CreateUpdatedEntity(Movie entity) => new() {
        Id = entity.Id,
        Title = "Updated Test Movie",
        Description = "Updated Test Description",
        Duration = new TimeSpan(2, 30, 0),
        PosterUrl = new Uri("http://example.com/updated_poster.jpg"),
        ReleaseDate = new DateOnly(2023, 1, 2)
    };

    protected override void AssertUpdatedEntity(Movie actual, Movie expected) {
        using (Assert.EnterMultipleScope()) {
            Assert.That(actual.Title, Is.EqualTo(expected.Title));
            Assert.That(actual.Description, Is.EqualTo(expected.Description));
            Assert.That(actual.Duration, Is.EqualTo(expected.Duration));
            Assert.That(actual.PosterUrl, Is.EqualTo(expected.PosterUrl));
            Assert.That(actual.ReleaseDate, Is.EqualTo(expected.ReleaseDate));
        }
    }

    [Test]
    public async Task MovieExistsAsync_WhenMovieExists_ReturnsTrue() {
        await using ApplicationDBContext db = CreateDbContext();

        Movie movie = CreateEntity(db);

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

        Movie movie1 = CreateEntity(db);
        movie1.Title = "Movie A";
        movie1.ReleaseDate = new DateOnly(2023, 1, 1);

        Movie movie2 = CreateEntity(db);
        movie2.Title = "Movie B";
        movie2.ReleaseDate = new DateOnly(2023, 2, 1);
        
        Movie movie3 = CreateEntity(db);
        movie3.Title = "Movie C";
        movie3.ReleaseDate = new DateOnly(2023, 3, 1);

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
            Movie movie = CreateEntity(db);
            movie.Title = $"Movie {i}";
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