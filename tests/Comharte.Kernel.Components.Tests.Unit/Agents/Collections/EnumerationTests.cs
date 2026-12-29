namespace Comharte.Kernel.Components.Tests.Unit.Agents.Collections;

public class EnumerationTests
{
    // Enumeration backed by static readonly fields
    private sealed class FieldStatus : Enumeration
    {
        public static readonly FieldStatus Active = new(new Guid("00000000-0000-0000-0000-000000000001"), "active");
        public static readonly FieldStatus Inactive = new(new Guid("00000000-0000-0000-0000-000000000002"), "inactive");

        private FieldStatus(Guid id, string key) : base(id, key) { }
    }

    // Enumeration backed by static properties
    private sealed class PropertyStatus : Enumeration
    {
        public static PropertyStatus Active { get; } = new(new Guid("00000000-0000-0000-0000-000000000003"), "active");
        public static PropertyStatus Inactive { get; } = new(new Guid("00000000-0000-0000-0000-000000000004"), "inactive");

        private PropertyStatus(Guid id, string key) : base(id, key) { }
    }

    // ── GetAll ─────────────────────────────────────────────────────────────

    [Fact]
    public void GetAll_WithFields_ReturnsAllMembers()
    {
        var all = Enumeration.GetAll<FieldStatus>();
        Assert.Equal(2, all.Count);
        Assert.Contains(FieldStatus.Active, all);
        Assert.Contains(FieldStatus.Inactive, all);
    }

    [Fact]
    public void GetAll_WithProperties_ReturnsAllMembers()
    {
        var all = Enumeration.GetAll<PropertyStatus>();
        Assert.Equal(2, all.Count);
        Assert.Contains(PropertyStatus.Active, all);
        Assert.Contains(PropertyStatus.Inactive, all);
    }

    [Fact]
    public void GetAll_CalledTwice_ReturnsSameElements()
    {
        var first = Enumeration.GetAll<FieldStatus>();
        var second = Enumeration.GetAll<FieldStatus>();
        Assert.Equal(first, second);
    }

    // ── SingleOrDefault ────────────────────────────────────────────────────

    [Fact]
    public void SingleOrDefault_MatchingKey_ReturnsEnumeration()
    {
        var result = Enumeration.SingleOrDefault("active", FieldStatus.Inactive);
        Assert.Equal(FieldStatus.Active, result);
    }

    [Fact]
    public void SingleOrDefault_KeyIsCaseInsensitive()
    {
        var result = Enumeration.SingleOrDefault("ACTIVE", FieldStatus.Inactive);
        Assert.Equal(FieldStatus.Active, result);
    }

    [Fact]
    public void SingleOrDefault_NullKey_ReturnsDefault()
    {
        var result = Enumeration.SingleOrDefault(null, FieldStatus.Inactive);
        Assert.Equal(FieldStatus.Inactive, result);
    }

    [Fact]
    public void SingleOrDefault_UnknownKey_ReturnsDefault()
    {
        var result = Enumeration.SingleOrDefault("unknown", FieldStatus.Inactive);
        Assert.Equal(FieldStatus.Inactive, result);
    }

    // ── Single ─────────────────────────────────────────────────────────────

    [Fact]
    public void Single_MatchingGuid_ReturnsEnumeration()
    {
        var result = Enumeration.Single<FieldStatus>(FieldStatus.Active.GlobalId);
        Assert.Equal(FieldStatus.Active, result);
    }

    [Fact]
    public void Single_NullGuid_Throws()
    {
        Assert.Throws<InvalidOperationException>(() => Enumeration.Single<FieldStatus>(null));
    }

    [Fact]
    public void Single_UnknownGuid_Throws()
    {
        Assert.Throws<InvalidOperationException>(() => Enumeration.Single<FieldStatus>(Guid.NewGuid()));
    }

    // ── Implicit conversions ───────────────────────────────────────────────

    [Fact]
    public void ImplicitGuid_ReturnsGlobalId()
    {
        Guid id = FieldStatus.Active;
        Assert.Equal(FieldStatus.Active.GlobalId, id);
    }

    [Fact]
    public void ImplicitString_ReturnsKey()
    {
        string key = FieldStatus.Active;
        Assert.Equal(FieldStatus.Active.Key, key);
    }

    // ── ToString ───────────────────────────────────────────────────────────

    [Fact]
    public void ToString_ReturnsKey()
    {
        Assert.Equal("active", FieldStatus.Active.ToString());
    }

    // ── Equality ───────────────────────────────────────────────────────────

    [Fact]
    public void Equals_SameInstance_ReturnsTrue()
    {
        Assert.True(FieldStatus.Active.Equals(FieldStatus.Active));
    }

    [Fact]
    public void Equals_DifferentInstance_ReturnsFalse()
    {
        Assert.False(FieldStatus.Active.Equals(FieldStatus.Inactive));
    }

    [Fact]
    public void Equals_Null_ReturnsFalse()
    {
        Assert.False(FieldStatus.Active.Equals(null));
    }

    [Fact]
    public void Equals_Object_SameInstance_ReturnsTrue()
    {
        Assert.True(FieldStatus.Active.Equals((object)FieldStatus.Active));
    }

    [Fact]
    public void Equals_Object_NonEnumeration_ReturnsFalse()
    {
        Assert.False(FieldStatus.Active.Equals("active"));
    }

    [Fact]
    public void GetHashCode_SameInstance_ReturnsSameValue()
    {
        Assert.Equal(FieldStatus.Active.GetHashCode(), FieldStatus.Active.GetHashCode());
    }

    [Fact]
    public void GetHashCode_DifferentInstances_ReturnsDifferentValues()
    {
        Assert.NotEqual(FieldStatus.Active.GetHashCode(), FieldStatus.Inactive.GetHashCode());
    }
}
