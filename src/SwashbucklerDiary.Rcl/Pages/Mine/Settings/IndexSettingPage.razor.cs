using SwashbucklerDiary.Rcl.Components;

namespace SwashbucklerDiary.Rcl.Pages
{
    public partial class IndexSettingPage : ImportantComponentBase
    {
        private bool welcomText;

        private bool date;

        private bool showStatisticsCard;

        protected override void ReadSettings()
        {
            welcomText = SettingService.Get(s => s.WelcomeText);
            date = SettingService.Get(s => s.IndexDate);
            showStatisticsCard = SettingService.Get(s => s.StatisticsCard);
        }
    }
}
