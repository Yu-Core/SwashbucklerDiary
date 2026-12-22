using SwashbucklerDiary.Rcl.Essentials;

namespace SwashbucklerDiary.Rcl.Services
{
    public class Screenshot : IScreenshot
    {
        private const string _screenshotFileName = "screenshot.png";
        private const int _maxAllowedSize = 50_000_000;
        private readonly ScreenshotJSModule _module;
        private readonly IAppFileSystem _appFileSystem;
        private readonly IProxyService _proxyService;

        public Screenshot(ScreenshotJSModule module,
            IAppFileSystem appFileSystem,
            IProxyService proxyService)
        {
            _module = module;
            _appFileSystem = appFileSystem;
            _proxyService = proxyService;
        }

        public async Task<string?> CaptureAsync(string selector)
        {
            var dataReference = await _module.GetScreenshotStream(selector, _proxyService.ProxyUrl);
            if (dataReference is null) return null;
            using var dataReferenceStream = await dataReference.OpenReadStreamAsync(maxAllowedSize: _maxAllowedSize);
            return await _appFileSystem.CreateTempFileAsync(_screenshotFileName, dataReferenceStream);
        }
    }
}
