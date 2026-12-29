
namespace Comharte.Kernel.Components.Tests.Unit.Agents.Shared.Extensions;

public class ServiceCollectionExtensionsTests
{
    private class MarkerA;
    private class MarkerB;

    [Fact]
    public void IsRegistered_ReturnsFalse_WhenNotRegistered()
    {
        var services = new ServiceCollection();

        Assert.False(services.IsRegistered<MarkerA>());
    }

    [Fact]
    public void IsRegistered_ReturnsTrue_WhenRegistered()
    {
        var services = new ServiceCollection();
        services.AddSingleton<MarkerA>();

        Assert.True(services.IsRegistered<MarkerA>());
    }

    [Fact]
    public void ThrowIfRegistered_Throws_WhenAlreadyRegistered()
    {
        var services = new ServiceCollection();
        services.AddSingleton<MarkerA>();

        Assert.Throws<ConfigurationException>(() => services.ThrowIfRegistered<MarkerA>());
    }

    [Fact]
    public void ThrowIfRegistered_DoesNotThrow_WhenNotRegistered()
    {
        var services = new ServiceCollection();

        var exception = Record.Exception(() => services.ThrowIfRegistered<MarkerA>());

        Assert.Null(exception);
    }

    [Fact]
    public void EnsureSingleRegistration_RegistersMarker()
    {
        var services = new ServiceCollection();

        services.EnsureSingleRegistration<MarkerA>();

        Assert.True(services.IsRegistered<MarkerA>());
    }

    [Fact]
    public void EnsureSingleRegistration_Throws_OnSecondCall()
    {
        var services = new ServiceCollection();
        services.EnsureSingleRegistration<MarkerA>();

        Assert.Throws<ConfigurationException>(() => services.EnsureSingleRegistration<MarkerA>());
    }

    [Fact]
    public void EnsureSingleRegistration_AllowsDifferentMarkers()
    {
        var services = new ServiceCollection();
        services.EnsureSingleRegistration<MarkerA>();

        var exception = Record.Exception(() => services.EnsureSingleRegistration<MarkerB>());

        Assert.Null(exception);
    }
}
