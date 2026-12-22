using EmbedIO;
using EmbedIO.Actions;
using SwashbucklerDiary.Rcl.Hybird.Extensions;
using SwashbucklerDiary.Rcl.Services;
using System.Net;

namespace SwashbucklerDiary.Rcl.Hybird.Services
{
    public class ProxyService : IProxyService, IDisposable
    {
        private WebServer? server;
        private CorsProxyHandler? _corsProxyHandler;

        public ProxyService()
        {
            var port = IPAddress.Loopback.GetAvailablePort();
            var baseUrl = new Uri($"http://localhost:{port}/");
            var proxyUrl = new Uri(baseUrl, "api/proxy/?url=");
            ProxyUrl = proxyUrl.ToString();
            StartWebServer(baseUrl, proxyUrl);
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
                _corsProxyHandler?.Dispose();
                _corsProxyHandler = null;
                server?.Dispose();
                server = null;
            }
        }

        private void StartWebServer(Uri baseUrl, Uri proxyUrl)
        {
            if (server is not null)
            {
                return;
            }

            _corsProxyHandler = new CorsProxyHandler();
            server = new WebServer(o => o
                .WithUrlPrefix(baseUrl.ToString())
                .WithMode(HttpListenerMode.EmbedIO))
                .WithModule(new ActionModule(proxyUrl.AbsolutePath, HttpVerbs.Any, _corsProxyHandler.HandleRequestAsync));

            server.RunAsync();
        }
    }
}
