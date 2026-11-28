using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Testcontainers.MsSql;
using WawelCinema.Data;

namespace WawelCinema.Tests.Infrastructure;

public class SqlServerDatabaseFixture {
    private MsSqlContainer _container;

    [OneTimeSetUp]
    public async Task InitializeAsync() {
        _container = new MsSqlBuilder("mcr.microsoft.com/mssql/server:2022-latest")
            .Build();

        await _container.StartAsync();
    }

    [OneTimeTearDown]
    public async Task DisposeAsync() {
        await _container.DisposeAsync();
    }

    public ApplicationDBContext CreateDbContext() {
        string connectionString = new SqlConnectionStringBuilder(_container.GetConnectionString()) {
            InitialCatalog = "WawelCinemaTests"
        }.ConnectionString;

        DbContextOptions<ApplicationDBContext> options = new DbContextOptionsBuilder<ApplicationDBContext>()
            .UseSqlServer(connectionString)
            .Options;

        return new ApplicationDBContext(options);
    }
}