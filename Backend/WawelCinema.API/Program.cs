using Microsoft.EntityFrameworkCore;
using WawelCinema.Data;
using WawelCinema.Interfaces;
using WawelCinema.Repositories;

WebApplicationBuilder builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllers();
builder.Services.AddControllers().AddNewtonsoftJson(options => {
    options.SerializerSettings.ReferenceLoopHandling = Newtonsoft.Json.ReferenceLoopHandling.Ignore; 
});

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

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

builder.Services.AddScoped<IMoviesRepository, MoviesRepository>();

WebApplication app = builder.Build();
app.UseCors(ANGULAR_CORS_POLICY);

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment()) {
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.MapControllers();
app.Run();