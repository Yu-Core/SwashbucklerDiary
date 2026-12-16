namespace SwashbucklerDiary.Shared
{
    public class LocationModel : BaseModel
    {
        public LocationModel()
        {
        }

        public LocationModel(string name)
        {
            Name = name;
        }

        public string? Name { get; set; }
    }
}
