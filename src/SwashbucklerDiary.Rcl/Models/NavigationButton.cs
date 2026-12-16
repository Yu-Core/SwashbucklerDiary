namespace SwashbucklerDiary.Rcl.Models
{
    public class NavigationButton
    {
        public string Title { get; set; }

        public string Icon { get; set; }

        public string Href { get; set; }

        public NavigationButton(string title, string icon, string href)
        {
            Title = title;
            Icon = icon;
            Href = href;
        }
    }
}
