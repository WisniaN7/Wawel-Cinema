using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace WawelCinema.Migrations
{
    /// <inheritdoc />
    public partial class ConvertMovieAndScreeningDurationTo_TimeSpan : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<TimeSpan>(
                name: "Duration",
                table: "Movies",
                type: "time",
                nullable: false);

            migrationBuilder.Sql("""
                                 UPDATE [Movies]
                                 SET [Duration] = DATEADD(MINUTE, [DurationMinutes], CAST('00:00:00' AS time))
                                 """);

            migrationBuilder.DropColumn(
                name: "DurationMinutes",
                table: "Movies");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "DurationMinutes",
                table: "Movies",
                type: "int",
                nullable: false);

            migrationBuilder.Sql("""
                                 UPDATE [Movies]
                                 SET [Duration] = DATEDIFF(MINUTE, CAST('00:00:00' AS time), [DurationMinutes])
                                 """);

            migrationBuilder.DropColumn(
                name: "Duration",
                table: "Movies");
        }
    }
}
