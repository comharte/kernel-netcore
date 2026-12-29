namespace Comharte.Kernel.Tests.Unit.Infrastructure.EventServices.Routing;

public class EventSubjectBuilderTests
{
    [Fact]
    public void BuildSubjects_DefaultSubject_IsEventTypeName()
    {
        var builder = new TestSubjectBuilder();

        var subjects = builder.BuildSubjects(["MyEvent"]).Single();

        Assert.Contains("MyEvent", subjects.Subjects);
    }

    [Fact]
    public void ClearDefaultSubjects_RemovesDefaultSubject()
    {
        var builder = new TestSubjectBuilder();
        builder.ClearDefaultSubjects("MyEvent");

        var subjects = builder.BuildSubjects(["MyEvent"]).Single();

        Assert.Empty(subjects.Subjects);
    }

    [Fact]
    public void AddSubject_AppearsInOutput()
    {
        var builder = new TestSubjectBuilder();
        builder.AddSubject("MyEvent", "custom-subject");

        var subjects = builder.BuildSubjects(["MyEvent"]).Single();

        Assert.Contains("custom-subject", subjects.Subjects);
    }

    [Fact]
    public void AddSubject_AndClearDefault_OnlyCustomSubjectPresent()
    {
        var builder = new TestSubjectBuilder();
        builder.ClearDefaultSubjects("MyEvent").AddSubject("MyEvent", "custom-subject");

        var subjects = builder.BuildSubjects(["MyEvent"]).Single();

        Assert.Equal(["custom-subject"], subjects.Subjects);
    }

    [Fact]
    public void AddSubject_ReturnsBuilderInstance_ForFluentChaining()
    {
        var builder = new TestSubjectBuilder();

        var returned = builder.AddSubject("MyEvent", "s");

        Assert.Same(builder, returned);
    }

    [Fact]
    public void ClearDefaultSubjects_ReturnsBuilderInstance_ForFluentChaining()
    {
        var builder = new TestSubjectBuilder();

        var returned = builder.ClearDefaultSubjects("MyEvent");

        Assert.Same(builder, returned);
    }

    [Fact]
    public void BuildSubjects_UnknownEventType_DefaultSubjectIsEventType()
    {
        var builder = new TestSubjectBuilder();

        var subjects = builder.BuildSubjects(["UnknownEvent"]).Single();

        Assert.Contains("UnknownEvent", subjects.Subjects);
    }

    // ── Fixtures ──────────────────────────────────────────────────────────

    private sealed class TestSubjectBuilder : EventSubjectBuilder { }
}
