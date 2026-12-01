using WawelCinema.Data;
using WawelCinema.Interfaces;
using WawelCinema.Models;
using WawelCinema.Repositories;

namespace WawelCinema.Tests.Repositories;

public class ReviewsRepositoryTests : RepositoryTests<Review> {
    protected override IRepository<Review> CreateRepository(ApplicationDBContext db) => new ReviewsRepository(db);

    protected override Review CreateEntity(ApplicationDBContext db) {
        var movie = new Movie {
            Title = "Test Movie",
            Description = "Test Description",
            Duration = new TimeSpan(2, 0, 0),
            PosterUrl = new Uri("http://example.com/poster.jpg"),
            ReleaseDate = new DateOnly(2023, 1, 1)
        };

        db.Movies.Add(movie);
        db.SaveChanges();

        var user = new CinemaUser {
            UserName = "testuser",
            Email = "testuser@example.com"
        };

        db.Users.Add(user);
        db.SaveChanges();

        return new Review {
            MovieId = movie.Id,
            UserId = user.Id,
            Rating = 5,
            Content = "Test review"
        };
    }

    protected override int GetId(Review entity) => entity.Id;

    protected override Review CreateUpdatedEntity(Review entity) => new() {
        Id = entity.Id,
        MovieId = entity.MovieId,
        UserId = entity.UserId,
        Rating = 4,
        Content = "Updated test review"
    };

    protected override void AssertUpdatedEntity(Review actual, Review expected) {
        using (Assert.EnterMultipleScope()) {
            Assert.That(actual.Rating, Is.EqualTo(expected.Rating));
            Assert.That(actual.Content, Is.EqualTo(expected.Content));
        }
    }
}