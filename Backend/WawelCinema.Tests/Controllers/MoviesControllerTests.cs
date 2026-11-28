using Microsoft.AspNetCore.Mvc;
using Moq;
using WawelCinema.Controllers;
using WawelCinema.DTOs.Movies;
using WawelCinema.Interfaces;
using WawelCinema.Models;

namespace WawelCinema.Tests.Controllers;

[TestFixture]
public class MoviesControllerTests {
    [Test]
    public async Task GetMovieById_WhenMovieExists_ReturnsOkResultWithMovieDTO() {
        var expectedMovie = new Movie {
            Id = 1,
            Title = "Test Movie",
            Description = "Test Description",
            DurationMinutes = 120,
            PosterUrl = new Uri("https://example.com/poster.jpg"),
            ReleaseDate = new DateOnly(2023, 1, 1)
        };
        
        Mock<IMoviesRepository> mockRepository = new();
        
        mockRepository.Setup(repo => repo.GetByIdAsync(expectedMovie.Id))
            .ReturnsAsync(expectedMovie);
        
        MoviesController controller = new(mockRepository.Object);
        IActionResult result = await controller.GetMovieById(1);
        
        Assert.That(result, Is.InstanceOf<OkObjectResult>());
        
        var okResult = (OkObjectResult)result;
        Assert.That(okResult.Value, Is.InstanceOf<MovieDTO>());
        
        var movieDTO = (MovieDTO)okResult.Value;
        
        using (Assert.EnterMultipleScope()) {
            Assert.That(movieDTO.Id, Is.EqualTo(expectedMovie.Id));
            Assert.That(movieDTO.Title, Is.EqualTo(expectedMovie.Title));
            Assert.That(movieDTO.Description, Is.EqualTo(expectedMovie.Description));
            Assert.That(movieDTO.DurationMinutes, Is.EqualTo(expectedMovie.DurationMinutes));
            Assert.That(movieDTO.PosterUrl, Is.EqualTo(expectedMovie.PosterUrl));
            Assert.That(movieDTO.ReleaseDate, Is.EqualTo(expectedMovie.ReleaseDate));
        }
    }
    
    [Test]
    public async Task GetMovieById_WhenMovieDoesNotExist_ReturnsNotFoundResult() {
        Mock<IMoviesRepository> mockRepository = new();
        
        mockRepository.Setup(repo => repo.GetByIdAsync(It.IsAny<int>()))
            .ReturnsAsync((Movie?)null);
        
        MoviesController controller = new(mockRepository.Object);
        IActionResult result = await controller.GetMovieById(1);
        
        Assert.That(result, Is.InstanceOf<NotFoundResult>());
    }
}