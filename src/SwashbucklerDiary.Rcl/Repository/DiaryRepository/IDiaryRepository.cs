using SwashbucklerDiary.Rcl.Models;
using SwashbucklerDiary.Shared;
using System.Linq.Expressions;

namespace SwashbucklerDiary.Rcl.Repository
{
    public interface IDiaryRepository : IBaseRepository<DiaryModel>
    {
        Task<bool> UpdateTagsAsync(DiaryModel model);

        Task<List<TagModel>> GetTagsAsync(Guid id);

        Task<bool> UpdateIncludesAsync(DiaryModel model);

        Task<bool> UpdateIncludesAsync(List<DiaryModel> models);

        Task<bool> ImportAsync(List<DiaryModel> diaries);

        Task<bool> MovePrivacyDiaryAsync(DiaryModel diary, bool toPrivacyMode);

        Task<bool> MovePrivacyDiariesAsync();

        Task<List<DiaryModel>> GetListIncludesAsync();

        Task<List<DiaryModel>> GetListIncludesAsync(Expression<Func<DiaryModel, bool>> expression);

        Task<List<DiaryModel>> GetListIncludesAsync(List<SortOption<DiaryModel>> sortOptions);

        Task<List<DiaryModel>> GetListIncludesAsync(Expression<Func<DiaryModel, bool>>? expression, List<SortOption<DiaryModel>>? sortOptions);

        Task<DateOnly[]> GetDistinctDatesAsync(Expression<Func<DiaryModel, bool>>? expression);
    }
}
