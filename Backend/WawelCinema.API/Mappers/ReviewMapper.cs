using WawelCinema.DTOs.Reviews;
using Review = WawelCinema.Models.Review;

namespace WawelCinema.Mappers;

public static class ReviewMapper {
    public static ReviewDTO ToReviewDTO(this Review review) => new() {
        Id =  review.Id,
        Content = review.Content,
        Rating = review.Rating,
        CreatedOn = review.CreatedOn,
        MovieId = review.MovieId,
        CreatedBy = review.User.UserName
    };
    
    public static Review ToReview(this CreateReviewRequestDTO createReviewRequestDTO, int movieId) => new() {
        MovieId = movieId,
        Content = createReviewRequestDTO.Content,
        Rating = createReviewRequestDTO.Rating,
    };
    
    public static Review ToReview(this UpdateReviewRequestDTO reviewDTO) => new() {
        Content = reviewDTO.Content,
        Rating = reviewDTO.Rating,
    };
}