using EmbedIO;
using System.Net;
using System.Net.Http.Headers;
using System.Text;

namespace SwashbucklerDiary.Rcl.Hybird.Services
{
    internal class CorsProxyHandler : IDisposable
    {
        private readonly HttpClient _httpClient = new(new SocketsHttpHandler
        {
            AllowAutoRedirect = true,
            UseCookies = false,
            UseProxy = false,
            AutomaticDecompression = DecompressionMethods.None
        });

        public async Task HandleRequestAsync(IHttpContext context)
        {
            var response = context.Response;
            response.Headers["Access-Control-Allow-Origin"] = "*";
            response.Headers["Access-Control-Expose-Headers"] = "*";

            var request = context.Request;
            if (request.HttpMethod == "OPTIONS" && request.Headers["Access-Control-Request-Method"] is not null)
            {
                response.StatusCode = 204;
                response.Headers["Access-Control-Allow-Methods"] = "GET, HEAD, POST, PUT, PATCH, DELETE, OPTIONS";
                if (request.Headers["Access-Control-Request-Headers"] is { Length: > 0 } requestedHeaders)
                    response.Headers["Access-Control-Allow-Headers"] = requestedHeaders;
                response.Headers["Access-Control-Max-Age"] = "600";
                return;
            }

            var values = request.QueryString.GetValues("url");
            if (values is not { Length: 1 } ||
                !Uri.TryCreate(values[0], UriKind.Absolute, out var target) ||
                (target.Scheme != Uri.UriSchemeHttp && target.Scheme != Uri.UriSchemeHttps) ||
                !string.IsNullOrEmpty(target.UserInfo))
            {
                await WriteErrorAsync(context, 400, "Supply one URL-encoded absolute http or https URL in the url parameter.");
                return;
            }

            using var upstreamRequest = new HttpRequestMessage(new HttpMethod(request.HttpMethod), target);
            if (request.HasEntityBody)
            {
                upstreamRequest.Content = new StreamContent(request.InputStream);
                if (request.ContentLength64 >= 0)
                    upstreamRequest.Content.Headers.ContentLength = request.ContentLength64;
            }
            else if (request.Headers["Content-Type"] is not null)
                upstreamRequest.Content = new ByteArrayContent(Array.Empty<byte>());

            var excludedRequestHeaders = GetExcludedHeaders(request.Headers["Connection"]);
            foreach (var name in request.Headers.AllKeys)
            {
                if (name is null || excludedRequestHeaders.Contains(name) ||
                    name.Equals("Host", StringComparison.OrdinalIgnoreCase) ||
                    name.Equals("Origin", StringComparison.OrdinalIgnoreCase) ||
                    name.Equals("Referer", StringComparison.OrdinalIgnoreCase) ||
                    name.Equals("Cookie", StringComparison.OrdinalIgnoreCase) ||
                    name.StartsWith("Sec-", StringComparison.OrdinalIgnoreCase))
                    continue;

                var headerValues = request.Headers.GetValues(name);
                if (headerValues is not null && !upstreamRequest.Headers.TryAddWithoutValidation(name, headerValues))
                    upstreamRequest.Content?.Headers.TryAddWithoutValidation(name, headerValues);
            }

            upstreamRequest.Headers.Remove("User-Agent");
            upstreamRequest.Headers.Add("User-Agent", "Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/140.0.0.0 Safari/537.36");

            HttpResponseMessage upstream;
            try
            {
                upstream = await _httpClient.SendAsync(upstreamRequest, HttpCompletionOption.ResponseHeadersRead, context.CancellationToken);
            }
            catch (HttpRequestException ex)
            {
                Console.Error.WriteLine($"Proxy request failed: {ex.Message}");
                await WriteErrorAsync(context, 502, "The upstream request failed.");
                return;
            }
            catch (OperationCanceledException) when (!context.CancellationToken.IsCancellationRequested)
            {
                Console.Error.WriteLine("Proxy request timed out.");
                await WriteErrorAsync(context, 504, "The upstream request timed out.");
                return;
            }

            using (upstream)
            {
                response.StatusCode = (int)upstream.StatusCode;
                response.ContentEncoding = null;
                var excludedResponseHeaders = GetExcludedHeaders(upstream.Headers.Connection.ToString());
                CopyResponseHeaders(upstream.Headers, response, excludedResponseHeaders);
                CopyResponseHeaders(upstream.Content.Headers, response, excludedResponseHeaders);
                if (upstream.Content.Headers.ContentLength is long length)
                    response.ContentLength64 = length;
                if (request.HttpMethod != "HEAD" && response.StatusCode != 204 && response.StatusCode != 304)
                {
                    try
                    {
                        await upstream.Content.CopyToAsync(response.OutputStream, context.CancellationToken);
                    }
                    catch (Exception ex) when (ex is HttpRequestException or IOException)
                    {
                        Console.Error.WriteLine($"Proxy response stream failed: {ex.Message}");
                        throw;
                    }
                }
            }
        }

        private static HashSet<string> GetExcludedHeaders(string? connection)
        {
            var headers = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
        {
            "Connection", "Keep-Alive", "Proxy-Authenticate", "Proxy-Authorization", "TE", "Trailer",
            "Transfer-Encoding", "Upgrade", "Content-Length", "Host", "Origin"
        };
            if (connection is not null)
                foreach (var name in connection.Split(',', StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries))
                    headers.Add(name);
            return headers;
        }

        private static void CopyResponseHeaders(HttpHeaders headers, IHttpResponse response, HashSet<string> excluded)
        {
            foreach (var header in headers)
            {
                if (excluded.Contains(header.Key) ||
                    header.Key.StartsWith("Access-Control-", StringComparison.OrdinalIgnoreCase) ||
                    header.Key.Equals("Set-Cookie", StringComparison.OrdinalIgnoreCase))
                    continue;
                if (header.Key.Equals("Content-Type", StringComparison.OrdinalIgnoreCase))
                    response.ContentType = string.Join(", ", header.Value);
                else
                    response.Headers[header.Key] = string.Join(", ", header.Value);
            }
        }

        private static async Task WriteErrorAsync(IHttpContext context, int statusCode, string message)
        {
            context.Response.StatusCode = statusCode;
            context.Response.ContentType = "text/plain; charset=utf-8";
            var bytes = Encoding.UTF8.GetBytes(message);
            context.Response.ContentLength64 = bytes.Length;
            await context.Response.OutputStream.WriteAsync(bytes, context.CancellationToken);
        }

        public void Dispose()
        {
            ((IDisposable)_httpClient).Dispose();
        }
    }
}
