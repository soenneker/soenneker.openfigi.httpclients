using System;
using System.Net.Http;
using Soenneker.OpenFigi.HttpClients.Abstract;
using Soenneker.Tests.HostedUnit;

namespace Soenneker.OpenFigi.HttpClients.Tests;

[ClassDataSource<Host>(Shared = SharedType.PerTestSession)]
public sealed class OpenFigiOpenApiHttpClientTests : HostedUnitTest
{
    private readonly IOpenFigiOpenApiHttpClient _httpclient;

    public OpenFigiOpenApiHttpClientTests(Host host) : base(host)
    {
        _httpclient = Resolve<IOpenFigiOpenApiHttpClient>(true);
    }

    [Test]
    public async System.Threading.Tasks.Task UsesProviderOrigin()
    {
        var client = await _httpclient.Get();
        await Assert.That(client.BaseAddress!.AbsoluteUri.TrimEnd('/')).IsEqualTo("https://api.openfigi.com/v3");
    }

    [Test]
    public async System.Threading.Tasks.Task RestrictsKeyToConfiguredOrigin()
    {
        var origin = new Uri("https://api.openfigi.com/v3/");
        var capture = new CaptureHandler();
        using var client = new HttpClient(new OpenFigiAuthenticationHandler(origin, "test-key") { InnerHandler = capture }) { BaseAddress = origin };
        using HttpResponseMessage response = await client.GetAsync("test?limit=5");
        await Assert.That(capture.Authorization).IsEqualTo("test-key");
        await Assert.That(() => client.GetAsync("https://example.org/test")).Throws<InvalidOperationException>();
    }
}
