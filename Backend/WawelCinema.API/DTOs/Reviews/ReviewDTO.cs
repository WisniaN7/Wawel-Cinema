namespace WawelCinema.DTOs.Reviews;

public class ReviewDTO {
    public int Id { get; init; }
    public string Content { get; init; } = string.Empty;
    public int Rating { get; init; }
    public DateTime CreatedOn { get; init; }
    public int MovieId { get; init; }
    public string CreatedBy { get; init; } = string.Empty;
}