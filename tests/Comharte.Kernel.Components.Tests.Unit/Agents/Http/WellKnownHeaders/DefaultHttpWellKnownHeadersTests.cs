using Comharte.Kernel.Components.Http.WellKnownHeaders;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Primitives;

namespace Comharte.Kernel.Components.Tests.Unit.Agents.Http.WellKnownHeaders;

public class DefaultHttpWellKnownHeadersTests
{
    private static readonly DefaultHttpWellKnownHeaders _sut = new();

    // ── IsProtected ───────────────────────────────────────────────────────

    [Theory]
    [InlineData("authorization")]
    [InlineData("cookie")]
    [InlineData("set-cookie")]
    [InlineData("proxy-authorization")]
    [InlineData("www-authenticate")]
    [InlineData("proxy-authenticate")]
    public void IsProtected_KnownProtectedHeader_ReturnsTrue(string header)
    {
        Assert.True(_sut.IsProtected(header));
    }

    [Theory]
    [InlineData("Authorization")]
    [InlineData("COOKIE")]
    [InlineData("Set-Cookie")]
    [InlineData("Proxy-Authorization")]
    public void IsProtected_CaseInsensitive_ReturnsTrue(string header)
    {
        Assert.True(_sut.IsProtected(header));
    }

    [Theory]
    [InlineData("x-correlation-id")]
    [InlineData("x-request-id")]
    [InlineData("content-type")]
    [InlineData("accept")]
    public void IsProtected_NonProtectedHeader_ReturnsFalse(string header)
    {
        Assert.False(_sut.IsProtected(header));
    }

    // ── TryFindCorrelationId ──────────────────────────────────────────────

    [Theory]
    [InlineData("x-correlation-id")]
    [InlineData("x-correlationid")]
    [InlineData("correlation-id")]
    [InlineData("x-trace-id")]
    [InlineData("trace-id")]
    public void TryFindCorrelationId_KnownHeader_ReturnsTrue(string headerName)
    {
        var headers = new FakeHeaders { [headerName] = "corr-123" };

        var found = _sut.TryFindCorrelationId(headers, out var value);

        Assert.True(found);
        Assert.Equal("corr-123", value);
    }

    [Fact]
    public void TryFindCorrelationId_NoMatchingHeader_ReturnsFalse()
    {
        var headers = new FakeHeaders { ["x-custom"] = "value" };

        Assert.False(_sut.TryFindCorrelationId(headers, out _));
    }

    // ── TryFindRequestId ──────────────────────────────────────────────────

    [Theory]
    [InlineData("x-request-id")]
    [InlineData("x-requestid")]
    [InlineData("request-id")]
    [InlineData("requestid")]
    public void TryFindRequestId_KnownHeader_ReturnsTrue(string headerName)
    {
        var headers = new FakeHeaders { [headerName] = "req-456" };

        var found = _sut.TryFindRequestId(headers, out var value);

        Assert.True(found);
        Assert.Equal("req-456", value);
    }

    [Fact]
    public void TryFindRequestId_NoMatchingHeader_ReturnsFalse()
    {
        var headers = new FakeHeaders();

        Assert.False(_sut.TryFindRequestId(headers, out _));
    }

    // ── TryFindCausationId ────────────────────────────────────────────────

    [Theory]
    [InlineData("x-causation-id")]
    [InlineData("x-causationid")]
    [InlineData("causation-id")]
    [InlineData("causationid")]
    public void TryFindCausationId_KnownHeader_ReturnsTrue(string headerName)
    {
        var headers = new FakeHeaders { [headerName] = "caus-789" };

        var found = _sut.TryFindCausationId(headers, out var value);

        Assert.True(found);
        Assert.Equal("caus-789", value);
    }

    [Fact]
    public void TryFindCausationId_NoMatchingHeader_ReturnsFalse()
    {
        var headers = new FakeHeaders();

        Assert.False(_sut.TryFindCausationId(headers, out _));
    }

    [Fact]
    public void TryFind_EmptyValue_ReturnsFalse()
    {
        var headers = new FakeHeaders { ["x-correlation-id"] = "" };

        Assert.False(_sut.TryFindCorrelationId(headers, out _));
    }

    // ── Fixture ───────────────────────────────────────────────────────────

    private sealed class FakeHeaders : Dictionary<string, StringValues>, IHeaderDictionary
    {
        public long? ContentLength { get; set; }
    }
}
