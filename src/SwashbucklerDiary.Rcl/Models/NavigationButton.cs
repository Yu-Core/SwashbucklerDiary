namespace SwashbucklerDiary.Rcl.Models
{
    public class NavigationButton
    {

        public NavigationButton(string title, string icon, string href)
        {
            Title = title;
            Icon = icon;
            Href = href;
        }
        public string Title { get; set; }

        public string Icon { get; set; }

        public string Href { get; set; }
    }
}
