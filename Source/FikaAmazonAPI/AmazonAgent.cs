using System.Linq;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;

namespace FikaAmazonAPI
{
    // Shared by the FlipAcross SP-API client, LWA and direct document transfers.
    internal static class AmazonAgent
    {
        private const string Identity = "Agent/FlipAcross";
        internal static readonly string UserAgent =
            $"FlipAcross/{typeof(AmazonAgent).Assembly.GetName().Version} (Language=C#) {Identity}";

        internal static void Identify(HttpRequestMessage request, HttpClient client)
        {
            var headers = request.Headers.UserAgent;
            // Per-request headers replace HttpClient defaults. Keep the caller's product data
            // without mutating a shared client or appending another identity on each send.
            if (headers.Count == 0)
                foreach (var header in client.DefaultRequestHeaders.UserAgent)
                    headers.Add(header);
            foreach (var product in headers.Where(h => h.ToString() == Identity).ToArray())
                headers.Remove(product);
            if (headers.Count == 0)
                headers.ParseAdd(UserAgent);
            else
                headers.Add(new ProductInfoHeaderValue("Agent", "FlipAcross"));
        }

        internal static HttpClient CreateClient()
        {
            var client = new HttpClient();
            client.DefaultRequestHeaders.UserAgent.ParseAdd(UserAgent);
            return client;
        }

        internal static WebClient CreateDocumentClient()
        {
            var client = new WebClient();
            client.Headers[HttpRequestHeader.UserAgent] = UserAgent;
            return client;
        }
    }
}
