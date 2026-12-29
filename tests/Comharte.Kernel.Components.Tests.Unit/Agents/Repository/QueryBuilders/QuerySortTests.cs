namespace Comharte.Kernel.Components.Tests.Unit.Agents.Repository.QueryBuilders;

public class QuerySortTests
{
    private record Item(string Name, int Value);

    [Fact]
    public void Apply_SortsAscending_WhenAscCodeProvided()
    {
        var sort = new QuerySort<Item>();
        sort.Add("Name", (Item x) => x.Name);

        var items = new List<Item>
        {
            new("Charlie", 3),
            new("Alice", 1),
            new("Bob", 2)
        }.AsQueryable();

        var codes = new Queue<string>(["Name_asc"]);
        var result = sort.Apply(items, codes).ToList();

        Assert.Equal("Alice", result[0].Name);
        Assert.Equal("Bob", result[1].Name);
        Assert.Equal("Charlie", result[2].Name);
    }

    [Fact]
    public void Apply_SortsDescending_WhenDescCodeProvided()
    {
        var sort = new QuerySort<Item>();
        sort.Add("Name", (Item x) => x.Name);

        var items = new List<Item>
        {
            new("Alice", 1),
            new("Charlie", 3),
            new("Bob", 2)
        }.AsQueryable();

        var codes = new Queue<string>(["Name_desc"]);
        var result = sort.Apply(items, codes).ToList();

        Assert.Equal("Charlie", result[0].Name);
        Assert.Equal("Bob", result[1].Name);
        Assert.Equal("Alice", result[2].Name);
    }

    [Fact]
    public void Add_Throws_WhenDuplicateCodeProvided()
    {
        var sort = new QuerySort<Item>();
        sort.Add("Name", (Item x) => x.Name);

        Assert.Throws<ArgumentException>(() => sort.Add("Name", (Item x) => x.Name));
    }

    [Fact]
    public void Apply_IgnoresUnknownSortCode_ByDefault()
    {
        var sort = new QuerySort<Item>();

        var items = new List<Item>
        {
            new("Alice", 1),
            new("Bob", 2)
        }.AsQueryable();

        var codes = new Queue<string>(["Unknown_asc"]);
        var result = sort.Apply(items, codes).ToList();

        Assert.Equal(2, result.Count);
    }

    [Fact]
    public void Apply_Throws_WhenUnknownCode_AndSuppressDisabled()
    {
        var sort = new QuerySort<Item>();

        var items = new List<Item>
        {
            new("Alice", 1)
        }.AsQueryable();

        var codes = new Queue<string>(["Unknown_asc"]);

        Assert.Throws<ArgumentException>(() => sort.Apply(items, codes, suppressSorterNotFoundException: false));
    }

    [Fact]
    public void Apply_AppliesMultipleSorts_InOrder()
    {
        var sort = new QuerySort<Item>();
        sort.Add("Name", (Item x) => x.Name);
        sort.Add("Value", (Item x) => x.Value);

        var items = new List<Item>
        {
            new("Bob", 3),
            new("Alice", 2),
            new("Alice", 1)
        }.AsQueryable();

        var codes = new Queue<string>(["Name_asc", "Value_asc"]);
        var result = sort.Apply(items, codes).ToList();

        Assert.Equal("Alice", result[0].Name);
        Assert.Equal(1, result[0].Value);
        Assert.Equal("Alice", result[1].Name);
        Assert.Equal(2, result[1].Value);
        Assert.Equal("Bob", result[2].Name);
    }
}
