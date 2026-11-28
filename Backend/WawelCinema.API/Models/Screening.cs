using WawelCinema.Enums;

namespace WawelCinema.Models;

public class Screening {
    public int Id { get; set; }
    public DateTime StartTime { get; set; }
    public TimeOnly Duration { get; set; }
    public AudioTrackType AudioTrackType { get; set; }
    public bool Is3D { get; set; }
    
    public int MovieId { get; set; }
    public Movie? Movie { get; set; }
}