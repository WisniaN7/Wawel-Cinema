using Microsoft.AspNetCore.Mvc;
using Moq;
using WawelCinema.Controllers;
using WawelCinema.DTOs.Reviews;
using WawelCinema.Interfaces;
using Review = WawelCinema.Models.Review;

namespace WawelCinema.Tests.Controllers;

[TestFixture]
public class ReviewsControllerTests {
    [Test]
    public async Task GetReviewById_WhenReviewExists_ReturnsOkResultWithReviewDTO() {
        var expectedReview = new Review {
            Id = 1,
            Content = "Great movie!",
            Rating = 5,
            UserId = "test-user-id",
            MovieId = 1
        };

        Mock<IReviewsRepository> mockReviewRepository = new();
        
        mockReviewRepository.Setup(repo => repo.GetByIdAsync(expectedReview.Id))
            .ReturnsAsync(expectedReview);

        ReviewsController controller = new(mockReviewRepository.Object, null!);
        IActionResult result = await controller.GetReviewById(expectedReview.Id);

        Assert.That(result, Is.InstanceOf<OkObjectResult>());

        var okResult = (OkObjectResult)result;
        Assert.That(okResult.Value, Is.InstanceOf<ReviewDTO>());

        var movieDTO = (ReviewDTO)okResult.Value;

        using (Assert.EnterMultipleScope()) {
            Assert.That(movieDTO.Id, Is.EqualTo(expectedReview.Id));
            Assert.That(movieDTO.Content, Is.EqualTo(expectedReview.Content));
            Assert.That(movieDTO.Rating, Is.EqualTo(expectedReview.Rating));
        }
    }

    [Test]
    public async Task GetReviewById_WhenReviewDoesNotExist_ReturnsNotFoundResult() {
        Mock<IReviewsRepository> mockReviewRepository = new();

        mockReviewRepository.Setup(repo => repo.GetByIdAsync(It.IsAny<int>()))
            .ReturnsAsync((Review?)null);

        ReviewsController controller = new(mockReviewRepository.Object, null!);
        IActionResult result = await controller.GetReviewById(1);

        Assert.That(result, Is.InstanceOf<NotFoundResult>());
    }
    
    [Test]
    public void CreateReview_WhenMovieDoesNotExist_ReturnsBadRequest() {
        const int NON_EXISTENT_MOVIE_ID = 999;
        
        var createReviewRequestDTO = new CreateReviewRequestDTO {
            Content = "Great movie!",
            Rating = 5,
        };

        Mock<IReviewsRepository> mockReviewRepository = new();
        Mock<IMoviesRepository> mockMoviesRepository = new();

        mockReviewRepository.Setup(repo => repo.CreateAsync(It.IsAny<Review>()))
            .ReturnsAsync((Review review) => review);
        
        mockMoviesRepository.Setup(repo => repo.MovieExists(NON_EXISTENT_MOVIE_ID))
            .ReturnsAsync(false);

        ReviewsController controller = new(mockReviewRepository.Object, mockMoviesRepository.Object);
        IActionResult result = controller.CreateReview(NON_EXISTENT_MOVIE_ID, createReviewRequestDTO).Result;

        Assert.That(result, Is.InstanceOf<BadRequestObjectResult>());
    }
}