namespace Comharte.Kernel.Components.Tests.Unit.Agents.Logger;

public class LoggerLevelControllerTests
{
    [Fact]
    public void Constructor_InitialisesGlobalSwitch()
    {
        var controller = new LoggerLevelController(LogEventLevel.Information);

        var levels = controller.GetCurrentLevels();

        Assert.Single(levels);
        Assert.Equal(LogEventLevel.Information, levels["Global"]);
    }

    [Fact]
    public void ConfigureSwitch_AddsNewSwitch_WithExplicitLevel()
    {
        var controller = new LoggerLevelController(LogEventLevel.Information);

        controller.ConfigureSwitch("Sink1", LogEventLevel.Warning);

        var levels = controller.GetCurrentLevels();
        Assert.Equal(LogEventLevel.Warning, levels["Sink1"]);
    }

    [Fact]
    public void ConfigureSwitch_InheritsGlobalLevel_WhenLevelOmitted()
    {
        var controller = new LoggerLevelController(LogEventLevel.Debug);

        controller.ConfigureSwitch("Sink1");

        var levels = controller.GetCurrentLevels();
        Assert.Equal(LogEventLevel.Debug, levels["Sink1"]);
    }

    [Fact]
    public void ConfigureSwitch_Throws_WhenKeyAlreadyExists()
    {
        var controller = new LoggerLevelController(LogEventLevel.Information);
        controller.ConfigureSwitch("Sink1");

        Assert.Throws<InternalServiceCriticalException>(() => controller.ConfigureSwitch("Sink1"));
    }

    [Fact]
    public void ChangeLevel_UpdatesExistingSwitch()
    {
        var controller = new LoggerLevelController(LogEventLevel.Information);
        controller.ConfigureSwitch("Sink1", LogEventLevel.Information);

        controller.ChangeLevel("Sink1", LogEventLevel.Error);

        Assert.Equal(LogEventLevel.Error, controller.GetCurrentLevels()["Sink1"]);
    }

    [Fact]
    public void ChangeLevel_Throws_WhenKeyNotFound()
    {
        var controller = new LoggerLevelController(LogEventLevel.Information);

        Assert.Throws<InvalidRequestException>(() => controller.ChangeLevel("Unknown", LogEventLevel.Error));
    }

    [Fact]
    public void GetCurrentLevels_ReturnsAllConfiguredSwitches()
    {
        var controller = new LoggerLevelController(LogEventLevel.Information);
        controller.ConfigureSwitch("Sink1", LogEventLevel.Warning);
        controller.ConfigureSwitch("Sink2", LogEventLevel.Error);

        var levels = controller.GetCurrentLevels();

        Assert.Equal(3, levels.Count);
        Assert.Contains("Global", levels.Keys);
        Assert.Contains("Sink1", levels.Keys);
        Assert.Contains("Sink2", levels.Keys);
    }
}
