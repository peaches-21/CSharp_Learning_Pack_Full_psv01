// HttpClient Usage — Very Deep
// Explains HttpClient as an expensive object, DI, using IHttpClientFactory, cancellation tokens, and handling JSON.
using System;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;

namespace CSharpVeryDeep.RealExamples
{
    public class HttpClientDeep
    {
        private static readonly HttpClient _http = new HttpClient(); // reuse recommended

        public async Task RunDemoAsync()
        {
            Console.WriteLine("-- HttpClient Demo --");

            try
            {
                using var cts = new CancellationTokenSource(TimeSpan.FromSeconds(5));
                var resp = await _http.GetAsync("https://httpbin.org/get", cts.Token);
                resp.EnsureSuccessStatusCode();
                var text = await resp.Content.ReadAsStringAsync();
                Console.WriteLine("Response length: " + text.Length);
            }
            catch (TaskCanceledException)
            {
                Console.WriteLine("Request timed out or was cancelled");
            }
            catch (HttpRequestException ex)
            {
                Console.WriteLine("HTTP error: " + ex.Message);
            }
        }
    }
}
