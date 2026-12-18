using Microsoft.AspNetCore.Components;
using Microsoft.JSInterop;
using static SwashbucklerDiary.Rcl.Components.MarkdownEditor;

namespace SwashbucklerDiary.Rcl.Components
{
    public class MarkdownJSModule : CustomJSModule
    {
        public MarkdownJSModule(IJSRuntime js) : base(js, "Components/MarkdownEditor/MarkdownEditor.razor.js")
        {
        }

        public async Task After(DotNetObjectReference<object> dotNetObjectReference, ElementReference element, MarkdownEditorOptions options)
        {
            await base.InvokeVoidAsync("after", [dotNetObjectReference, element, options]);
        }

        public async Task Focus(ElementReference element)
        {
            await base.InvokeVoidAsync("focus", element);
        }

        public async Task FocusToEnd(ElementReference element)
        {
            await base.InvokeVoidAsync("focusToEnd", element);
        }

        public async Task Upload(ElementReference element, ElementReference? inputFileElement)
        {
            await base.InvokeVoidAsync("upload", element, inputFileElement);
        }

        public async Task RenderOutline(DotNetObjectReference<object> dotNetObjectReference, ElementReference element, ElementReference? outlineElement)
        {
            await base.InvokeVoidAsync("renderOutline", [dotNetObjectReference, element, outlineElement]);
        }

        public async Task RenderMobileOutline(DotNetObjectReference<object> dotNetObjectReference, ElementReference element, ElementReference? outlineElement)
        {
            await base.InvokeVoidAsync("renderMobileOutline", [dotNetObjectReference, element, outlineElement]);
        }

        public ValueTask<TooltipInfo[]?> GetTooltipInfos(ElementReference element)
        {
            return base.InvokeAsync<TooltipInfo[]?>("getTooltipInfos", element);
        }
    }
}
