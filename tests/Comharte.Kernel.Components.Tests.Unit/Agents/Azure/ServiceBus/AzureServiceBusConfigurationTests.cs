namespace Comharte.Kernel.Components.Tests.Unit.Agents.Azure.ServiceBus;

public class AzureServiceBusConfigurationTests
{
    private static AzureServiceBusConfiguration BuildValid()
        => new()
        {
            Senders = new Dictionary<string, AzureServiceBusConfiguration.EntityModel>
            {
                ["orders"] = new() { HostName = "mybus.servicebus.windows.net", EntityPath = "orders-queue" }
            },
            Processors = new Dictionary<string, AzureServiceBusConfiguration.EntityModel>
            {
                ["events"] = new() { HostName = "mybus.servicebus.windows.net", EntityPath = "events-topic", SubscriptionName = "my-sub" }
            }
        };

    [Fact]
    public void Validate_ValidConfiguration_DoesNotThrow()
    {
        var config = BuildValid();
        var ex = Record.Exception(config.Validate);
        Assert.Null(ex);
    }

    [Fact]
    public void Validate_EmptySendersAndProcessors_DoesNotThrow()
    {
        var config = new AzureServiceBusConfiguration();
        var ex = Record.Exception(config.Validate);
        Assert.Null(ex);
    }

    [Fact]
    public void Validate_EmptySenderKey_ThrowsConfigurationException()
    {
        var config = new AzureServiceBusConfiguration
        {
            Senders = new() { [string.Empty] = new() { HostName = "host", EntityPath = "path" } }
        };
        var ex = Assert.Throws<ConfigurationException>(config.Validate);
        Assert.Contains("SENDER_KEY_EMPTY", ex.Message);
    }

    [Fact]
    public void Validate_EmptyProcessorKey_ThrowsConfigurationException()
    {
        var config = new AzureServiceBusConfiguration
        {
            Processors = new() { [string.Empty] = new() { HostName = "host", EntityPath = "path" } }
        };
        var ex = Assert.Throws<ConfigurationException>(config.Validate);
        Assert.Contains("PROCESSOR_KEY_EMPTY", ex.Message);
    }

    [Fact]
    public void Validate_EmptySenderHost_ThrowsConfigurationException()
    {
        var config = new AzureServiceBusConfiguration
        {
            Senders = new() { ["orders"] = new() { HostName = string.Empty, EntityPath = "path" } }
        };
        var ex = Assert.Throws<ConfigurationException>(config.Validate);
        Assert.Contains("SENDER_EMPTY_HOST", ex.Message);
    }

    [Fact]
    public void Validate_EmptySenderEntityPath_ThrowsConfigurationException()
    {
        var config = new AzureServiceBusConfiguration
        {
            Senders = new() { ["orders"] = new() { HostName = "host", EntityPath = string.Empty } }
        };
        var ex = Assert.Throws<ConfigurationException>(config.Validate);
        Assert.Contains("SENDER_EMPTY_ENTITY_PATH", ex.Message);
    }

    [Fact]
    public void Validate_EmptyProcessorHost_ThrowsConfigurationException()
    {
        var config = new AzureServiceBusConfiguration
        {
            Processors = new() { ["events"] = new() { HostName = string.Empty, EntityPath = "path" } }
        };
        var ex = Assert.Throws<ConfigurationException>(config.Validate);
        Assert.Contains("PROCESSOR_EMPTY_HOST", ex.Message);
    }

    [Fact]
    public void Validate_EmptyProcessorEntityPath_ThrowsConfigurationException()
    {
        var config = new AzureServiceBusConfiguration
        {
            Processors = new() { ["events"] = new() { HostName = "host", EntityPath = string.Empty } }
        };
        var ex = Assert.Throws<ConfigurationException>(config.Validate);
        Assert.Contains("PROCESSOR_EMPTY_ENTITY_PATH", ex.Message);
    }

    [Fact]
    public void Validate_SenderWithSubscriptionName_ThrowsConfigurationException()
    {
        var config = new AzureServiceBusConfiguration
        {
            Senders = new() { ["orders"] = new() { HostName = "host", EntityPath = "path", SubscriptionName = "sub" } }
        };
        var ex = Assert.Throws<ConfigurationException>(config.Validate);
        Assert.Contains("SENDER_INVALID_SUBSCRIPTION", ex.Message);
    }

    [Fact]
    public void Validate_MultipleFailures_AllReportedInMessage()
    {
        var config = new AzureServiceBusConfiguration
        {
            Senders = new() { [string.Empty] = new() { HostName = string.Empty, EntityPath = string.Empty } }
        };
        var ex = Assert.Throws<ConfigurationException>(config.Validate);
        Assert.Contains("SENDER_KEY_EMPTY", ex.Message);
        Assert.Contains("SENDER_EMPTY_HOST", ex.Message);
        Assert.Contains("SENDER_EMPTY_ENTITY_PATH", ex.Message);
    }

    [Fact]
    public void GetHosts_ReturnsDistinctHostsFromSendersAndProcessors()
    {
        var config = new AzureServiceBusConfiguration
        {
            Senders = new()
            {
                ["a"] = new() { HostName = "bus1.servicebus.windows.net", EntityPath = "q1" },
                ["b"] = new() { HostName = "bus2.servicebus.windows.net", EntityPath = "q2" }
            },
            Processors = new()
            {
                ["c"] = new() { HostName = "bus1.servicebus.windows.net", EntityPath = "t1" }
            }
        };

        var hosts = config.GetHosts().ToList();

        Assert.Equal(2, hosts.Count);
        Assert.Contains("bus1.servicebus.windows.net", hosts);
        Assert.Contains("bus2.servicebus.windows.net", hosts);
    }

    [Fact]
    public void GetSenderEntity_KnownKey_ReturnsEntity()
    {
        var config = BuildValid();
        var entity = config.GetSenderEntity("orders");
        Assert.Equal("orders-queue", entity.EntityPath);
    }

    [Fact]
    public void GetSenderEntity_UnknownKey_ThrowsConfigurationException()
    {
        var config = BuildValid();
        Assert.Throws<ConfigurationException>(() => config.GetSenderEntity("unknown"));
    }

    [Fact]
    public void GetProcessorEntity_KnownKey_ReturnsEntity()
    {
        var config = BuildValid();
        var entity = config.GetProcessorEntity("events");
        Assert.Equal("events-topic", entity.EntityPath);
    }

    [Fact]
    public void GetProcessorEntity_UnknownKey_ThrowsConfigurationException()
    {
        var config = BuildValid();
        Assert.Throws<ConfigurationException>(() => config.GetProcessorEntity("unknown"));
    }

    // ── GlobalHostName fallback ──────────────────────────────────────────

    [Fact]
    public void Validate_EmptySenderHost_WithGlobalHostName_DoesNotThrow()
    {
        var config = new AzureServiceBusConfiguration
        {
            GlobalHostName = "global.servicebus.windows.net",
            Senders = new() { ["orders"] = new() { HostName = string.Empty, EntityPath = "path" } }
        };
        var ex = Record.Exception(config.Validate);
        Assert.Null(ex);
    }

    [Fact]
    public void Validate_EmptyProcessorHost_WithGlobalHostName_DoesNotThrow()
    {
        var config = new AzureServiceBusConfiguration
        {
            GlobalHostName = "global.servicebus.windows.net",
            Processors = new() { ["events"] = new() { HostName = string.Empty, EntityPath = "path" } }
        };
        var ex = Record.Exception(config.Validate);
        Assert.Null(ex);
    }

    // ── Resolve ──────────────────────────────────────────────────────────

    [Fact]
    public void Resolve_EmptyHostName_FallsBackToGlobalHostName()
    {
        var config = new AzureServiceBusConfiguration
        {
            GlobalHostName = "global.servicebus.windows.net",
            Senders = new() { ["s1"] = new() { HostName = string.Empty, EntityPath = "q1" } },
            Processors = new() { ["p1"] = new() { HostName = string.Empty, EntityPath = "t1", SubscriptionName = "sub" } }
        };

        config.Resolve(new StubServiceInstance("test-instance-123"));

        Assert.Equal("global.servicebus.windows.net", config.Senders["s1"].HostName);
        Assert.Equal("global.servicebus.windows.net", config.Processors["p1"].HostName);
    }

    [Fact]
    public void Resolve_ExplicitHostName_NotOverriddenByGlobal()
    {
        var config = new AzureServiceBusConfiguration
        {
            GlobalHostName = "global.servicebus.windows.net",
            Senders = new() { ["s1"] = new() { HostName = "explicit.servicebus.windows.net", EntityPath = "q1" } }
        };

        config.Resolve(new StubServiceInstance("test-instance-123"));

        Assert.Equal("explicit.servicebus.windows.net", config.Senders["s1"].HostName);
    }

    [Fact]
    public void Resolve_ReplacesInstanceIdPlaceholderInSubscriptionName()
    {
        var config = new AzureServiceBusConfiguration
        {
            GlobalHostName = "host",
            Processors = new()
            {
                ["p1"] = new() { HostName = "host", EntityPath = "topic", SubscriptionName = "sub-$instanceId" }
            }
        };

        config.Resolve(new StubServiceInstance("my-service-abc123"));

        Assert.Equal("sub-my-service-abc123", config.Processors["p1"].SubscriptionName);
    }

    [Fact]
    public void Resolve_NoPlaceholder_SubscriptionNameUnchanged()
    {
        var config = new AzureServiceBusConfiguration
        {
            Processors = new()
            {
                ["p1"] = new() { HostName = "host", EntityPath = "topic", SubscriptionName = "static-sub" }
            }
        };

        config.Resolve(new StubServiceInstance("my-service-abc123"));

        Assert.Equal("static-sub", config.Processors["p1"].SubscriptionName);
    }

    // ── EnsureSubscriptionExists default ─────────────────────────────────

    [Fact]
    public void EnsureSubscriptionExists_DefaultsToFalse()
    {
        var config = new AzureServiceBusConfiguration();
        Assert.False(config.EnsureSubscriptionExists);
    }

    // ── Fixtures ─────────────────────────────────────────────────────────

    private sealed class StubServiceInstance : IServiceInstance
    {
        public StubServiceInstance(string id) => Id = id;
        public string Id { get; }
        public string Name => "stub";
    }
}
