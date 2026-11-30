namespace WawelCinema.DTOs.Reviews;

public class CreateReviewRequestDTO {
    public string Content { get; init; } = string.Empty;
    public int Rating { get; init; }
}