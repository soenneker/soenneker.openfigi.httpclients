using System;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;

namespace Soenneker.OpenFigi.HttpClients;

internal sealed class OpenFigiAuthenticationHandler(Uri origin, string? apiKey) : DelegatingHandler
{
    protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
    {
        Uri uri = request.RequestUri ?? throw new InvalidOperationException("Missing API URI.");
        if (uri.Scheme != Uri.UriSchemeHttps || uri.UserInfo.Length != 0 ||
            Uri.Compare(uri, origin, UriComponents.SchemeAndServer, UriFormat.SafeUnescaped, StringComparison.OrdinalIgnoreCase) != 0)
            throw new InvalidOperationException("Refusing to send credentials outside the configured HTTPS origin.");

        if (string.IsNullOrWhiteSpace(apiKey))
            return await base.SendAsync(request, cancellationToken);
        request.Headers.Remove("X-OPENFIGI-APIKEY");
        request.Headers.Add("X-OPENFIGI-APIKEY", apiKey);
        try
        {
            return await base.SendAsync(request, cancellationToken);
        }
        finally
        {
            request.Headers.Remove("X-OPENFIGI-APIKEY");
        }
    }
}


