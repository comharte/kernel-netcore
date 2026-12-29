namespace Comharte.Kernel.Components.Tests.Unit.Agents.Repository.QueryBuilders;

public class QuerySelectorTests
{
    [Fact]
    public void Add_Throws_WhenDuplicateCodeProvided()
    {
        var selector = new QuerySelector<TestEntity>();
        selector.Add("scope1", dbSet => dbSet);

        Assert.Throws<ArgumentException>(() => selector.Add("scope1", dbSet => dbSet));
    }

    [Fact]
    public void AddDefault_Throws_WhenCalledTwice()
    {
        var selector = new QuerySelector<TestEntity>();
        selector.AddDefault(dbSet => dbSet);

        Assert.Throws<ArgumentException>(() => selector.AddDefault(dbSet => dbSet));
    }

    [Fact]
    public async Task Select_ReturnsDefaultSelector_WhenNullScope()
    {
        using var context = TestContextFactory.Create();
        context.Set<TestEntity>().AddRange(
            new TestEntity { Id = 1, Name = "Alpha", Value = 1 },
            new TestEntity { Id = 2, Name = "Beta", Value = 2 });
        await context.SaveChangesAsync();

        var selector = new QuerySelector<TestEntity>();
        selector.AddDefault(dbSet => dbSet.Where(x => true));

        var dbSet = context.Set<TestEntity>();
        var result = await selector.Select(dbSet, null).ToListAsync();

        Assert.Equal(2, result.Count);
    }

    [Fact]
    public async Task Select_ReturnsNamedSelector_WhenScopeProvided()
    {
        using var context = TestContextFactory.Create();
        context.Set<TestEntity>().AddRange(
            new TestEntity { Id = 1, Name = "Alpha", Value = 10 },
            new TestEntity { Id = 2, Name = "Beta", Value = 20 });
        await context.SaveChangesAsync();

        var selector = new QuerySelector<TestEntity>();
        selector.AddDefault(dbSet => dbSet);
        selector.Add("high-value", dbSet => dbSet.Where(x => x.Value > 15));

        var dbSet = context.Set<TestEntity>();
        var result = await selector.Select(dbSet, "high-value").ToListAsync();

        Assert.Single(result);
        Assert.Equal("Beta", result[0].Name);
    }

    [Fact]
    public void Select_Throws_WhenSelectorNotFound()
    {
        using var context = TestContextFactory.Create();
        var dbSet = context.Set<TestEntity>();

        var selector = new QuerySelector<TestEntity>();
        selector.AddDefault(dbSet => dbSet);

        Assert.Throws<ArgumentException>(() => selector.Select(dbSet, "missing"));
    }
}
