using Comharte.Kernel.Components.Repository;
using Comharte.Kernel.Application.Handlers.Specifications;

namespace Comharte.Kernel.Tests.Unit.Agents.Application.Specifications;

public class BaseSpecificationTests
{
    private record TestEntity : IHasGlobalId, IHasId, IHasUniqueCode, IHasAudit
    {
        public Guid GlobalId { get; init; }
        public int Id { get; init; }
        public string UniqueCode { get; init; } = string.Empty;
        public Audit Audit { get; init; } = Audit.Empty;
    }

    private record TestEntityNoInterfaces;

    private record TestSpecification : BaseSpecification<TestEntity>
    {
        public TestSpecification(bool trackEntities = true) : base(trackEntities) { }
        public TestSpecification(BaseQuery baseQuery, bool trackEntities = true) : base(baseQuery, trackEntities) { }
    }

    private record TestSpecificationNoInterfaces : BaseSpecification<TestEntityNoInterfaces>
    {
        public TestSpecificationNoInterfaces() : base() { }
    }

    // --- BaseQuery constructor ---

    [Fact]
    public void Constructor_WithBaseQuery_MapsPageProperties()
    {
        var baseQuery = new TestBaseQuery { Page = 2, PageSize = 10 };

        var spec = new TestSpecification(baseQuery);

        Assert.Equal(2, spec.Page);
        Assert.Equal(10, spec.PageSize);
    }

    [Fact]
    public void Constructor_WithBaseQuery_MapsSorts()
    {
        var sorts = new[] { "Name_asc", "Id_desc" };
        var baseQuery = new TestBaseQuery { Sorts = sorts };

        var spec = new TestSpecification(baseQuery);

        Assert.Equal(sorts, spec.Sorts);
    }

    [Fact]
    public void Constructor_WithBaseQuery_SetsTrackEntities()
    {
        var baseQuery = new TestBaseQuery();

        var spec = new TestSpecification(baseQuery, trackEntities: false);

        Assert.False(spec.TrackEntities);
    }

    [Fact]
    public void Constructor_Default_TrackEntitiesIsTrue()
    {
        var spec = new TestSpecification();

        Assert.True(spec.TrackEntities);
    }

    // --- CreateFilterByGlobalIds ---

    [Fact]
    public void CreateFilterByGlobalIds_ReturnsNull_WhenNull()
    {
        var filter = TestSpecification.CreateFilterByGlobalIds(null);

        Assert.Null(filter);
    }

    [Fact]
    public void CreateFilterByGlobalIds_ReturnsNull_WhenEmpty()
    {
        var filter = TestSpecification.CreateFilterByGlobalIds([]);

        Assert.Null(filter);
    }

    [Fact]
    public void CreateFilterByGlobalIds_ReturnsFilter_WhenProvided()
    {
        var id = Guid.NewGuid();
        var filter = TestSpecification.CreateFilterByGlobalIds([id]);

        Assert.NotNull(filter);
        var compiled = filter!.Compile();
        Assert.True(compiled(new TestEntity { GlobalId = id }));
        Assert.False(compiled(new TestEntity { GlobalId = Guid.NewGuid() }));
    }

    [Fact]
    public void CreateFilterByGlobalIds_Throws_WhenEntityDoesNotImplementInterface()
    {
        Assert.Throws<InternalServiceCriticalException>(
            () => TestSpecificationNoInterfaces.CreateFilterByGlobalIds([Guid.NewGuid()]));
    }

    // --- CreateFilterByIds ---

    [Fact]
    public void CreateFilterByIds_ReturnsNull_WhenNull()
    {
        var filter = TestSpecification.CreateFilterByIds(null);

        Assert.Null(filter);
    }

    [Fact]
    public void CreateFilterByIds_ReturnsNull_WhenEmpty()
    {
        var filter = TestSpecification.CreateFilterByIds([]);

        Assert.Null(filter);
    }

    [Fact]
    public void CreateFilterByIds_ReturnsFilter_WhenProvided()
    {
        var filter = TestSpecification.CreateFilterByIds([1, 3]);

        Assert.NotNull(filter);
        var compiled = filter!.Compile();
        Assert.True(compiled(new TestEntity { Id = 1 }));
        Assert.True(compiled(new TestEntity { Id = 3 }));
        Assert.False(compiled(new TestEntity { Id = 2 }));
    }

    [Fact]
    public void CreateFilterByIds_Throws_WhenEntityDoesNotImplementInterface()
    {
        Assert.Throws<InternalServiceCriticalException>(
            () => TestSpecificationNoInterfaces.CreateFilterByIds([1]));
    }

    // --- CreateFilterByUniqueCodes ---

    [Fact]
    public void CreateFilterByUniqueCodes_ReturnsNull_WhenNull()
    {
        var filter = TestSpecification.CreateFilterByUniqueCodes(null);

        Assert.Null(filter);
    }

    [Fact]
    public void CreateFilterByUniqueCodes_ReturnsNull_WhenEmpty()
    {
        var filter = TestSpecification.CreateFilterByUniqueCodes([]);

        Assert.Null(filter);
    }

    [Fact]
    public void CreateFilterByUniqueCodes_ReturnsFilter_WhenProvided()
    {
        var filter = TestSpecification.CreateFilterByUniqueCodes(["ABC", "DEF"]);

        Assert.NotNull(filter);
        var compiled = filter!.Compile();
        Assert.True(compiled(new TestEntity { UniqueCode = "ABC" }));
        Assert.False(compiled(new TestEntity { UniqueCode = "XYZ" }));
    }

    [Fact]
    public void CreateFilterByUniqueCodes_Throws_WhenEntityDoesNotImplementInterface()
    {
        Assert.Throws<InternalServiceCriticalException>(
            () => TestSpecificationNoInterfaces.CreateFilterByUniqueCodes(["ABC"]));
    }

    // --- CreateFilterByLastModification ---

    [Fact]
    public void CreateFilterByLastModification_ReturnsNull_WhenNull()
    {
        var filter = TestSpecification.CreateFilterByLastModification(null);

        Assert.Null(filter);
    }

    [Fact]
    public void CreateFilterByLastModification_ReturnsFilter_WhenProvided()
    {
        var cutoff = new DateTime(2026, 1, 1);
        var filter = TestSpecification.CreateFilterByLastModification(cutoff);

        Assert.NotNull(filter);
        var compiled = filter!.Compile();
        Assert.True(compiled(new TestEntity { Audit = Audit.Create("user", new DateTime(2026, 6, 1)) }));
        Assert.False(compiled(new TestEntity { Audit = Audit.Create("user", new DateTime(2025, 6, 1)) }));
    }

    [Fact]
    public void CreateFilterByLastModification_Throws_WhenEntityDoesNotImplementInterface()
    {
        Assert.Throws<InternalServiceCriticalException>(
            () => TestSpecificationNoInterfaces.CreateFilterByLastModification(DateTime.UtcNow));
    }

    // --- Helper ---

    private record TestBaseQuery : BaseQuery;
}
