using SqlSugar;
using SwashbucklerDiary.Rcl.Models;
using SwashbucklerDiary.Rcl.Repository;
using SwashbucklerDiary.Shared;
using System.Linq.Expressions;

namespace SwashbucklerDiary.Rcl.Services
{
#pragma warning disable CS0472 // 由于此类型的值永不等于 "null"，该表达式的结果始终相同
    public class DiaryService : BaseDataService<DiaryModel>, IDiaryService
    {
        private readonly IDiaryRepository _iDiaryRepository;

        private readonly List<SortOption<DiaryModel>> _defaultSortOptions =
        [
            new(it => it.CreateTime, false)
        ];

        public DiaryService(IDiaryRepository iDiaryRepository)
        {
            base._iBaseRepository = iDiaryRepository;
            _iDiaryRepository = iDiaryRepository;
        }

        public override Task<List<DiaryModel>> QueryAsync()
        {
            return _iBaseRepository.GetListAsync();
        }

        public override Task<List<DiaryModel>> QueryAsync(Expression<Func<DiaryModel, bool>> expression)
        {
            return _iBaseRepository.GetListAsync(expression);
        }

        public Task<List<TagModel>> GetTagsAsync(Guid id)
        {
            return _iDiaryRepository.GetTagsAsync(id);
        }

        public Task<bool> UpdateIncludesAsync(DiaryModel model)
        {
            return _iDiaryRepository.UpdateIncludesAsync(model);
        }

        public Task<bool> UpdateIncludesAsync(List<DiaryModel> models)
        {
            return _iDiaryRepository.UpdateIncludesAsync(models);
        }

        public Task<bool> UpdateTagsAsync(DiaryModel model)
        {
            return _iDiaryRepository.UpdateTagsAsync(model);
        }

        public Task<bool> ImportAsync(List<DiaryModel> diaries)
        {
            return _iDiaryRepository.ImportAsync(diaries);
        }

        public Task<bool> MovePrivacyDiaryAsync(DiaryModel diary, bool toPrivacyMode)
        {
            return _iDiaryRepository.MovePrivacyDiaryAsync(diary, toPrivacyMode);
        }

        public Task<bool> MovePrivacyDiariesAsync()
        {
            return _iDiaryRepository.MovePrivacyDiariesAsync();
        }

        public Task<List<DiaryModel>> QueryDiariesAsync(Expression<Func<DiaryModel, bool>>? expression = null)
        {
            return _iDiaryRepository.GetListIncludesAsync(BuildFilter(false, expression), _defaultSortOptions);
        }

        public Task<List<DiaryModel>> QueryDiariesAsync(Expression<Func<DiaryModel, bool>>? expression, List<SortOption<DiaryModel>> sortOptions)
        {
            return _iDiaryRepository.GetListIncludesAsync(BuildFilter(false, expression), sortOptions);
        }

        public Task<List<DiaryModel>> QueryTemplatesAsync(Expression<Func<DiaryModel, bool>>? expression = null)
        {
            return _iDiaryRepository.GetListIncludesAsync(BuildFilter(true, expression), _defaultSortOptions);
        }

        public Task<List<DiaryModel>> QueryTemplatesAsync(Expression<Func<DiaryModel, bool>>? expression, List<SortOption<DiaryModel>> sortOptions)
        {
            return _iDiaryRepository.GetListIncludesAsync(BuildFilter(true, expression), sortOptions);
        }

        public Task<List<DiaryModel>> QueryDiaryVirtualizeListAsync(VirtualizeQueryParameters parameters, List<SortOption<DiaryModel>> sortOptions, Expression<Func<DiaryModel, bool>>? expression = null)
        {
            return QueryVirtualizeListAsync(parameters, sortOptions, BuildFilter(false, expression));
        }

        public Task<List<DiaryModel>> QueryTemplateVirtualizeListAsync(VirtualizeQueryParameters parameters, List<SortOption<DiaryModel>> sortOptions, Expression<Func<DiaryModel, bool>>? expression = null)
        {
            return QueryVirtualizeListAsync(parameters, sortOptions, BuildFilter(true, expression));
        }

        private static Expression<Func<DiaryModel, bool>> BuildFilter(
            bool isTemplate,
            Expression<Func<DiaryModel, bool>>? expression = null)
        {
            var expable = Expressionable.Create<DiaryModel>();

            if (isTemplate)
                expable.And(it => it.Template);
            else
                expable.And(it => it.Template == null || it.Template == false);

            if (expression != null)
                expable.And(expression);

            return expable.ToExpression();
        }

        public Task<DateOnly[]> QueryDistinctDatesAsync(Expression<Func<DiaryModel, bool>>? expression = null)
        {
            return _iDiaryRepository.GetDistinctDatesAsync(expression);
        }
    }
}
