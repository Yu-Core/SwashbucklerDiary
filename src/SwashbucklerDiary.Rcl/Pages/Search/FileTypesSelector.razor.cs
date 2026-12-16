using Microsoft.AspNetCore.Components;
using SwashbucklerDiary.Rcl.Components;
using SwashbucklerDiary.Rcl.Models;
using SwashbucklerDiary.Shared;

namespace SwashbucklerDiary.Rcl.Pages.Search
{
    public partial class FileTypesSelector : MyComponentBase
    {
        private List<EntryListItem<MediaResource>> items = [];

        [Parameter]
        public List<MediaResource> Value { get; set; } = [];

        [Parameter]
        public EventCallback<List<MediaResource>> ValueChanged { get; set; }

        protected override void InitializeDefaults()
        {
            base.InitializeDefaults();

            items =
            [
                new(this, "image", "Image", AddOrRemoveFileType, MediaResource.Image),
                new(this, "mdi:mdi-music", "Audio", AddOrRemoveFileType, MediaResource.Audio),
                new(this, "mdi:mdi-movie-open-outline", "Video", AddOrRemoveFileType, MediaResource.Video),
            ];
        }

        private async Task AddOrRemoveFileType(MediaResource mediaResource)
        {
            if (!Value.Remove(mediaResource))
            {
                Value.Add(mediaResource);
            }

            Value = [.. Value];
            if (ValueChanged.HasDelegate)
            {
                await ValueChanged.InvokeAsync(Value);
            }
        }
    }
}