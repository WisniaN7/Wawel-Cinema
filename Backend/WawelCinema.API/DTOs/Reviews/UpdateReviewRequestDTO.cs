namespace WawelCinema.DTOs.Reviews;

public class UpdateReviewRequestDTO {
    public string Content { get; init; } = string.Empty;
    public int Rating { get; init; }
}