using WawelCinema.Data;
using WawelCinema.Interfaces;
using WawelCinema.Models;
using WawelCinema.Repositories;

namespace WawelCinema.Tests.Repositories;

public class GenresRepositoryTests : RepositoryTests<Genre> {
    protected override IRepository<Genre> CreateRepository(ApplicationDBContext db) => new GenresRepository(db);
    protected override Genre CreateEntity(ApplicationDBContext db) => new() { Name = "Test Genre" };
    protected override int GetId(Genre entity) => entity.Id;
    protected override Genre CreateUpdatedEntity(Genre entity) => new() { Name = "Updated Test Genre" };
    
    protected override void AssertUpdatedEntity(Genre actual, Genre expected) {
        Assert.That(expected.Name, Is.EqualTo(actual.Name));
    }
}