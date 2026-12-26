using System.Text.Json.Serialization;

namespace SwashbucklerDiary.Shared
{
    public class TagModel : BaseModel
    {
        public string? Name { get; set; }

        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public List<DiaryModel>? Diaries { get; set; }
    }
}
