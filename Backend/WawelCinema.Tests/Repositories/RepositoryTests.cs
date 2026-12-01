using Microsoft.EntityFrameworkCore;
using WawelCinema.Data;
using WawelCinema.Interfaces;
using WawelCinema.Tests.Infrastructure;

namespace WawelCinema.Tests.Repositories;

public abstract class RepositoryTests<TEntity> : SqlServerDatabaseFixture where TEntity : class {
    protected abstract IRepository<TEntity> CreateRepository(ApplicationDBContext db);
    protected abstract TEntity CreateEntity(ApplicationDBContext db);
    protected abstract int GetId(TEntity entity);
    protected abstract TEntity CreateUpdatedEntity(TEntity entity);

    [SetUp]
    public async Task ResetDatabaseAsync() {
        await using ApplicationDBContext db = CreateDbContext();
        await db.Database.EnsureDeletedAsync();
        await db.Database.MigrateAsync();
    }

    [Test]
    public async Task GetByIdAsync_WhenEntityExists_ReturnsEntity() {
        await using ApplicationDBContext db = CreateDbContext();

        TEntity entity = CreateEntity(db);
        await db.Set<TEntity>().AddAsync(entity);
        await db.SaveChangesAsync();

        IRepository<TEntity> repository = CreateRepository(db);
        TEntity? retrieved = await repository.GetByIdAsync(GetId(entity));

        using (Assert.EnterMultipleScope()) {
            Assert.That(retrieved, Is.Not.Null);
            Assert.That(GetId(retrieved!), Is.EqualTo(GetId(entity)));
        }
    }

    [Test]
    public async Task GetByIdAsync_WhenEntityDoesNotExist_ReturnsNull() {
        await using ApplicationDBContext db = CreateDbContext();

        IRepository<TEntity> repository = CreateRepository(db);
        TEntity? retrieved = await repository.GetByIdAsync(999);
        Assert.That(retrieved, Is.Null);
    }

    [Test]
    public async Task GetAllAsync_WhenEntitiesExist_ReturnsAllEntities() {
        await using ApplicationDBContext db = CreateDbContext();

        TEntity entity1 = CreateEntity(db);
        TEntity entity2 = CreateEntity(db);

        await db.Set<TEntity>().AddRangeAsync(entity1, entity2);
        await db.SaveChangesAsync();

        IRepository<TEntity> repository = CreateRepository(db);
        List<TEntity> entities = await repository.GetAllAsync();
        Assert.That(entities, Has.Count.EqualTo(2));
    }

    [Test]
    public async Task CreateAsync_AddsEntityToDatabase() {
        await using ApplicationDBContext db = CreateDbContext();

        TEntity entity = CreateEntity(db);
        IRepository<TEntity> repository = CreateRepository(db);
        TEntity created = await repository.CreateAsync(entity);

        Assert.That(GetId(created), Is.GreaterThan(0));
        TEntity? retrieved = await db.Set<TEntity>().FindAsync(GetId(created));

        using (Assert.EnterMultipleScope()) {
            Assert.That(retrieved, Is.Not.Null);
            Assert.That(GetId(retrieved!), Is.EqualTo(GetId(created)));
        }
    }

    [Test]
    public async Task UpdateAsync_WhenEntityExists_UpdatesEntity() {
        await using ApplicationDBContext db = CreateDbContext();

        TEntity entity = CreateEntity(db);

        await db.Set<TEntity>().AddAsync(entity);
        await db.SaveChangesAsync();

        TEntity updatedEntity = CreateUpdatedEntity(entity);
        IRepository<TEntity> repository = CreateRepository(db);

        TEntity? result = await repository.UpdateAsync(GetId(entity), updatedEntity);
        Assert.That(result, Is.Not.Null);

        TEntity? retrieved = await db.Set<TEntity>().FindAsync(GetId(entity));
        Assert.That(retrieved, Is.Not.Null);

        AssertUpdatedEntity(result!, updatedEntity);
        AssertUpdatedEntity(retrieved!, updatedEntity);
    }

    [Test]
    public async Task DeleteAsync_WhenEntityExists_DeletesEntity() {
        await using ApplicationDBContext db = CreateDbContext();

        TEntity entity = CreateEntity(db);

        await db.Set<TEntity>().AddAsync(entity);
        await db.SaveChangesAsync();

        IRepository<TEntity> repository = CreateRepository(db);
        TEntity? deleted = await repository.DeleteAsync(GetId(entity));

        using (Assert.EnterMultipleScope()) {
            Assert.That(deleted, Is.Not.Null);
            Assert.That(GetId(deleted!), Is.EqualTo(GetId(entity)));
        }

        TEntity? retrieved = await db.Set<TEntity>().FindAsync(GetId(entity));
        Assert.That(retrieved, Is.Null);
    }

    protected abstract void AssertUpdatedEntity(TEntity actual, TEntity expected);
}