using FluentResults;
using Microsoft.AspNetCore.Mvc;
using Moq;
using WawelCinema.Controllers;
using WawelCinema.DTOs.Movies;
using WawelCinema.Helpers;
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
            Duration = new TimeSpan(1, 30, 0),
            PosterUrl = new Uri("https://example.com/poster.jpg"),
            ReleaseDate = new DateOnly(2023, 1, 1)
        };
        
        Mock<IMoviesService> mockService = new();
        
        mockService.Setup(repo => repo.GetByIdAsync(expectedMovie.Id))
            .ReturnsAsync(Result.Ok(expectedMovie));
        
        MoviesController controller = new(mockService.Object);
        IActionResult result = await controller.GetMovieById(1);
        
        Assert.That(result, Is.InstanceOf<OkObjectResult>());
        
        var okResult = (OkObjectResult)result;
        Assert.That(okResult.Value, Is.InstanceOf<MovieDTO>());
        
        var movieDTO = (MovieDTO)okResult.Value;
        
        using (Assert.EnterMultipleScope()) {
            Assert.That(movieDTO.Id, Is.EqualTo(expectedMovie.Id));
            Assert.That(movieDTO.Title, Is.EqualTo(expectedMovie.Title));
            Assert.That(movieDTO.Description, Is.EqualTo(expectedMovie.Description));
            Assert.That(movieDTO.Duration, Is.EqualTo(expectedMovie.Duration));
            Assert.That(movieDTO.PosterUrl, Is.EqualTo(expectedMovie.PosterUrl));
            Assert.That(movieDTO.ReleaseDate, Is.EqualTo(expectedMovie.ReleaseDate));
        }
    }
    
    [Test]
    public async Task GetMovieById_WhenMovieDoesNotExist_ReturnsNotFoundResult() {
        Mock<IMoviesService> mockService = new();
        
        mockService.Setup(service => service.GetByIdAsync(It.IsAny<int>()))
            .ReturnsAsync(Result.Fail(FailConstants.MOVIE_NOT_FOUND));
        
        MoviesController controller = new(mockService.Object);
        IActionResult result = await controller.GetMovieById(1);
        
        Assert.That(result, Is.InstanceOf<NotFoundResult>());
    }
}