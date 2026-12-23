using System;
using System.Net.Http;
using System.Threading.Tasks;
using System.Threading;

namespace Soenneker.OpenFigi.HttpClients.Abstract;

/// <summary>
/// A .NET thread-safe singleton HttpClient for OpenFigi.
/// </summary>
public interface IOpenFigiOpenApiHttpClient : IDisposable, IAsyncDisposable
{
    /// <summary>Returns the shared HTTP client for OpenFigi requests with optional OpenFigi:ApiKey authentication.</summary>
    ValueTask<HttpClient> Get(CancellationToken cancellationToken = default);
}


