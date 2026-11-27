using Microsoft.EntityFrameworkCore;
using WawelCinema.Data;

WebApplicationBuilder builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

builder.Services.AddDbContext<ApplicationDBContext>(options => {
    string? connectionString = builder.Configuration.GetConnectionString("WawelCinemaDatabase");
    options.UseSqlServer(connectionString);
});

const string ANGULAR_CORS_POLICY = "Angular";

builder.Services.AddCors(options => {
        options.AddPolicy(
            ANGULAR_CORS_POLICY,
            policy => {
                policy.WithOrigins("http://localhost:4200")
                    .AllowAnyHeader()
                    .AllowAnyMethod();
            }
        );
    }
);

WebApplication app = builder.Build();
app.UseCors(ANGULAR_CORS_POLICY);

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment()) {
    app.MapOpenApi();
}

app.UseHttpsRedirection();
app.Run();