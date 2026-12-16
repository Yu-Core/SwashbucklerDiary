using Microsoft.AspNetCore.Components;
using SwashbucklerDiary.Rcl.Extensions;
using SwashbucklerDiary.Rcl.Services;

namespace SwashbucklerDiary.Rcl.Pages
{
    public partial class HomeGreetings
    {
        [Inject]
        private II18nService I18n { get; set; } = default!;

        [Parameter]
        public bool ShowDate { get; set; }

        [Parameter]
        public bool ShowGreetingsText { get; set; }

        private string Icon => GetTimePeriodIcon();
        private string DateText => $"{DateTime.Now.ToString("d")} {I18n.ToWeek()}";
        private string GreetingsText => I18n.T(GetGreetingsText());

        private static string GetTimePeriodIcon(DateTime? time = null)
        {
            int hour = (time ?? DateTime.Now).Hour;

            return hour switch
            {
                >= 6 and < 11 => "early_on",
                >= 11 and < 13 => "lunch_dining",
                >= 13 and < 18 => "wb_sunny",
                >= 18 and < 23 => "wb_twilight",
                _ => "bedtime" // 23~24 以及 0~6
            };
        }

        private static string GetGreetingsText(DateTime? time = null)
        {
            int hour = (time ?? DateTime.Now).Hour;

            return hour switch
            {
                >= 6 and < 11 => "As dawn breaks, may your day be full of energy!",
                >= 11 and < 13 => "With the warm sun, may your mood be as bright as the clear sky!",
                >= 13 and < 18 => "In the afternoon hours, may you feel relaxed and fulfilled!",
                >= 18 and < 23 => "As night falls, may you shed fatigue and unwind!",
                _ => "In the quiet of the night, may you sleep peacefully and welcome a wonderful tomorrow!" // 23~24 以及 0~6
            };
        }
    }
}