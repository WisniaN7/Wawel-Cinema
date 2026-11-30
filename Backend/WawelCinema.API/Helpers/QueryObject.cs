namespace WawelCinema.Helpers;

public class QueryObject {
    public string? Title { get; set; } = null;
    public DateOnly? ReleaseDateFrom { get; set; } = null;
    public DateOnly? ReleaseDateTo { get; set; } = null;
    public string? SortBy { get; set; } = null;
    public bool SortDescending { get; set; } = false;
    public int PageNumber { get; set; } = 1;
    public int PageSize { get; set; } = 20;
}