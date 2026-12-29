namespace Comharte.Kernel.Components.Tests.Unit.Agents.Repository;

internal class TestEntityConfiguration : IEntityTypeConfiguration<TestEntity>
{
    public void Configure(EntityTypeBuilder<TestEntity> builder)
    {
        builder.HasKey(e => e.Id);
        builder.HasDefaultSelector(dbSet => dbSet);
        builder.HasSort(e => e.Name);
        builder.HasSort(e => e.Value);
    }
}
