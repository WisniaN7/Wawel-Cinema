using Microsoft.AspNetCore.Mvc;
using Moq;
using WawelCinema.Controllers;
using WawelCinema.DTOs.Genres;
using WawelCinema.Interfaces;
using WawelCinema.Models;

namespace WawelCinema.Tests.Controllers;

[TestFixture]
public class GenresControllerTests {
    [Test]
    public async Task GetGenreById_WhenGenreExists_ReturnsOkResultWithGenreDTO() {
        var expectedGenre = new Genre {
            Id = 1,
            Name = "Action"
        };
        
        Mock<IRepository<Genre>> mockRepository = new();
        
        mockRepository.Setup(repo => repo.GetByIdAsync(expectedGenre.Id))
            .ReturnsAsync(expectedGenre);
        
        GenresController controller = new(mockRepository.Object);
        IActionResult result = await controller.GetGenreById(1);
        
        Assert.That(result, Is.InstanceOf<OkObjectResult>());
        
        var okResult = (OkObjectResult)result;
        Assert.That(okResult.Value, Is.InstanceOf<GenreDTO>());
        
        var genreDTO = (GenreDTO)okResult.Value;
        
        using (Assert.EnterMultipleScope()) {
            Assert.That(genreDTO.Id, Is.EqualTo(expectedGenre.Id));
            Assert.That(genreDTO.Name, Is.EqualTo(expectedGenre.Name));
        }
    }
    
    [Test]
    public async Task GetGenreById_WhenGenreDoesNotExist_ReturnsNotFoundResult() {
        Mock<IRepository<Genre>> mockRepository = new();
        
        mockRepository.Setup(repo => repo.GetByIdAsync(It.IsAny<int>()))
            .ReturnsAsync((Genre?)null);
        
        GenresController controller = new(mockRepository.Object);
        IActionResult result = await controller.GetGenreById(1);
        
        Assert.That(result, Is.InstanceOf<NotFoundResult>());
    }
}