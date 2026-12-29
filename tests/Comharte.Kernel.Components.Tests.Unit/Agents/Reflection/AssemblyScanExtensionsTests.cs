namespace Comharte.Kernel.Components.Tests.Unit.Agents.Reflection;

public class AssemblyScanExtensionsTests
{
    private static readonly Assembly ThisAssembly = typeof(AssemblyScanExtensionsTests).Assembly;

    // Test fixtures
    private interface IAnimal { }
    private interface IRunnable<T> { }
    private abstract class AbstractAnimal : IAnimal { }
    private class Dog : IAnimal { }
    private sealed class Cat : IAnimal { }
    private sealed class FastDog : Dog, IRunnable<Dog> { }

    // ── GetNonAbstractClassTypes (Assembly) ───────────────────────────────

    [Fact]
    public void GetNonAbstractClassTypes_Assembly_ExcludesAbstractClasses()
    {
        var types = ThisAssembly.GetNonAbstractClassTypes();
        Assert.DoesNotContain(typeof(AbstractAnimal), types);
    }

    [Fact]
    public void GetNonAbstractClassTypes_Assembly_ExcludesInterfaces()
    {
        var types = ThisAssembly.GetNonAbstractClassTypes();
        Assert.DoesNotContain(typeof(IAnimal), types);
    }

    [Fact]
    public void GetNonAbstractClassTypes_Assembly_IncludesConcreteClasses()
    {
        var types = ThisAssembly.GetNonAbstractClassTypes();
        Assert.Contains(typeof(Dog), types);
        Assert.Contains(typeof(Cat), types);
    }

    // ── GetNonAbstractClassTypes (IEnumerable<Assembly>) ──────────────────

    [Fact]
    public void GetNonAbstractClassTypes_Assemblies_AggregatesAcrossAll()
    {
        var types = new[] { ThisAssembly }.GetNonAbstractClassTypes();
        Assert.Contains(typeof(Dog), types);
    }

    // ── ImplementsInterface ────────────────────────────────────────────────

    [Fact]
    public void ImplementsInterface_TypeImplementsInterface_ReturnsTrue()
    {
        Assert.True(typeof(Dog).ImplementsInterface(typeof(IAnimal)));
    }

    [Fact]
    public void ImplementsInterface_TypeDoesNotImplementInterface_ReturnsFalse()
    {
        Assert.False(typeof(Dog).ImplementsInterface(typeof(IDisposable)));
    }

    [Fact]
    public void ImplementsInterface_NonInterface_ThrowsInternalServiceException()
    {
        Assert.Throws<InternalServiceException>(() => typeof(Dog).ImplementsInterface(typeof(Dog)));
    }

    [Fact]
    public void ImplementsInterface_Generic_TypeImplementsInterface_ReturnsTrue()
    {
        Assert.True(typeof(Dog).ImplementsInterface<IAnimal>());
    }

    [Fact]
    public void ImplementsInterface_Generic_TypeDoesNotImplement_ReturnsFalse()
    {
        Assert.False(typeof(Dog).ImplementsInterface<IDisposable>());
    }

    // ── ImplementsGenericInterface ─────────────────────────────────────────

    [Fact]
    public void ImplementsGenericInterface_TypeImplementsGenericInterface_ReturnsTrue()
    {
        Assert.True(typeof(FastDog).ImplementsGenericInterface(typeof(IRunnable<>)));
    }

    [Fact]
    public void ImplementsGenericInterface_TypeDoesNotImplement_ReturnsFalse()
    {
        Assert.False(typeof(Dog).ImplementsGenericInterface(typeof(IRunnable<>)));
    }

    [Fact]
    public void ImplementsGenericInterface_NonInterface_ThrowsInternalServiceException()
    {
        Assert.Throws<InternalServiceException>(() => typeof(Dog).ImplementsGenericInterface(typeof(Dog)));
    }

    [Fact]
    public void ImplementsGenericInterface_Generic_ClosedGenericTypeArg_ReturnsFalse()
    {
        // The generic overload receives typeof(IRunnable<Dog>) which is a closed generic
        // (IsGenericTypeDefinition = false), so the check always fails.
        // Use the non-generic overload with typeof(IRunnable<>) for open-generic matching.
        Assert.False(typeof(FastDog).ImplementsGenericInterface<IRunnable<Dog>>());
    }

    // ── GetTypesWithInterfaceImplementation ────────────────────────────────

    [Fact]
    public void GetTypesWithInterfaceImplementation_ReturnsOnlyImplementors()
    {
        var types = new[] { ThisAssembly }.GetTypesWithInterfaceImplementation(typeof(IAnimal)).ToList();
        Assert.Contains(typeof(Dog), types);
        Assert.Contains(typeof(Cat), types);
        Assert.DoesNotContain(typeof(IAnimal), types);
    }

    [Fact]
    public void GetTypesWithInterfaceImplementation_Generic_ReturnsOnlyImplementors()
    {
        var types = new[] { ThisAssembly }.GetTypesWithInterfaceImplementation<IAnimal>().ToList();
        Assert.Contains(typeof(Dog), types);
        Assert.Contains(typeof(Cat), types);
    }
}
