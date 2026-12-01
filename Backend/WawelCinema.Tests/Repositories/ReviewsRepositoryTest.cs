using Microsoft.EntityFrameworkCore;
using WawelCinema.Data;
using WawelCinema.DTOs.Reviews;
using WawelCinema.Mappers;
using WawelCinema.Models;
using WawelCinema.Repositories;
using WawelCinema.Tests.Infrastructure;

namespace WawelCinema.Tests.Repositories;

[TestFixture]
public class ReviewsRepositoryTest : SqlServerDatabaseFixture {
    [SetUp]
    public async Task ResetDatabaseAsync() {
        await using ApplicationDBContext db = CreateDbContext();
        await db.Database.EnsureDeletedAsync();
        await db.Database.MigrateAsync();
    }

    [Test]
    public async Task GetByIdAsync_WhenReviewExists_ReturnsReview() {
        await using ApplicationDBContext db = CreateDbContext();
        Movie movie = await CreateMovieAsync(db);
        CinemaUser cinemaUser = await CreateUserAsync(db);

        var review = new Review {
            MovieId = movie.Id,
            Content = "Review 1",
            Rating = 5,
            UserId = cinemaUser.Id,
        };

        await db.Reviews.AddAsync(review);
        await db.SaveChangesAsync();

        var repository = new ReviewsRepository(db);
        Review? retrievedReview = await repository.GetByIdAsync(review.Id);

        Assert.That(retrievedReview, Is.Not.Null);

        using (Assert.EnterMultipleScope()) {
            Assert.That(retrievedReview.Id, Is.EqualTo(review.Id));
            Assert.That(retrievedReview.Content, Is.EqualTo(review.Content));
            Assert.That(retrievedReview.Rating, Is.EqualTo(review.Rating));
        }
    }

    [Test]
    public async Task GetAllAsync_WhenReviewsExist_ReturnsAllReviews() {
        await using ApplicationDBContext db = CreateDbContext();
        Movie movie = await CreateMovieAsync(db);
        CinemaUser user1 = await CreateUserAsync(db);
        CinemaUser user2 = await CreateUserAsync(db);

        var review1 = new Review {
            MovieId = movie.Id,
            Content = "Review 1",
            Rating = 5,
            UserId = user1.Id,
        };

        var review2 = new Review {
            MovieId = movie.Id,
            Content = "Review 2",
            Rating = 4,
            UserId = user2.Id,
        };

        await db.Reviews.AddRangeAsync(review1, review2);
        await db.SaveChangesAsync();

        var repository = new ReviewsRepository(db);
        List<Review> reviews = await repository.GetAllAsync();

        Assert.That(reviews, Has.Count.EqualTo(2));
        Assert.That(reviews.Select(x => x.Content), Is.EqualTo(new[] { review1.Content, review2.Content }));
    }

    [Test]
    public async Task GetByIdAsync_WhenReviewDoesNotExist_ReturnsNull() {
        await using ApplicationDBContext db = CreateDbContext();

        var repository = new ReviewsRepository(db);
        Review? retrievedReview = await repository.GetByIdAsync(999);

        Assert.That(retrievedReview, Is.Null);
    }

    [Test]
    public async Task CreateAsync_AddsReviewToDatabase() {
        await using ApplicationDBContext db = CreateDbContext();
        Movie movie = await CreateMovieAsync(db);
        CinemaUser cinemaUser = await CreateUserAsync(db);

        var review = new Review {
            MovieId = movie.Id,
            Content = "New Review",
            Rating = 5,
            UserId = cinemaUser.Id,
        };

        var repository = new ReviewsRepository(db);
        Review createdReview = await repository.CreateAsync(review);

        Assert.That(createdReview.Id, Is.GreaterThan(0));

        Review? retrievedReview = await db.Reviews.FindAsync(createdReview.Id);
        Assert.That(retrievedReview, Is.Not.Null);

        using (Assert.EnterMultipleScope()) {
            Assert.That(retrievedReview.Content, Is.EqualTo(review.Content));
            Assert.That(retrievedReview.Rating, Is.EqualTo(review.Rating));
        }
    }

    [Test]
    public async Task UpdateAsync_WhenReviewExists_UpdatesReview() {
        await using ApplicationDBContext db = CreateDbContext();
        Movie movie = await CreateMovieAsync(db);
        CinemaUser cinemaUser = await CreateUserAsync(db);

        var review = new Review {
            MovieId = movie.Id,
            Content = "Old Review",
            Rating = 3,
            UserId = cinemaUser.Id,
        };

        await db.Reviews.AddAsync(review);
        await db.SaveChangesAsync();

        var updateReviewRequestDTO = new UpdateReviewRequestDTO {
            Content = "Updated Review",
            Rating = 5
        };

        var repository = new ReviewsRepository(db);
        Review? updatedReview = await repository.UpdateAsync(review.Id, updateReviewRequestDTO.ToReview());

        Assert.That(updatedReview, Is.Not.Null);

        using (Assert.EnterMultipleScope()) {
            Assert.That(updatedReview.Content, Is.EqualTo(updateReviewRequestDTO.Content));
            Assert.That(updatedReview.Rating, Is.EqualTo(updateReviewRequestDTO.Rating));
        }

        Review? retrievedReview = await db.Reviews.FindAsync(review.Id);
        Assert.That(retrievedReview, Is.Not.Null);

        using (Assert.EnterMultipleScope()) {
            Assert.That(retrievedReview.Content, Is.EqualTo(updateReviewRequestDTO.Content));
            Assert.That(retrievedReview.Rating, Is.EqualTo(updateReviewRequestDTO.Rating));
        }
    }

    [Test]
    public async Task DeleteAsync_WhenReviewExists_DeletesReview() {
        await using ApplicationDBContext db = CreateDbContext();
        Movie movie = await CreateMovieAsync(db);
        CinemaUser cinemaUser = await CreateUserAsync(db);

        var review = new Review {
            MovieId = movie.Id,
            Content = "Review To Delete",
            Rating = 5,
            UserId = cinemaUser.Id,
        };

        await db.Reviews.AddAsync(review);
        await db.SaveChangesAsync();

        var repository = new ReviewsRepository(db);
        Review? deletedReview = await repository.DeleteAsync(review.Id);

        Assert.That(deletedReview, Is.Not.Null);
        Assert.That(deletedReview.Id, Is.EqualTo(review.Id));

        Review? retrievedReview = await db.Reviews.FindAsync(review.Id);
        Assert.That(retrievedReview, Is.Null);
    }

    private static async Task<Movie> CreateMovieAsync(ApplicationDBContext db) {
        var movie = new Movie {
            Title = "Test Movie",
            Description = "Test Description",
            Duration = new TimeSpan(2, 0, 0),
            PosterUrl = new Uri("https://example.com/poster.jpg"),
            ReleaseDate = new DateOnly(2023, 1, 1)
        };

        await db.Movies.AddAsync(movie);
        await db.SaveChangesAsync();

        return movie;
    }

    private static async Task<CinemaUser> CreateUserAsync(ApplicationDBContext db) {
        var user = new CinemaUser {
            Id = "test-user-id",
            UserName = "testuser",
            Email = "testuser@example.com",
            PasswordHash = "hashedpassword",
        };

        await db.Users.AddAsync(user);
        await db.SaveChangesAsync();

        return user;
    }
}