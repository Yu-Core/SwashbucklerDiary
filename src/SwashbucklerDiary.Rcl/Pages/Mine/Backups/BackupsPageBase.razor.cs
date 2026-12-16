using Masa.Blazor;
using SwashbucklerDiary.Rcl.Components;
using SwashbucklerDiary.Rcl.Models;

namespace SwashbucklerDiary.Rcl.Pages
{
    public abstract partial class BackupsPageBase : ImportantComponentBase
    {
        protected readonly List<TabListItem> tabListItems =
        [
            new("mdi:mdi-folder-arrow-up-down-outline","Local backup","local"),
            new("mdi:mdi-cloud-sync-outline","WebDAV","webDAV"),
        ];

        protected StringNumber tab = 0;

        protected abstract Type WebDAVBackupsPageType { get; }
    }
}
