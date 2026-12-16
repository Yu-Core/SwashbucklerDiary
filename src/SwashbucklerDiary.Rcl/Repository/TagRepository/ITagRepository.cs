using SwashbucklerDiary.Shared;

namespace SwashbucklerDiary.Rcl.Repository
{
    public interface ITagRepository : IBaseRepository<TagModel>
    {
        Task<TagModel> GetByIdIncludesAsync(Guid id);
    }
}
