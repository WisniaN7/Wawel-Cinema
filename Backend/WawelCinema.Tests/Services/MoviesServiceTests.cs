using FluentResults;
using Moq;
using WawelCinema.DTOs.Movies;
using WawelCinema.Helpers;
using WawelCinema.Interfaces;
using WawelCinema.Models;
using WawelCinema.Services;

namespace WawelCinema.Tests.Services;

public class MoviesServiceTests {
    private Mock<IMoviesRepository> _mockMoviesRepository;
    private Mock<IRepository<Genre>> _mockGenresRepository;
    private Mock<IJointRepository<MovieGenre>> _mockMovieGenresRepository;

    [SetUp]
    public void Setup() {
        _mockMoviesRepository = new Mock<IMoviesRepository>();
        _mockGenresRepository = new Mock<IRepository<Genre>>();
        _mockMovieGenresRepository = new Mock<IJointRepository<MovieGenre>>();
    }

    [Test]
    public async Task GetByIdAsync_WhenMovieExists_ReturnsSuccessfulResultWithMovie() {
        const string MOVIE_TITLE = "Test Movie";

        _mockMoviesRepository.Setup(repo => repo.GetByIdAsync(It.IsAny<int>()))
            .ReturnsAsync(new Movie { Id = 1, Title = MOVIE_TITLE });

        var moviesService = new MoviesService(_mockMoviesRepository.Object, _mockGenresRepository.Object, _mockMovieGenresRepository.Object);
        Result<Movie> result = await moviesService.GetByIdAsync(1);

        using (Assert.EnterMultipleScope()) {
            Assert.That(result.IsSuccess);
            Assert.That(result.Value, Is.Not.Null);
        }

        using (Assert.EnterMultipleScope()) {
            Assert.That(result.Value.Id, Is.EqualTo(1));
            Assert.That(result.Value.Title, Is.EqualTo(MOVIE_TITLE));
        }
    }

    [Test]
    public async Task GetByIdAsync_WhenMovieDoesNotExist_ReturnsFailedResult() {
        _mockMoviesRepository.Setup(repo => repo.GetByIdAsync(It.IsAny<int>()))
            .ReturnsAsync((Movie?)null);

        var moviesService = new MoviesService(_mockMoviesRepository.Object, _mockGenresRepository.Object, _mockMovieGenresRepository.Object);
        Result<Movie> result = await moviesService.GetByIdAsync(1);

        Assert.That(result.IsFailed);
    }

    [Test]
    public async Task GetAllAsync_WhenEntitiesDoNotExist_ReturnsEmptyList() {
        _mockMoviesRepository.Setup(repo => repo.GetAllAsync(It.IsAny<QueryObject>()))
            .ReturnsAsync([]);

        var moviesService = new MoviesService(_mockMoviesRepository.Object, _mockGenresRepository.Object, _mockMovieGenresRepository.Object);
        List<Movie> result = await moviesService.GetAllAsync(new QueryObject());

        Assert.That(result, Is.Empty);
    }

    [Test]
    public async Task GetAllAsync_WhenEntitiesExist_ReturnsAllMovies() {
        List<Movie> expectedMovies = [
            new() { Id = 1, Title = "Movie 1" },
            new() { Id = 2, Title = "Movie 2" }
        ];

        _mockMoviesRepository.Setup(repo => repo.GetAllAsync(It.IsAny<QueryObject>()))
            .ReturnsAsync(expectedMovies);

        var moviesService = new MoviesService(_mockMoviesRepository.Object, _mockGenresRepository.Object, _mockMovieGenresRepository.Object);
        List<Movie> result = await moviesService.GetAllAsync(new QueryObject());

        Assert.That(result, Has.Count.EqualTo(2));

        using (Assert.EnterMultipleScope()) {
            Assert.That(result[0].Id, Is.EqualTo(1));
            Assert.That(result[0].Title, Is.EqualTo("Movie 1"));
            Assert.That(result[1].Id, Is.EqualTo(2));
            Assert.That(result[1].Title, Is.EqualTo("Movie 2"));
        }
    }

    [Test]
    public async Task CreateAsync_ReturnsSuccessfulResultWithCreatedMovie() {
        var expectedMovie = new Movie { Id = 1, Title = "New Movie" };
        
        Genre[] genres = [
            new() { Id = 1, Name = "Action" },
            new() { Id = 2, Name = "Comedy" }
        ]; 

        _mockMoviesRepository.Setup(repo => repo.CreateAsync(It.IsAny<Movie>()))
            .ReturnsAsync(expectedMovie);

        _mockGenresRepository.Setup(repo => repo.GetByIdAsync(1))
            .ReturnsAsync(genres[0]);

        _mockGenresRepository.Setup(repo => repo.GetByIdAsync(2))
            .ReturnsAsync(genres[1]);

        _mockMovieGenresRepository.Setup(repo => repo.CreateAsync(It.IsAny<MovieGenre>()))
            .ReturnsAsync((MovieGenre mg) => mg);

        var moviesService = new MoviesService(_mockMoviesRepository.Object, _mockGenresRepository.Object, _mockMovieGenresRepository.Object);

        var createMovieRequestDTO = new CreateMovieRequestDTO {
            Title = expectedMovie.Title,
            GenreIds = [1, 2]
        };

        Result<Movie> result = await moviesService.CreateAsync(createMovieRequestDTO);

        using (Assert.EnterMultipleScope()) {
            Assert.That(result.IsSuccess);
            Assert.That(result.Value, Is.Not.Null);
            Assert.That(result.Value.Id, Is.EqualTo(expectedMovie.Id));
            Assert.That(result.Value.Title, Is.EqualTo(expectedMovie.Title));
        }
    }

    [Test]
    public async Task CreateAsync_WhenGenreDoesNotExist_ReturnsFailedResult() {
        var expectedMovie = new Movie { Id = 1, Title = "New Movie" };

        _mockMoviesRepository.Setup(repo => repo.CreateAsync(It.IsAny<Movie>()))
            .ReturnsAsync(expectedMovie);

        _mockGenresRepository.Setup(repo => repo.GetByIdAsync(It.IsAny<int>()))
            .ReturnsAsync((Genre?)null);

        var moviesService = new MoviesService(_mockMoviesRepository.Object, _mockGenresRepository.Object, _mockMovieGenresRepository.Object);

        var createMovieRequestDTO = new CreateMovieRequestDTO {
            Title = expectedMovie.Title,
            GenreIds = [1, 2]
        };

        Result<Movie> result = await moviesService.CreateAsync(createMovieRequestDTO);
        Assert.That(result.IsFailed);
    }

    [Test]
    public async Task UpdateAsync_ReturnsSuccessfulResultWithUpdatedMovie() {
        var existingMovie = new Movie { Id = 1, Title = "Existing Movie" };
        var updatedMovie = new Movie { Id = 1, Title = "Updated Movie" };
        var genre1 = new Genre { Id = 1, Name = "Action" };
        var genre2 = new Genre { Id = 2, Name = "Comedy" };

        _mockMoviesRepository.Setup(repo => repo.UpdateAsync(existingMovie.Id, It.IsAny<Movie>()))
            .ReturnsAsync(updatedMovie);

        _mockGenresRepository.Setup(repo => repo.GetByIdAsync(1))
            .ReturnsAsync(genre1);

        _mockGenresRepository.Setup(repo => repo.GetByIdAsync(2))
            .ReturnsAsync(genre2);
        
        _mockMovieGenresRepository.Setup(repo => repo.CreateAsync(It.IsAny<MovieGenre>()))
            .ReturnsAsync((MovieGenre mg) => mg);

        var moviesService = new MoviesService(_mockMoviesRepository.Object, _mockGenresRepository.Object, _mockMovieGenresRepository.Object);

        var updateMovieRequestDTO = new UpdateMovieRequestDTO {
            Title = updatedMovie.Title,
            GenreIds = [1, 2]
        };

        Result<Movie> result = await moviesService.UpdateAsync(existingMovie.Id, updateMovieRequestDTO);

        using (Assert.EnterMultipleScope()) {
            Assert.That(result.IsSuccess);
            Assert.That(result.Value, Is.Not.Null);
            Assert.That(result.Value.Id, Is.EqualTo(updatedMovie.Id));
            Assert.That(result.Value.Title, Is.EqualTo(updatedMovie.Title));
        }
    }

    [Test]
    public async Task UpdateAsync_WhenMovieDoesNotExists_ReturnsFailedResult() {
        var updatedMovie = new Movie { Id = 1, Title = "Updated Movie" };
        var genre1 = new Genre { Id = 1, Name = "Action" };
        var genre2 = new Genre { Id = 2, Name = "Comedy" };

        _mockMoviesRepository.Setup(repo => repo.UpdateAsync(It.IsAny<int>(), It.IsAny<Movie>()))
            .ReturnsAsync((int _, Movie _) => null);

        _mockGenresRepository.Setup(repo => repo.GetByIdAsync(1))
            .ReturnsAsync(genre1);

        _mockGenresRepository.Setup(repo => repo.GetByIdAsync(2))
            .ReturnsAsync(genre2);

        var moviesService = new MoviesService(_mockMoviesRepository.Object, _mockGenresRepository.Object, _mockMovieGenresRepository.Object);

        var updateMovieRequestDTO = new UpdateMovieRequestDTO {
            Title = updatedMovie.Title,
            GenreIds = [1, 2]
        };

        Result<Movie> result = await moviesService.UpdateAsync(1, updateMovieRequestDTO);

        using (Assert.EnterMultipleScope()) {
            Assert.That(result.IsFailed);
            Assert.That(result.Errors[0].Message, Is.EqualTo(FailConstants.MOVIE_NOT_FOUND));
        }
    }

    [Test]
    public async Task UpdateAsync_WhenGenreDoesNotExists_ReturnsFailedResult() {
        var existingMovie = new Movie { Id = 1, Title = "Existing Movie" };
        var updatedMovie = new Movie { Id = 1, Title = "Updated Movie" };

        _mockMoviesRepository.Setup(repo => repo.UpdateAsync(existingMovie.Id, It.IsAny<Movie>()))
            .ReturnsAsync(updatedMovie);

        _mockGenresRepository.Setup(repo => repo.GetByIdAsync(It.IsAny<int>()))
            .ReturnsAsync((Genre?)null);

        var moviesService = new MoviesService(_mockMoviesRepository.Object, _mockGenresRepository.Object, _mockMovieGenresRepository.Object);

        var updateMovieRequestDTO = new UpdateMovieRequestDTO {
            Title = "Updated Movie",
            GenreIds = [1, 2]
        };

        Result<Movie> result = await moviesService.UpdateAsync(1, updateMovieRequestDTO);

        using (Assert.EnterMultipleScope()) {
            Assert.That(result.IsFailed);
        }
    }

    [Test]
    public async Task DeleteAsync_WhenMovieExists_ReturnsSuccessfulResult() {
        var movieToDelete = new Movie { Id = 1, Title = "Movie to Delete" };

        _mockMoviesRepository.Setup(repo => repo.DeleteAsync(It.IsAny<int>()))
            .ReturnsAsync(movieToDelete);

        var moviesService = new MoviesService(_mockMoviesRepository.Object, _mockGenresRepository.Object, _mockMovieGenresRepository.Object);
        Result<bool> result = await moviesService.DeleteAsync(1);

        using (Assert.EnterMultipleScope()) {
            Assert.That(result.IsSuccess);
            Assert.That(result.Value, Is.True);
        }
    }
}