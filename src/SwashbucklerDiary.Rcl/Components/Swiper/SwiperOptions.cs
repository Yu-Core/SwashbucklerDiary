namespace SwashbucklerDiary.Rcl.Components
{
    public static class SwiperOptions
    {
        public static Dictionary<string, object> DesktopDefaultOptions { get; set; } = new()
        {
            ["breakpoints"] = new Dictionary<string, object>
            {
                ["600"] = new Dictionary<string, object>
                {
                    ["allowTouchMove"] = false,
                    ["direction"] = "vertical",
                    ["speed"] = 0
                }
            }
        };
    }
}
