using System.Net;

namespace Weather.Tests.Helpers;

public sealed class StubHttpMessageHandler(HttpStatusCode statusCode, string content, Exception? exception = null)
    : HttpMessageHandler
{
    public Uri? RequestUri { get; private set; }

    protected override Task<HttpResponseMessage> SendAsync(
        HttpRequestMessage request,
        CancellationToken cancellationToken)
    {
        RequestUri = request.RequestUri;
        cancellationToken.ThrowIfCancellationRequested();

        if (exception is not null)
        {
            throw exception;
        }

        return Task.FromResult(new HttpResponseMessage(statusCode) { Content = new StringContent(content) });
    }
}
