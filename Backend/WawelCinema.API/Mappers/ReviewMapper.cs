using WawelCinema.DTOs.Reviews;
using WawelCinema.Models;

namespace WawelCinema.Mappers;

public static class ReviewMapper {
    public static ReviewDTO ToReviewDTO(this Review review) => new() {
        Id = review.Id,
        Content = review.Content,
        Rating = review.Rating,
        CreatedOn = review.CreatedOn,
        MovieId = review.MovieId,
        UserId = review.UserId
    };
}