using DocumentFormat.OpenXml.Spreadsheet;
using Microsoft.AspNetCore.Components;
using Toolbelt.Blazor.HotKeys2;

namespace SwashbucklerDiary.Rcl.Components
{
    public partial class NumberLock : IAsyncDisposable
    {
        private bool shake;
        private bool previousDisableKeyboard;
        private HotKeysContext? hotKeysContext;

        [Inject]
        private HotKeys HotKeys { get; set; } = default!;

        [Parameter]
        public string? Value { get; set; }

        [Parameter]
        public string? Class { get; set; }

        [Parameter]
        public string? Style { get; set; }

        [Parameter]
        public int Length { get; set; } = 4;

        [Parameter]
        public string? Title { get; set; }

        [Parameter]
        public bool DisableKeyboard { get; set; }

        [Parameter(CaptureUnmatchedValues = true)]
        public virtual IDictionary<string, object> Attributes { get; set; } = new Dictionary<string, object>();

        [Parameter]
        public EventCallback<string> ValueChanged { get; set; }

        [Parameter]
        public EventCallback<LockFinishArguments> OnFinish { get; set; }

        public async ValueTask DisposeAsync()
        {
            if (hotKeysContext is not null)
            {
                await hotKeysContext.DisposeAsync();
            }
        }

        protected override void OnParametersSet()
        {
            base.OnParametersSet();

            if (DisableKeyboard != previousDisableKeyboard)
            {
                previousDisableKeyboard = DisableKeyboard;
                if (hotKeysContext is not null)
                {
                    foreach (var item in hotKeysContext.HotKeyEntries)
                    {
                        item.State.Disabled = DisableKeyboard;
                    }
                }
            }
        }

        protected override async Task OnAfterRenderAsync(bool firstRender)
        {
            await base.OnAfterRenderAsync(firstRender);

            if (!firstRender)
            {
                return;
            }

            Code[] numberCodes = [Code.Num0, Code.Num1, Code.Num2, Code.Num3, Code.Num4, Code.Num5, Code.Num6, Code.Num7, Code.Num8, Code.Num9];
            Code[] numpadCodes = [Code.Numpad0, Code.Numpad1, Code.Numpad2, Code.Numpad3, Code.Numpad4, Code.Numpad5, Code.Numpad6, Code.Numpad7, Code.Numpad8, Code.Numpad9];

            hotKeysContext = HotKeys.CreateContext();
            for (int number = 0; number <= 9; number++)
            {
                var digit = number;
                hotKeysContext.Add(numberCodes[digit], () => PressNumber(digit));
                hotKeysContext.Add(numpadCodes[digit], () => PressNumber(digit));
            }
            hotKeysContext.Add(Code.Backspace, Backspace);

            foreach (var item in hotKeysContext.HotKeyEntries)
            {
                item.State.Disabled = DisableKeyboard;
            }
        }

        private async Task PressNumber(int num)
        {
            if (Value is null || Value.Length < Length)
            {
                Value += num;
                if (ValueChanged.HasDelegate)
                {
                    await ValueChanged.InvokeAsync(Value);
                }

                await InvokeAsync(StateHasChanged);

                if (Value.Length == Length)
                {
                    await Task.Delay(200);
                    await CheckAsync();
                }
            }
        }

        private async Task CheckAsync()
        {
            if (string.IsNullOrEmpty(Value))
            {
                return;
            }

            LockFinishArguments args = new()
            {
                Value = Value
            };
            await OnFinish.InvokeAsync(args);
            if (args.IsFail)
            {
                shake = true;
                await InvokeAsync(StateHasChanged);
                await Task.Delay(400);

                shake = false;
                await InvokeAsync(StateHasChanged);

                await Task.Delay(100);
                Value = "";
                await InvokeAsync(StateHasChanged);
                if (ValueChanged.HasDelegate)
                {
                    await ValueChanged.InvokeAsync(Value);
                }
            }
        }

        private async Task Backspace()
        {
            if (Value is not null && Value.Length > 0 && Value.Length < Length)
            {
                Value = Value[..^1];
                if (ValueChanged.HasDelegate)
                {
                    await ValueChanged.InvokeAsync(Value);
                }

                await InvokeAsync(StateHasChanged);
            }
        }
    }
}