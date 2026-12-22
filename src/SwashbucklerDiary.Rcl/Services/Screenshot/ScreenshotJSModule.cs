using Microsoft.JSInterop;
using SwashbucklerDiary.Rcl.Components;

namespace SwashbucklerDiary.Rcl.Services
{
    public class ScreenshotJSModule : CustomJSModule
    {
        public ScreenshotJSModule(IJSRuntime js) : base(js, "js/screenshot.js")
        {
        }

        public ValueTask<IJSStreamReference?> GetScreenshotStream(string selector, string proxyUrl)
        {
            return InvokeAsync<IJSStreamReference>("getScreenshotStream", selector, proxyUrl);
        }
    }
}
