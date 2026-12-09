namespace Infrastructure.UnitTests.Fakes;

internal sealed class FakeHttpClientFactory(HttpMessageHandler handler) : IHttpClientFactory
{
    public const string BaseUrl = "https://ai.example.com/";

    public string? RequestedName { get; private set; }

    public HttpClient CreateClient(string name)
    {
        RequestedName = name;
        return new HttpClient(handler, disposeHandler: false) { BaseAddress = new Uri(BaseUrl) };
    }
}
