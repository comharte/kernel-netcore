namespace Comharte.Kernel.Components.Tests.Unit.Agents.Threading;

public class SchedulerFireAndForgetTests
{
    [Fact]
    public void ActiveScheduling_InitiallyTrue()
    {
        Assert.True(new SchedulerFireAndForget().ActiveScheduling);
    }

    [Fact]
    public async Task Delay_ReturnsCompletedTask()
    {
        var scheduler = new SchedulerFireAndForget();
        await scheduler.Delay(CancellationToken.None);
    }

    [Fact]
    public async Task Delay_SetsActiveSchedulingToFalse()
    {
        var scheduler = new SchedulerFireAndForget();
        await scheduler.Delay(CancellationToken.None);
        Assert.False(scheduler.ActiveScheduling);
    }

    [Fact]
    public async Task DelayOnException_ReturnsCompletedTask()
    {
        var scheduler = new SchedulerFireAndForget();
        await scheduler.DelayOnException(new Exception(), CancellationToken.None);
    }

    [Fact]
    public async Task DelayOnException_SetsActiveSchedulingToFalse()
    {
        var scheduler = new SchedulerFireAndForget();
        await scheduler.DelayOnException(new Exception(), CancellationToken.None);
        Assert.False(scheduler.ActiveScheduling);
    }
}
