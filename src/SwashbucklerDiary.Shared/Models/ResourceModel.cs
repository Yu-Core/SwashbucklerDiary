using System.Text.Json.Serialization;

namespace SwashbucklerDiary.Shared
{
    public class ResourceModel
    {
        public string ResourceUri { get; set; }
        public MediaResource ResourceType { get; set; }

        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public List<DiaryModel>? Diaries { get; set; }
    }
}
