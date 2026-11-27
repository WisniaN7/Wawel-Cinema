using WawelCinema.Enums;

namespace WawelCinema.Models;

public class Screening {
    public required int Id { get; set; }
    public required DateTime StartTime { get; set; }
    public required TimeOnly Duration { get; set; }
    public required AudioTrackType AudioTrackType { get; set; }
    public required bool Is3D { get; set; }
    
    public required int MovieId { get; set; }
    public required Movie? Movie { get; set; }
}