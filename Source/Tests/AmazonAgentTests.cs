using FikaAmazonAPI.RestSharp;

namespace Tests
{
    public class AmazonAgentTests
    {
        [Test]
        public async Task SendsOneAgentIdentityOnApiAndTokenRequestsWithoutChangingSharedHeaders()
        {
            var capture = new Capture();
            using var http = new HttpClient(capture);
            var rest = new RestClient(http, new RestClientOptions("https://example.invalid"));
            await rest.ExecuteAsync(new RestRequest("/catalog", Method.Get));
            http.DefaultRequestHeaders.UserAgent.ParseAdd("Partner/2.0 (Language=C#)");
            await rest.ExecuteAsync(new RestRequest("/auth/o2/token", Method.Post));
            var custom = new RestRequest("/reports", Method.Get);
            custom.AddOrUpdateHeader("User-Agent", "Partner/3.0 (Language=C#) Agent/FlipAcross Agent/FlipAcross");
            await rest.ExecuteAsync(custom);

            Assert.That(capture.Headers[0], Does.StartWith("FlipAcross/").And.EndWith(" (Language=C#) Agent/FlipAcross"));
            Assert.That(capture.Headers[1], Is.EqualTo("Partner/2.0 (Language=C#) Agent/FlipAcross"));
            Assert.That(capture.Headers[2], Is.EqualTo("Partner/3.0 (Language=C#) Agent/FlipAcross"));
            Assert.That(http.DefaultRequestHeaders.UserAgent.ToString(), Is.EqualTo("Partner/2.0 (Language=C#)"));
        }

        private sealed class Capture : HttpMessageHandler
        {
            public List<string> Headers { get; } = new();
            protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
            {
                Headers.Add(request.Headers.UserAgent.ToString());
                return Task.FromResult(new HttpResponseMessage { Content = new StringContent("{}") });
            }
        }
    }
}
