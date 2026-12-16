using EmbedIO;
using EmbedIO.WebApi;
using SwashbucklerDiary.Rcl.Hybird.Extensions;
using SwashbucklerDiary.Rcl.Services;
using System.Net;

namespace SwashbucklerDiary.Rcl.Hybird.Services
{
    public class ProxyService : IProxyService, IDisposable
    {
        private WebServer? server;

        public ProxyService()
        {
            var baseUrl = $"http://localhost:{IPAddress.Loopback.GetAvailablePort()}/";
            ProxyUrl = $"{baseUrl}api/proxy/?url=";
            StartWebServer(baseUrl);
        }

        public string ProxyUrl { get; }

        public void Dispose()
        {
            Dispose(disposing: true);
            GC.SuppressFinalize(this);
        }

        protected virtual void Dispose(bool disposing)
        {
            if (disposing)
            {
                server?.Dispose();
                server = null;
            }
        }

        private void StartWebServer(string url)
        {
            if (server is not null)
            {
                return;
            }

            server = new WebServer(o => o
                    .WithUrlPrefix(url))
                    .WithCors()
                    .WithWebApi("/", m => m.WithController<ProxyController>());

            server.RunAsync();
        }
    }
}
