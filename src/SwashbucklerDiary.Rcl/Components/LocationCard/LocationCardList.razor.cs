using Microsoft.AspNetCore.Components;
using SwashbucklerDiary.Rcl.Models;
using SwashbucklerDiary.Rcl.Services;
using SwashbucklerDiary.Shared;

namespace SwashbucklerDiary.Rcl.Components
{
    public partial class LocationCardList : CardListComponentBase<LocationModel>
    {
        bool showRename;

        bool showDelete;

        [Inject]
        public ILocationService LocationService { get; set; } = default!;

        [Parameter]
        public bool ShowAdd { get; set; }

        [Parameter]
        public EventCallback<bool> ShowAddChanged { get; set; }

        protected override void InitializeDefaults()
        {
            base.InitializeDefaults();

            sortOptions = new Dictionary<string, SortOption<LocationModel>>
            {
                ["Time - Reverse order"] = new(it => it.CreateTime, true),
                ["Time - Positive order"] = new(it => it.CreateTime, false),
                ["Update Time - Reverse order"] = new(it => it.UpdateTime, true),
                ["Update Time - Positive order"] = new(it => it.UpdateTime, false),
            };

            menuItems =
            [
                new(this, "edit_square", "Rename", Rename),
                new(this, "mdi:mdi-delete-outline", "Delete", Delete),
                new(this, "sort", "Sort", OpenSortDialog),
            ];
        }

        protected override void ReadSettings()
        {
            base.ReadSettings();

            var locationSort = SettingService.Get(s => s.LocationSort);
            if (!string.IsNullOrEmpty(locationSort) && SortKeys.Contains(locationSort))
            {
                sortKey = locationSort;
            }
            else
            {
                sortKey = SortKeys.First();
            }
        }

        private async Task ConfirmDelete()
        {
            showDelete = false;
            bool flag = await LocationService.DeleteAsync(SelectedItem);
            if (flag)
            {
                await InternalRefreshDataAsync();
                await AlertService.SuccessAsync(I18n.T("Delete successfully"));
            }
            else
            {
                await AlertService.ErrorAsync(I18n.T("Delete failed"));
            }
        }

        private async Task SaveAdd(string name)
        {
            await InternalShowAddChanged(false);
            if (string.IsNullOrWhiteSpace(name))
            {
                return;
            }

            bool exists = await LocationService.AnyAsync(it => it.Name == name);
            if (exists)
            {
                await AlertService.WarningAsync(I18n.T("Location already exists"), I18n.T("Do not add again"));
                return;
            }

            LocationModel location = new(name);
            var flag = await LocationService.AddAsync(location);
            if (!flag)
            {
                await AlertService.ErrorAsync(I18n.T("Add failed"));
                return;
            }

            await InternalRefreshDataAsync();
        }

        private async Task ConfirmRename(string name)
        {
            showRename = false;
            if (string.IsNullOrWhiteSpace(name))
            {
                return;
            }

            bool exists = await LocationService.AnyAsync(it => it.Name == name && it.Id != SelectedItem.Id);
            if (exists)
            {
                await AlertService.WarningAsync(I18n.T("Location already exists"), I18n.T("Do not add again"));
                return;
            }

            SelectedItem.Name = name;
            SelectedItem.UpdateTime = DateTime.Now;
            bool flag = await LocationService.UpdateAsync(SelectedItem, it => new { it.Name, it.UpdateTime });
            if (!flag)
            {
                await AlertService.ErrorAsync(I18n.T("Change failed"));
            }

            await InternalRefreshDataAsync();
        }

        private void Delete()
        {
            showDelete = true;
        }

        private void Rename()
        {
            showRename = true;
        }

        private async Task SortChanged(string value)
        {
            await SettingService.SetAsync(s => s.LocationSort, value);
            await InternalRefreshDataAsync();
        }

        private async Task InternalShowAddChanged(bool value)
        {
            ShowAdd = value;
            if (ShowAddChanged.HasDelegate)
            {
                await ShowAddChanged.InvokeAsync(value);
            }
        }
    }
}
