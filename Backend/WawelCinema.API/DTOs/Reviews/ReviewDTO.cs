namespace WawelCinema.DTOs.Reviews;

public class ReviewDTO {
    public int Id { get; set; }
    public string Content { get; set; } = string.Empty;
    public int Rating { get; set; }
    public DateTime CreatedOn { get; set; }
    public int MovieId { get; set; }
    public int UserId { get; set; }
}