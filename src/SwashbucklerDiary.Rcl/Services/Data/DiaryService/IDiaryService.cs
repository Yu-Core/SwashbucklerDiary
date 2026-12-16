using SwashbucklerDiary.Rcl.Models;
using SwashbucklerDiary.Shared;
using System.Linq.Expressions;

namespace SwashbucklerDiary.Rcl.Services
{
    public interface IDiaryService : IBaseDataService<DiaryModel>
    {
        Task<bool> UpdateTagsAsync(DiaryModel model);

        Task<List<TagModel>> GetTagsAsync(Guid id);

        Task<bool> UpdateIncludesAsync(DiaryModel model);

        Task<bool> UpdateIncludesAsync(List<DiaryModel> models);

        Task<bool> ImportAsync(List<DiaryModel> diaries);

        Task<bool> MovePrivacyDiaryAsync(DiaryModel diary, bool toPrivacyMode);

        Task<bool> MovePrivacyDiariesAsync();

        Task<List<DiaryModel>> QueryDiariesAsync(Expression<Func<DiaryModel, bool>>? expression = null);

        Task<List<DiaryModel>> QueryDiariesAsync(Expression<Func<DiaryModel, bool>>? expression, List<SortOption<DiaryModel>> sortOptions);

        Task<List<DiaryModel>> QueryTemplatesAsync(Expression<Func<DiaryModel, bool>>? expression = null);

        Task<List<DiaryModel>> QueryTemplatesAsync(Expression<Func<DiaryModel, bool>>? expression, List<SortOption<DiaryModel>> sortOptions);

        Task<List<DiaryModel>> QueryDiaryVirtualizeListAsync(VirtualizeQueryParameters parameters, List<SortOption<DiaryModel>> sortOptions, Expression<Func<DiaryModel, bool>>? expression = null);

        Task<List<DiaryModel>> QueryTemplateVirtualizeListAsync(VirtualizeQueryParameters parameters, List<SortOption<DiaryModel>> sortOptions, Expression<Func<DiaryModel, bool>>? expression = null);

        Task<DateOnly[]> QueryDistinctDatesAsync(Expression<Func<DiaryModel, bool>>? expression = null);
    }
}
