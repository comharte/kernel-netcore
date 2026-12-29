namespace Comharte.Kernel.Components.Tests.Unit.Agents.Repository;

public class RepositoryTests
{
    [Fact]
    public async Task ListAsync_ReturnsAllEntities_WhenNoFilter()
    {
        var (context, accessor) = TestContextFactory.CreateWithAccessor();
        context.Set<TestEntity>().AddRange(
            new TestEntity { Id = 1, Name = "Alpha", Value = 1 },
            new TestEntity { Id = 2, Name = "Beta", Value = 2 },
            new TestEntity { Id = 3, Name = "Gamma", Value = 3 });
        await context.SaveChangesAsync();

        var repository = new Repository<TestEntity>(accessor);
        var result = await repository.ListAsync(new Query<TestEntity>(), CancellationToken.None);

        Assert.Equal(3, result.Count);
    }

    [Fact]
    public async Task ListAsync_ReturnsFilteredEntities_WhenFilterProvided()
    {
        var (context, accessor) = TestContextFactory.CreateWithAccessor();
        context.Set<TestEntity>().AddRange(
            new TestEntity { Id = 1, Name = "Alpha", Value = 1 },
            new TestEntity { Id = 2, Name = "Beta", Value = 2 },
            new TestEntity { Id = 3, Name = "Alpha", Value = 3 });
        await context.SaveChangesAsync();

        var repository = new Repository<TestEntity>(accessor);
        var query = new Query<TestEntity> { Filter = e => e.Name == "Alpha" };
        var result = await repository.ListAsync(query, CancellationToken.None);

        Assert.Equal(2, result.Count);
        Assert.All(result, e => Assert.Equal("Alpha", e.Name));
    }

    [Fact]
    public async Task ListAsync_ReturnsPaged_WhenPageAndPageSizeSet()
    {
        var (context, accessor) = TestContextFactory.CreateWithAccessor();
        context.Set<TestEntity>().AddRange(
            new TestEntity { Id = 1, Name = "A", Value = 1 },
            new TestEntity { Id = 2, Name = "B", Value = 2 },
            new TestEntity { Id = 3, Name = "C", Value = 3 },
            new TestEntity { Id = 4, Name = "D", Value = 4 },
            new TestEntity { Id = 5, Name = "E", Value = 5 });
        await context.SaveChangesAsync();

        var repository = new Repository<TestEntity>(accessor);
        var query = new Query<TestEntity>
        {
            Sorts = new Queue<string>(["Name_asc"]),
            Page = 2,
            PageSize = 2
        };
        var result = await repository.ListAsync(query, CancellationToken.None);

        Assert.Equal(2, result.Count);
    }

    [Fact]
    public async Task ListAsyncWithCount_ReturnsItemsAndTotalCount_WhenPaged()
    {
        var (context, accessor) = TestContextFactory.CreateWithAccessor();
        context.Set<TestEntity>().AddRange(
            new TestEntity { Id = 1, Name = "A", Value = 1 },
            new TestEntity { Id = 2, Name = "B", Value = 2 },
            new TestEntity { Id = 3, Name = "C", Value = 3 },
            new TestEntity { Id = 4, Name = "D", Value = 4 },
            new TestEntity { Id = 5, Name = "E", Value = 5 });
        await context.SaveChangesAsync();

        var repository = new Repository<TestEntity>(accessor);
        var query = new Query<TestEntity>
        {
            Sorts = new Queue<string>(["Name_asc"]),
            Page = 1,
            PageSize = 2
        };
        var (items, count) = await repository.ListAsyncWithCount(query, CancellationToken.None);

        Assert.Equal(2, items.Count);
        Assert.Equal(5, count);
    }

    [Fact]
    public async Task ListAsyncWithCount_ReturnsFilteredCount_WhenFilterAndPaginationProvided()
    {
        var (context, accessor) = TestContextFactory.CreateWithAccessor();
        context.Set<TestEntity>().AddRange(
            new TestEntity { Id = 1, Name = "Alpha", Value = 1 },
            new TestEntity { Id = 2, Name = "Beta", Value = 2 },
            new TestEntity { Id = 3, Name = "Alpha", Value = 3 },
            new TestEntity { Id = 4, Name = "Alpha", Value = 4 },
            new TestEntity { Id = 5, Name = "Gamma", Value = 5 });
        await context.SaveChangesAsync();

        var repository = new Repository<TestEntity>(accessor);
        var query = new Query<TestEntity>
        {
            Filter = e => e.Name == "Alpha",
            Page = 1,
            PageSize = 2
        };
        var (items, count) = await repository.ListAsyncWithCount(query, CancellationToken.None);

        Assert.Equal(2, items.Count);
        Assert.Equal(3, count);
    }

    [Fact]
    public async Task ListAsyncWithCount_ReturnsMatchingCountAndItems_WhenNoPagination()
    {
        var (context, accessor) = TestContextFactory.CreateWithAccessor();
        context.Set<TestEntity>().AddRange(
            new TestEntity { Id = 1, Name = "Alpha", Value = 1 },
            new TestEntity { Id = 2, Name = "Beta", Value = 2 },
            new TestEntity { Id = 3, Name = "Gamma", Value = 3 });
        await context.SaveChangesAsync();

        var repository = new Repository<TestEntity>(accessor);
        var (items, count) = await repository.ListAsyncWithCount(new Query<TestEntity>(), CancellationToken.None);

        Assert.Equal(3, items.Count);
        Assert.Equal(3, count);
    }

    [Fact]
    public async Task ExistsAsync_ReturnsTrue_WhenEntityExists()
    {
        var (context, accessor) = TestContextFactory.CreateWithAccessor();
        context.Set<TestEntity>().Add(new TestEntity { Id = 1, Name = "Alpha", Value = 1 });
        await context.SaveChangesAsync();

        var repository = new Repository<TestEntity>(accessor);
        var query = new Query<TestEntity> { Filter = e => e.Name == "Alpha" };
        var result = await repository.ExistsAsync(query, CancellationToken.None);

        Assert.True(result);
    }

    [Fact]
    public async Task ExistsAsync_ReturnsFalse_WhenEntityNotFound()
    {
        var (context, accessor) = TestContextFactory.CreateWithAccessor();
        context.Set<TestEntity>().Add(new TestEntity { Id = 1, Name = "Alpha", Value = 1 });
        await context.SaveChangesAsync();

        var repository = new Repository<TestEntity>(accessor);
        var query = new Query<TestEntity> { Filter = e => e.Name == "Missing" };
        var result = await repository.ExistsAsync(query, CancellationToken.None);

        Assert.False(result);
    }

    [Fact]
    public async Task CountAsync_ReturnsCorrectCount()
    {
        var (context, accessor) = TestContextFactory.CreateWithAccessor();
        context.Set<TestEntity>().AddRange(
            new TestEntity { Id = 1, Name = "Alpha", Value = 1 },
            new TestEntity { Id = 2, Name = "Beta", Value = 2 },
            new TestEntity { Id = 3, Name = "Gamma", Value = 3 });
        await context.SaveChangesAsync();

        var repository = new Repository<TestEntity>(accessor);
        var result = await repository.CountAsync(new Query<TestEntity>(), CancellationToken.None);

        Assert.Equal(3, result);
    }

    [Fact]
    public async Task Add_ThenSaveChanges_PersistsEntity()
    {
        var (context, accessor) = TestContextFactory.CreateWithAccessor();
        var repository = new Repository<TestEntity>(accessor);

        repository.Add(new TestEntity { Id = 1, Name = "NewEntity", Value = 42 });
        await repository.SaveChangesAsync(CancellationToken.None);

        var result = await repository.ListAsync(new Query<TestEntity>(), CancellationToken.None);

        Assert.Single(result);
        Assert.Equal("NewEntity", result[0].Name);
    }
}
