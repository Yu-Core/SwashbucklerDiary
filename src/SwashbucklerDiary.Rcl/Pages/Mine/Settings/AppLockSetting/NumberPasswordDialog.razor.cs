using Microsoft.AspNetCore.Components;
using SwashbucklerDiary.Rcl.Components;

namespace SwashbucklerDiary.Rcl.Pages
{
    public partial class NumberPasswordDialog : DialogComponentBase
    {
        private string? numberLockValue;
        private string? firstValue;
        private bool disableKeyboard = true;

        [Parameter]
        public string? Value { get; set; }

        [Parameter]
        public EventCallback<string> OnFinish { get; set; }

        [Parameter]
        public Func<string, bool>? OnValidate { get; set; }

        private void HandleOnBeforeShowContent()
        {
            numberLockValue = null;
            firstValue = null;
            disableKeyboard = false;
        }

        private async Task HandleOnFinish(LockFinishArguments args)
        {
            // 验证密码
            if (!string.IsNullOrEmpty(Value))
            {
                if (OnValidate is not null && !OnValidate.Invoke(args.Value))
                {
                    args.IsFail = true;
                    return;
                }

                if (OnFinish.HasDelegate)
                {
                    await OnFinish.InvokeAsync(args.Value);
                }

                return;
            }

            // 设置密码
            if (string.IsNullOrEmpty(firstValue))
            {
                firstValue = args.Value;
                numberLockValue = null;
                return;
            }

            if (firstValue != args.Value)
            {
                args.IsFail = true;
                return;
            }

            if (OnFinish.HasDelegate)
            {
                await OnFinish.InvokeAsync(args.Value);
            }
        }

        private void HandleOnClose()
        {
            disableKeyboard = true;
        }
    }
}