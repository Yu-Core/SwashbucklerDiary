using Masa.Blazor;
using SwashbucklerDiary.Rcl.Components;
using SwashbucklerDiary.Rcl.Models;

namespace SwashbucklerDiary.Rcl.Pages
{
    public abstract partial class ExportPageBase : ImportantComponentBase
    {
        protected readonly List<TabListItem> tabListItems =
        [
            new("mdi:mdi-file-arrow-up-down-outline","Local export","local"),
            new("lan","LAN","lan"),
        ];

        protected StringNumber tab = 0;

        protected abstract Type LANTransferPageType { get; }
    }
}
