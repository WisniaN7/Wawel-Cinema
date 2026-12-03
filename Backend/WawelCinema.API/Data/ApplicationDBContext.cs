using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using WawelCinema.Helpers;
using WawelCinema.Models;

namespace WawelCinema.Data;

public class ApplicationDBContext : IdentityDbContext<CinemaUser> {
    public ApplicationDBContext(DbContextOptions<ApplicationDBContext> options) : base(options) { }
    
    public DbSet<Cinema> Cinemas { get; set; }
    public DbSet<Movie> Movies { get; set; }
    public DbSet<Genre> Genres { get; set; }
    public DbSet<Review> Reviews { get; set; }
    public DbSet<MovieGenres> MovieGenres { get; set; }

    protected override void OnModelCreating(ModelBuilder builder) {
        base.OnModelCreating(builder);
        
        List<IdentityRole> roles = [
            new() { Id = "fdbe7dbc-ee9d-4c7a-ae15-45dc74bf0367", Name = UserRoleHelpers.USER, NormalizedName = UserRoleHelpers.USER.ToUpper(), ConcurrencyStamp = "9745b755-a58b-4012-8e80-186809f71534",},
            new() { Id = "0e8d0b00-b1c7-4667-9f8a-7a88d548e6e5", Name = UserRoleHelpers.ADMIN, NormalizedName = UserRoleHelpers.ADMIN.ToUpper(), ConcurrencyStamp = "08e4eea8-6a2b-4e31-819f-28066c4e07a1", }
        ];
        
        builder.Entity<IdentityRole>().HasData(roles);
        builder.Entity<MovieGenres>().HasKey(mg => new { mg.MovieId, mg.GenreId });
        
        builder.Entity<MovieGenres>()
            .HasOne(mg => mg.Movie)
            .WithMany(m => m.MovieGenres)
            .HasForeignKey(mg => mg.MovieId);
        
        builder.Entity<MovieGenres>()
            .HasOne(mg => mg.Genre)
            .WithMany(g => g.MovieGenres)
            .HasForeignKey(mg => mg.GenreId);
    }
}